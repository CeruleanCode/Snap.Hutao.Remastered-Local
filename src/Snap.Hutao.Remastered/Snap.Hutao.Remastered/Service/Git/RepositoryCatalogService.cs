// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Remastered.Core.Diagnostics;
using Snap.Hutao.Remastered.Service.Notification;
using Snap.Hutao.Remastered.Web.Hutao;
using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.Service.Git;

[Service(ServiceLifetime.Singleton)]
public sealed partial class RepositoryCatalogService : ObservableObject, IDisposable
{
    private readonly ITaskContext taskContext;
    private readonly IMessenger messenger;
    private readonly ILogger<RepositoryCatalogService> logger;
    private readonly SemaphoreSlim requestGate = new(1, 1);
    private readonly CancellationTokenSource lifetime = new();
    private readonly AsyncLoadOperation reconnectLoad = new();
    private CancellationToken lifetimeToken;
    private ImmutableArray<GitRepository> repositories = [];
    private bool hasCatalogue;
    private bool usingFallback;
    private int disposed;

    [GeneratedConstructor]
    public partial RepositoryCatalogService(IServiceProvider serviceProvider);

    partial void PostConstruct(IServiceProvider serviceProvider)
    {
        lifetimeToken = lifetime.Token;
    }

    [ObservableProperty]
    public partial bool IsOffline { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanReconnect))]
    [NotifyPropertyChangedFor(nameof(ConnectionStatus))]
    public partial bool IsConnecting { get; private set; }

    public bool CanReconnect => !IsConnecting;

    public string ConnectionStatus => IsConnecting ? SH.RepositoryServerReconnecting : SH.RepositoryServerOfflineStatus;

    public async ValueTask<ImmutableArray<GitRepository>> GetRepositoriesAsync(string name, CancellationToken token)
    {
        if (XamlApplicationLifetime.Exiting) throw new OperationCanceledException();
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(token, lifetimeToken, XamlApplicationLifetime.ShutdownToken);
        using SentrySpanScope span = SentrySpanScope.StartChild("git.catalog", name);
        await requestGate.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            repositories = BuiltInRepositoryCatalog.Create();
            usingFallback = false;
            hasCatalogue = true;
            await SetConnectionStateAsync(false, linked.Token).ConfigureAwait(false);
            return [.. repositories.Where(repository => string.Equals(repository.Name, name, StringComparison.Ordinal))];
        }
        finally { requestGate.Release(); }
    }

    [Command("ReconnectCommand")]
    private async Task ReconnectAsync()
    {
        try
        {
            bool connected = await ReconnectSharedAsync(lifetimeToken).ConfigureAwait(false);
            if (!connected && !XamlApplicationLifetime.Exiting && !lifetimeToken.IsCancellationRequested)
            {
                await taskContext.SwitchToMainThreadAsync();
                if (!XamlApplicationLifetime.Exiting && IsOffline)
                    messenger.Send(InfoBarMessage.Warning(SH.RepositoryServerReconnectFailed));
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception exception) { logger.LogWarning(exception, "Repository server reconnect failed"); }
    }

    private async ValueTask<bool> ReconnectSharedAsync(CancellationToken token)
    {
        // Manual and automatic reconnects join one request, including when a
        // network-status event arrives while the user is clicking the button.
        return await reconnectLoad.RunAsync(_ => ReconnectCoreAsync(), lifetimeToken).WaitAsync(token).ConfigureAwait(false);
    }

    private async Task<bool> ReconnectCoreAsync()
    {
        // The local port has no online repository catalogue. The built-in fixed repository is authoritative.
        await taskContext.SwitchToMainThreadAsync();
        IsConnecting = false;
        return true;
    }

    private async Task SetConnectionStateAsync(bool offline, CancellationToken token)
    {
        if (XamlApplicationLifetime.Exiting) return;
        await taskContext.SwitchToMainThreadAsync();
        token.ThrowIfCancellationRequested();
        bool changed = IsOffline != offline;
        IsOffline = offline;
        if (changed)
            messenger.Send(offline ? InfoBarMessage.Warning(SH.RepositoryServerOfflineWarning)
                : InfoBarMessage.Success(SH.RepositoryServerConnectionRestored));
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) is not 0) return;
        lifetime.Cancel();
        lifetime.Dispose();
        // Pending async requests own their gate releases; do not dispose beneath them.
    }
}
