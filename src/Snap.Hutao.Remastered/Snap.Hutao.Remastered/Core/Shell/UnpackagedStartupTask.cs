// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Xml.Linq;

namespace Snap.Hutao.Remastered.Core.Shell;

internal static class UnpackagedStartupTask
{
    private const int TaskCreateOrUpdate = 6;
    private const int TaskLogonInteractiveToken = 3;
    private const int FileNotFoundHResult = unchecked((int)0x80070002);
    private const int PathNotFoundHResult = unchecked((int)0x80070003);
    private const int AlreadyExistsHResult = unchecked((int)0x800700B7);

    // Uses the same task name as HutaoNative's query/delete operations. Only
    // creation needs a separate implementation: the native API uses MSIX aliases,
    // and spawning schtasks.exe is fragile (security software such as 360 blocks
    // it), so the task is registered directly through the Task Scheduler COM API.
    [SupportedOSPlatform("windows")]
    public static void Register(bool runElevated)
    {
        using WindowsIdentity identity = WindowsIdentity.GetCurrent();
        string userId = identity.User?.Value ?? throw new InvalidOperationException("The current user has no SID.");
        string accountName = identity.Name;
        string executablePath = Environment.ProcessPath ?? throw new InvalidOperationException("The current executable is unavailable.");
        string userName = Environment.GetEnvironmentVariable("USERNAME") ?? Environment.UserName;
        Register($@"\Hutao\Autorun for {userName}", userId, executablePath, runElevated, (taskName, definitionXml) =>
        {
            RegisterWithTaskScheduler(taskName, accountName, definitionXml);
        });
    }

    public static void Register(string taskName, string userId, string executablePath, bool runElevated, Action<string, string> register)
    {
        ArgumentNullException.ThrowIfNull(register);
        XDocument definition = CreateDefinition(userId, executablePath, runElevated);
        register(taskName, definition.ToString());
    }

    public static XDocument CreateDefinition(string userId, string executablePath, bool runElevated)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(executablePath);
        if (!Path.IsPathFullyQualified(executablePath))
        {
            throw new ArgumentException("A startup task requires an absolute executable path.", nameof(executablePath));
        }

