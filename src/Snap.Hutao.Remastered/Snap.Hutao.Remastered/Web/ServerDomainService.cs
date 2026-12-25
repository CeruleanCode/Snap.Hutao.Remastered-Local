// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Web;

[Service(ServiceLifetime.Singleton, typeof(IServerDomainService))]
public sealed class ServerDomainService : IServerDomainService
{
    private const string DisabledRoot = "http://127.0.0.1:9";

    private static readonly Lazy<IServerDomainService> Shared = new(static () => Ioc.Default.GetRequiredService<IServerDomainService>());

    public static IServerDomainService Current
    {
        get => Shared.Value;
    }

    public void SetMode(ServerDomainMode mode)
    {
    }

    public bool IsBackupMode()
    {
        return false;
    }

    public string GetHomaRoot()
    {
        return DisabledRoot;
    }

    public string GetApiRoot()
    {
        return DisabledRoot;
    }

    public string GetRootDomain()
    {
        return DisabledRoot;
    }

    public void TryAutoFallback()
    {
    }

    public Uri? RewriteHostToCurrentMode(Uri? uri)
    {
        return uri;
    }
}
