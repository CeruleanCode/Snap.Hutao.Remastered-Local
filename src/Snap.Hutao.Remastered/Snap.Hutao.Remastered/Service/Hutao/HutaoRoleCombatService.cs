// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Web.Hutao.RoleCombat;

namespace Snap.Hutao.Remastered.Service.Hutao;

[Service(ServiceLifetime.Scoped, typeof(IHutaoRoleCombatService))]
public sealed partial class HutaoRoleCombatService : ObjectCacheService, IHutaoRoleCombatService
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial HutaoRoleCombatService(IServiceProvider serviceProvider);

    public override string TypeName { get; } = nameof(HutaoRoleCombatService);

    public ValueTask<RoleCombatStatisticsItem> GetRoleCombatStatisticsItemAsync()
    {
        return ValueTask.FromResult<RoleCombatStatisticsItem>(default!);
    }
}