        XNamespace ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
        return new(new XElement(ns + "Task", new XAttribute("version", "1.2"),
            new XElement(ns + "Triggers",
                new XElement(ns + "LogonTrigger", new XElement(ns + "Enabled", true), new XElement(ns + "UserId", userId))),
            new XElement(ns + "Principals",
                new XElement(ns + "Principal", new XAttribute("id", "CurrentUser"),
                    new XElement(ns + "UserId", userId),
                    new XElement(ns + "LogonType", "InteractiveToken"),
                    new XElement(ns + "RunLevel", runElevated ? "HighestAvailable" : "LeastPrivilege"))),
            new XElement(ns + "Settings",
                new XElement(ns + "MultipleInstancesPolicy", "IgnoreNew"),
                new XElement(ns + "DisallowStartIfOnBatteries", false),
                new XElement(ns + "StopIfGoingOnBatteries", false),
                new XElement(ns + "ExecutionTimeLimit", "PT0S"),
                new XElement(ns + "Enabled", true)),
            new XElement(ns + "Actions", new XAttribute("Context", "CurrentUser"),
                new XElement(ns + "Exec",
                    new XElement(ns + "Command", executablePath),
                    new XElement(ns + "WorkingDirectory", Path.GetDirectoryName(executablePath))))));
    }

    // Returns the folder path relative to the task root (empty for the root) and
    // the task name within that folder.
    public static (string FolderPath, string LeafName) SplitTaskName(string taskName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskName);
        string trimmed = taskName.Trim();
        int index = trimmed.LastIndexOf('\\');
        string folderPath = index < 0 ? string.Empty : trimmed[..index].Trim('\\');
        string leafName = index < 0 ? trimmed : trimmed[(index + 1)..];
        if (leafName.Length == 0)
        {
            throw new ArgumentException("A startup task requires a non-empty task name.", nameof(taskName));
        }

        return (folderPath, leafName);
    }

    [SupportedOSPlatform("windows")]
    internal static void RegisterWithTaskScheduler(string taskName, string accountName, string definitionXml)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountName);
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionXml);
        (string folderPath, string leafName) = SplitTaskName(taskName);

        ITaskService service = (ITaskService)new TaskSchedulerClass();
        service.Connect(null, null, null, null);

        ITaskFolder root = service.GetFolder(@"\");
        ITaskFolder folder = GetOrCreateFolder(root, folderPath);

        // No SDDL is supplied so the task keeps the default ACL. Granting Everyone
        // full control is unnecessary and looks suspicious to security software.
        IRegisteredTask task = folder.RegisterTask(leafName, definitionXml, TaskCreateOrUpdate, accountName, null, TaskLogonInteractiveToken, null);

        // Security software can leave a newly created task registered but disabled.
        // Try to turn it back on once and report a clear failure if it stays off.
        if (!task.get_Enabled())
        {
            try
            {
                task.put_Enabled(true);
            }
            catch (Exception)
            {
                // The state is re-read below, which reports the failure.
            }
        }

        if (!folder.GetTask(leafName).get_Enabled())
        {
            throw new InvalidOperationException("The startup task was registered but is disabled. Allow the application in your security software and try again.");
        }
    }

    [SupportedOSPlatform("windows")]
    private static ITaskFolder GetOrCreateFolder(ITaskFolder root, string folderPath)
    {
        if (folderPath.Length == 0)
        {
            return root;
        }

        try
        {
            return root.GetFolder(folderPath);
        }
        catch (Exception ex) when (ex.HResult is FileNotFoundHResult or PathNotFoundHResult)
        {
        }

        try
        {
            return root.CreateFolder(folderPath, null);
        }
        catch (Exception ex) when (ex.HResult == AlreadyExistsHResult)
        {
            return root.GetFolder(folderPath);
        }
    }

    [ComImport]
    [Guid("0F87369F-A4E5-4CFC-BD3E-73E6154572DD")]
    private class TaskSchedulerClass
    {
    }

    [ComImport]
    [Guid("2FABA4C7-4DA9-4013-9697-20CC3FD40F85")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface ITaskService
    {
        ITaskFolder GetFolder([MarshalAs(UnmanagedType.BStr)] string path);

        object GetRunningTasks(int flags);

        object NewTask(uint flags);

        void Connect(
            [In, MarshalAs(UnmanagedType.Struct)] object? serverName,
            [In, MarshalAs(UnmanagedType.Struct)] object? user,
            [In, MarshalAs(UnmanagedType.Struct)] object? domain,
            [In, MarshalAs(UnmanagedType.Struct)] object? password);
    }

    [ComImport]
    [Guid("8CFAC062-A080-4C15-9A88-AA7C2AF80DFC")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface ITaskFolder
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        string get_Name();

        [return: MarshalAs(UnmanagedType.BStr)]
        string get_Path();

        ITaskFolder GetFolder([MarshalAs(UnmanagedType.BStr)] string path);

        object GetFolders(int flags);

        ITaskFolder CreateFolder([MarshalAs(UnmanagedType.BStr)] string subFolderName, [In, MarshalAs(UnmanagedType.Struct)] object? sddl);

        void DeleteFolder([MarshalAs(UnmanagedType.BStr)] string subFolderName, int flags);

        IRegisteredTask GetTask([MarshalAs(UnmanagedType.BStr)] string path);

        object GetTasks(int flags);

        void DeleteTask([MarshalAs(UnmanagedType.BStr)] string name, int flags);

        IRegisteredTask RegisterTask(
            [MarshalAs(UnmanagedType.BStr)] string path,
            [MarshalAs(UnmanagedType.BStr)] string xmlText,
            int flags,
            [In, MarshalAs(UnmanagedType.Struct)] object? userId,
            [In, MarshalAs(UnmanagedType.Struct)] object? password,
            int logonType,
            [In, MarshalAs(UnmanagedType.Struct)] object? sddl);
    }

    [ComImport]
    [Guid("9C86F320-DEE3-4DD1-B972-A303F26B061E")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface IRegisteredTask
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        string get_Name();

        [return: MarshalAs(UnmanagedType.BStr)]
        string get_Path();

        int get_State();

        [return: MarshalAs(UnmanagedType.VariantBool)]
        bool get_Enabled();

        void put_Enabled([MarshalAs(UnmanagedType.VariantBool)] bool enabled);
    }
}
