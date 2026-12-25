// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Service.Update;

[Service(ServiceLifetime.Singleton, typeof(IUpdateService))]
public sealed partial class UpdateService : IUpdateService
{
    [GeneratedConstructor]
    public partial UpdateService(IServiceProvider serviceProvider);

    public string? UpdateInfo { get; set; }

    public ValueTask<CheckUpdateResult> CheckUpdateAsync(CancellationToken token = default)
    {
        _ = token;
        UpdateInfo = SH.ViewModelSettingAlreadyUpdated;
        return ValueTask.FromResult(new CheckUpdateResult { Kind = CheckUpdateResultKind.AlreadyUpdated });
    }

    public ValueTask TriggerUpdateAsync(CheckUpdateResult result, bool isAutomatic = false, CancellationToken token = default)
    {
        _ = result;
        _ = isAutomatic;
        _ = token;
        return default;
    }
}
