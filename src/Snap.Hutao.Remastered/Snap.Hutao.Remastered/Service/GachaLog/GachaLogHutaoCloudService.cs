// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Model.Entity;
using Snap.Hutao.Remastered.Service.GachaLog.Factory;
using Snap.Hutao.Remastered.Service.Hutao;
using Snap.Hutao.Remastered.Service.Metadata;
using Snap.Hutao.Remastered.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Remastered.ViewModel.GachaLog;
using Snap.Hutao.Remastered.Web.Hoyolab.Hk4e.Event.GachaInfo;
using Snap.Hutao.Remastered.Web.Hutao.GachaLog;
using Snap.Hutao.Remastered.Web.Hutao.Response;
using Snap.Hutao.Remastered.Web.Response;
using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.Service.GachaLog;

[Service(ServiceLifetime.Scoped, typeof(IGachaLogHutaoCloudService))]
public sealed partial class GachaLogHutaoCloudService : IGachaLogHutaoCloudService
{
    private const string DisabledMessage = "Offline local build: Hutao cloud is disabled.";

    private readonly IGachaLogRepository gachaLogRepository;
    private readonly HutaoUserOptions hutaoUserOptions;
    private readonly IMetadataService metadataService;
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial GachaLogHutaoCloudService(IServiceProvider serviceProvider);

    public ValueTask<HutaoResponse<ImmutableArray<GachaEntry>>> GetGachaEntriesAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new HutaoResponse<ImmutableArray<GachaEntry>>(-1, DisabledMessage, default, default));
    }

    public ValueTask<ValueResult<bool, string>> UploadGachaItemsAsync(GachaArchive gachaArchive, CancellationToken token = default)
    {
        _ = gachaArchive;
        _ = token;
        return ValueTask.FromResult(new ValueResult<bool, string>(false, DisabledMessage));
    }

    public ValueTask<ValueResult<bool, Guid>> RetrieveGachaArchiveIdAsync(string uid, CancellationToken token = default)
    {
        _ = uid;
        _ = token;
        return ValueTask.FromResult(new ValueResult<bool, Guid>(false, default));
    }

    public ValueTask<ValueResult<bool, string>> DeleteGachaItemsAsync(string uid, CancellationToken token = default)
    {
        _ = uid;
        _ = token;
        return ValueTask.FromResult(new ValueResult<bool, string>(false, DisabledMessage));
    }

    public ValueTask<ValueResult<bool, HutaoStatistics>> GetCurrentEventStatisticsAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new ValueResult<bool, HutaoStatistics>(false, default!));
    }
}
