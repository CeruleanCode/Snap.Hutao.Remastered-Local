// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Remastered.Web.Hutao.Response;
using System.Collections.Immutable;
using System.Net.Http;

namespace Snap.Hutao.Remastered.Web.Hutao;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class HutaoInfrastructureClient
{
    private const string DisabledMessage = "Offline local build: Hutao infrastructure is disabled.";

    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial HutaoInfrastructureClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public ValueTask<HutaoResponse<StaticResourceSizeInformation>> GetStaticSizeAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new HutaoResponse<StaticResourceSizeInformation>(-1, DisabledMessage, default, default));
    }

    public ValueTask<HutaoResponse<IPInformation>> GetIPInformationAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new HutaoResponse<IPInformation>(-1, DisabledMessage, default, default));
    }

    public ValueTask<bool> IsReachableAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(false);
    }

    public ValueTask<HutaoResponse<HutaoPackageInformation>> GetHutaoVersionInformationAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new HutaoResponse<HutaoPackageInformation>(-1, DisabledMessage, default, default));
    }

    public ValueTask<HutaoResponse> AmIBannedAsync(string uid, CancellationToken token)
    {
        _ = uid;
        _ = token;
        return ValueTask.FromResult(new HutaoResponse(-1, DisabledMessage, default));
    }

    public ValueTask<HutaoResponse<ImmutableArray<GitRepository>>> GetGitRepositoryAsync(string name, CancellationToken token = default)
    {
        _ = name;
        _ = token;
        return ValueTask.FromResult(new HutaoResponse<ImmutableArray<GitRepository>>(-1, DisabledMessage, default, default));
    }

    public Task<ImmutableArray<GitRepository>> GetAllGitRepositoriesAsync(CancellationToken token)
    {
        _ = token;
        return Task.FromResult(ImmutableArray<GitRepository>.Empty);
    }
}
