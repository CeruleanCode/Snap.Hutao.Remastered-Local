// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Service.Yae.Achievement;

namespace Snap.Hutao.Remastered.Service.Yae.Metadata;

internal sealed class YaeNativeLibConfig
{
    public required uint StoreCmdId { get; init; }

    public required uint AchievementCmdId { get; init; }

    public required IReadOnlyDictionary<uint, MethodRva> MethodRva { get; init; }
}
