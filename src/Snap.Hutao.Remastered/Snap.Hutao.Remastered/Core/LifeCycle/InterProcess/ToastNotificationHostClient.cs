// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core.LifeCycle.InterProcess.Model;
using Snap.Hutao.Remastered.Core.LifeCycle.Startup;
using Snap.Hutao.Remastered.Core.Logging;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security;
using Windows.Win32.System.Threading;

namespace Snap.Hutao.Remastered.Core.LifeCycle.InterProcess;

/// <summary>
/// Elevated-instance side of <see cref="ToastNotificationHost"/>: starts the unelevated host
/// on demand and sends toast payloads to it.
/// </summary>
internal static partial class ToastNotificationHostClient
{
    private const int ConnectTimeoutMilliseconds = 250;
    private const int HostStartTimeoutMilliseconds = 5000;
    private const int HostStartRetryDelayMilliseconds = 100;
    private const int ShutdownConnectTimeoutMilliseconds = 500;

    private static readonly object SyncRoot = new();
    private static bool hostStarted;

    /// <summary>Queues the toast for the host, starting it when it is not running yet.</summary>
    public static void Show(ToastNotificationRequest request)
    {
        string pipeName = PrivateNamedPipe.ToastHostNameFor(Environment.ProcessId);

        // Pipe connects and host startup can each wait for hundreds of milliseconds. Queue the
        // whole exchange so a caller on the UI thread never blocks on a missing host.
        _ = Task.Run(() => ShowCore(pipeName, request));
    }

    public static void TryShutdown()
    {
        string pipeName = PrivateNamedPipe.ToastHostNameFor(Environment.ProcessId);

        try
        {
            using NamedPipeClientStream clientStream = new(".", pipeName, PipeDirection.Out, PipeOptions.WriteThrough, TokenImpersonationLevel.Identification);
            clientStream.Connect(ShutdownConnectTimeoutMilliseconds);
            PrivateNamedPipe.VerifyCurrentUserServer(clientStream);
            clientStream.WritePacket(PrivateNamedPipe.PrivateVersion, PipePacketType.SessionTermination, PipePacketCommand.ShutdownToastHost);
            clientStream.Flush();
        }
        catch (TimeoutException)
        {
            // The host is not running; nothing to clean up.
        }
        catch (Exception ex)
        {
            // The host exited while the shutdown was written, or the pipe is not ours.
            SentrySdk.CaptureException(ex);
        }

        TryDeleteShortcut(GetShortcutPath());
    }

    private static void ShowCore(string pipeName, ToastNotificationRequest request)
    {
        try
        {
            if (TrySend(pipeName, request))
            {
                return;
            }

            lock (SyncRoot)
            {
                if (TrySend(pipeName, request))
                {
                    return;
                }

                if (!hostStarted)
                {
                    if (!TryStartHost())
                    {
                        return;
                    }

                    hostStarted = true;
                }
            }

            // The host may still be registering; wait for it here, off the caller's thread.
            WaitAndSend(pipeName, request);
        }
        catch (Exception ex)
        {
            // The work runs in the background, so an unhandled exception would be unobserved.
            SentrySdk.CaptureException(ex);
        }
    }

    private static void WaitAndSend(string pipeName, ToastNotificationRequest request)
    {
        if (TryWaitAndSend(pipeName, request))
        {
            return;
        }

        // The host started earlier has exited (or never came up). Start a replacement and
        // resend this notification instead of dropping it and waiting for a later one.
        lock (SyncRoot)
        {
            hostStarted = false;
            if (!TryStartHost())
            {
                SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError("Toast host could not be restarted", "Application"));
                return;
            }

            hostStarted = true;
        }

