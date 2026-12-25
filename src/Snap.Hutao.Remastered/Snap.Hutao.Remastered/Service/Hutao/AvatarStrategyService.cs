// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Model.Entity;
using Snap.Hutao.Remastered.Model.Primitive;

namespace Snap.Hutao.Remastered.Service.Hutao;

[Service(ServiceLifetime.Singleton, typeof(IAvatarStrategyService))]
public sealed partial class AvatarStrategyService : IAvatarStrategyService
{
    private readonly IAvatarStrategyRepository repository;
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial AvatarStrategyService(IServiceProvider serviceProvider);

    public ValueTask<AvatarStrategy?> GetStrategyByAvatarId(AvatarId avatarId)
    {
        AvatarStrategy? strategy = repository.GetStrategyByAvatarId(avatarId);
        if (strategy is { ChineseStrategyId: 0 } or { OverseaStrategyId: 0 })
        {
            repository.RemoveStrategy(strategy);
            strategy = default;
        }

        return ValueTask.FromResult(strategy);
    }
}
