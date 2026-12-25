// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Net.Http;

namespace Snap.Hutao.Remastered.Core.LifeCycle;

[Service(ServiceLifetime.Transient)]
public sealed partial class SentryIpAddressEnricher
{
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial SentryIpAddressEnricher(IServiceProvider serviceProvider, HttpClient httpClient);

    public ValueTask ConfigureAsync()
    {
        _ = httpClient;
        return default;
    }
}
