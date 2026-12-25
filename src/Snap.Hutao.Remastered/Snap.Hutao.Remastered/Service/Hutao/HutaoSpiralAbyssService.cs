// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Web.Hutao.SpiralAbyss;

namespace Snap.Hutao.Remastered.Service.Hutao;

[Service(ServiceLifetime.Scoped, typeof(IHutaoSpiralAbyssService))]
public sealed partial class HutaoSpiralAbyssService : ObjectCacheService, IHutaoSpiralAbyssService
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial HutaoSpiralAbyssService(IServiceProvider serviceProvider);

    public override string TypeName { get; } = nameof(HutaoSpiralAbyssService);

    public ValueTask<Overview> GetOverviewAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<Overview>(default!);
    }

    public ValueTask<IReadOnlyList<AvatarAppearanceRank>> GetAvatarAppearanceRanksAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<AvatarAppearanceRank>>([]);
    }

    public ValueTask<IReadOnlyList<AvatarUsageRank>> GetAvatarUsageRanksAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<AvatarUsageRank>>([]);
    }

    public ValueTask<IReadOnlyList<AvatarConstellationInfo>> GetAvatarConstellationInfosAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<AvatarConstellationInfo>>([]);
    }

    public ValueTask<IReadOnlyList<AvatarCollocation>> GetAvatarCollocationsAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<AvatarCollocation>>([]);
    }

    public ValueTask<IReadOnlyList<WeaponCollocation>> GetWeaponCollocationsAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<WeaponCollocation>>([]);
    }

    public ValueTask<IReadOnlyList<TeamAppearance>> GetTeamAppearancesAsync(bool last = false)
    {
        _ = last;
        return ValueTask.FromResult<IReadOnlyList<TeamAppearance>>([]);
    }
}
