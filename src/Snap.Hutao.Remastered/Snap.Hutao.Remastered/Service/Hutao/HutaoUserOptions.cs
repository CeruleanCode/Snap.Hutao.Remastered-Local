// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Remastered.Core;

namespace Snap.Hutao.Remastered.Service.Hutao;

[Service(ServiceLifetime.Singleton)]
public sealed partial class HutaoUserOptions : ObservableObject
{
    private readonly IServiceProvider serviceProvider;
    private readonly ITaskContext taskContext;
    private readonly IMessenger messenger;

    [GeneratedConstructor]
    public partial HutaoUserOptions(IServiceProvider serviceProvider);

    [ObservableProperty]
    public partial bool IsLoggedIn { get; set; }

    public string? UserName
    {
        get;
        set => SetProperty(ref field, value);
    }

    [ObservableProperty]
    public partial bool IsHutaoCloudAllowed { get; set; }

    [ObservableProperty]
    public partial string? CloudExpireAt { get; set; }

    [ObservableProperty]
    public partial bool IsHutaoCdnAllowed { get; set; }

    [ObservableProperty]
    public partial string? CdnExpireAt { get; set; }

    [ObservableProperty]
    public partial bool IsDeveloper { get; set; }

    [ObservableProperty]
    public partial bool IsMaintainer { get; set; }

    public ValueTask<string?> GetActualUserNameAsync()
    {
        return ValueTask.FromResult<string?>(null);
    }

    public ValueTask<ValueResult<bool, string?>> GetIsHutaoCloudAllowedAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult(new ValueResult<bool, string?>(false, null));
    }

    public ValueTask<string?> GetAccessTokenAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult<string?>(null);
    }

    public ValueTask InitializeAsync(CancellationToken token = default)
    {
        _ = token;
        return default;
    }

    public Task WaitUserInfoInitializationAsync()
    {
        return Task.CompletedTask;
    }

    public ValueTask LoginAsync(string username, string password, bool resuming = false, CancellationToken token = default)
    {
        _ = username;
        _ = password;
        _ = resuming;
        _ = token;
        return default;
    }

    public ValueTask RegisterAsync(string username, string password, string verifyCode, CancellationToken token = default)
    {
        _ = username;
        _ = password;
        _ = verifyCode;
        _ = token;
        return default;
    }

    public ValueTask ResetUserNameAsync(string username, string newUserName, string verifyCode, string newVerifyCode, CancellationToken token = default)
    {
        _ = username;
        _ = newUserName;
        _ = verifyCode;
        _ = newVerifyCode;
        _ = token;
        return default;
    }

    public ValueTask ResetPasswordAsync(string username, string password, string verifyCode, CancellationToken token = default)
    {
        _ = username;
        _ = password;
        _ = verifyCode;
        _ = token;
        return default;
    }

    public ValueTask RefreshTokenAsync(string username, string refreshToken, CancellationToken token = default)
    {
        _ = username;
        _ = refreshToken;
        _ = token;
        return default;
    }

    public ValueTask RefreshUserInfoAsync(CancellationToken token = default)
    {
        _ = token;
        return default;
    }

    public ValueTask UnregisterAsync(string username, string password, string verifyCode, CancellationToken token = default)
    {
        _ = username;
        _ = password;
        _ = verifyCode;
        _ = token;
        return default;
    }

    public ValueTask LogoutAsync(CancellationToken token = default)
    {
        _ = token;
        IsLoggedIn = false;
        UserName = null;
        IsHutaoCloudAllowed = false;
        CloudExpireAt = null;
        IsHutaoCdnAllowed = false;
        CdnExpireAt = null;
        IsDeveloper = false;
        IsMaintainer = false;
        return default;
    }

    public ValueTask UseRedeemCodeAsync(string code, CancellationToken token = default)
    {
        _ = code;
        _ = token;
        return default;
    }
}