        if (!TryWaitAndSend(pipeName, request))
        {
            lock (SyncRoot)
            {
                hostStarted = false;
            }

            SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError("Toast host did not accept the notification", "Application"));
        }
    }

    private static bool TryWaitAndSend(string pipeName, ToastNotificationRequest request)
    {
        DateTime deadline = DateTime.UtcNow.AddMilliseconds(HostStartTimeoutMilliseconds);
        while (DateTime.UtcNow < deadline)
        {
            if (TrySend(pipeName, request))
            {
                return true;
            }

            Thread.Sleep(HostStartRetryDelayMilliseconds);
        }

        return false;
    }

    private static bool TrySend(string pipeName, ToastNotificationRequest request)
    {
        try
        {
            using NamedPipeClientStream clientStream = new(".", pipeName, PipeDirection.InOut, PipeOptions.WriteThrough, TokenImpersonationLevel.Identification);
            clientStream.Connect(ConnectTimeoutMilliseconds);
            PrivateNamedPipe.VerifyCurrentUserServer(clientStream);
            clientStream.WritePacketWithJsonContent(PrivateNamedPipe.PrivateVersion, PipePacketType.Request, PipePacketCommand.ShowToast, request);
            clientStream.Flush();
            return true;
        }
        catch (Exception ex) when (ex is TimeoutException or IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static bool TryStartHost()
    {
        string? exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath))
        {
            return false;
        }

        string arguments = $"{ToastNotificationHost.CommandLineSwitch} {Environment.ProcessId} \"{PrivateNamedPipe.ActivationName}\"";
        try
        {
            // The app notification API rejects elevated callers, so the host must run with the
            // normal user token. Launch it directly instead of going through Explorer: security
            // software flags an elevated process starting Explorer with a shortcut argument.
            return Environment.IsPrivilegedProcess
                ? TryStartHostWithShellToken(exePath, arguments)
                : TryStartHostDirect(exePath, arguments);
        }
        catch (Exception ex)
        {
            SentrySdk.CaptureException(ex);
            return false;
        }
    }

    private static bool TryStartHostDirect(string exePath, string arguments)
    {
        return Process.Start(new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = arguments,
            UseShellExecute = false,
        }) is not null;
    }

    private static unsafe bool TryStartHostWithShellToken(string exePath, string arguments)
    {
        const uint maximumAllowed = 0x02000000;

        HWND shellWindow = PInvoke.GetShellWindow();
        if (shellWindow.IsNull)
        {
            SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError("Toast host could not find the shell window", "Application"));
            return false;
        }

        _ = PInvoke.GetWindowThreadProcessId(shellWindow, out uint explorerProcessId);
        HANDLE explorerProcess = PInvoke.OpenProcess(PROCESS_ACCESS_RIGHTS.PROCESS_QUERY_LIMITED_INFORMATION, false, explorerProcessId);
        if (explorerProcess.IsNull)
        {
            SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError($"Toast host could not open the shell process: {Marshal.GetLastPInvokeError()}", "Application"));
            return false;
        }

        try
        {
            if (!PInvoke.OpenProcessToken(explorerProcess, TOKEN_ACCESS_MASK.TOKEN_DUPLICATE, out HANDLE shellToken))
            {
                SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError($"Toast host could not open the shell token: {Marshal.GetLastPInvokeError()}", "Application"));
                return false;
            }

            try
            {
                if (!PInvoke.DuplicateTokenEx(shellToken, (TOKEN_ACCESS_MASK)maximumAllowed, null, SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, TOKEN_TYPE.TokenPrimary, out HANDLE primaryToken))
                {
                    SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError($"Toast host could not duplicate the shell token: {Marshal.GetLastPInvokeError()}", "Application"));
                    return false;
                }

                try
                {
                    STARTUPINFOW startupInfo = default;
                    startupInfo.cb = (uint)sizeof(STARTUPINFOW);
                    string commandLine = $"\"{exePath}\" {arguments}";
                    PROCESS_INFORMATION processInformation;
                    fixed (char* applicationName = exePath)
                    fixed (char* commandLinePointer = commandLine)
                    {
                        if (!CreateProcessWithTokenW((nint)primaryToken.Value, (uint)CREATE_PROCESS_LOGON_FLAGS.LOGON_WITH_PROFILE, applicationName, commandLinePointer, (uint)(PROCESS_CREATION_FLAGS.CREATE_UNICODE_ENVIRONMENT | PROCESS_CREATION_FLAGS.CREATE_NO_WINDOW), null, null, &startupInfo, &processInformation))
                        {
                            SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError($"Toast host could not be created: {Marshal.GetLastPInvokeError()}", "Application"));
                            return false;
                        }

                        _ = PInvoke.CloseHandle(processInformation.hThread);
                        _ = PInvoke.CloseHandle(processInformation.hProcess);
                        return true;
                    }
                }
                finally
                {
                    _ = PInvoke.CloseHandle(primaryToken);
                }
            }
            finally
            {
                _ = PInvoke.CloseHandle(shellToken);
            }
        }
        finally
        {
            _ = PInvoke.CloseHandle(explorerProcess);
        }
    }

    [LibraryImport("advapi32.dll", EntryPoint = "CreateProcessWithTokenW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static unsafe partial bool CreateProcessWithTokenW(nint token, uint logonFlags, char* applicationName, char* commandLine, uint creationFlags, void* environment, char* currentDirectory, void* startupInfo, void* processInformation);

    private static string GetShortcutPath()
    {
        return ToastNotificationHost.GetShortcutPath(Environment.ProcessId);
    }

    private static void TryDeleteShortcut(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Cleanup stays best effort: the host also deletes the shortcut once it starts.
            SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateError($"Toast host shortcut could not be deleted: {ex.GetType().Name}", "Application"));
        }
        catch (Exception ex)
        {
            SentrySdk.CaptureException(ex);
        }
    }
}
