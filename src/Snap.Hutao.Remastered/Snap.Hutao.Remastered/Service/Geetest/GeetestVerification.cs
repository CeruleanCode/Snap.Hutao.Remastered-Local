// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Service.Geetest;

public sealed class GeetestVerification
{
    [JsonPropertyName("success")]
    public int Success { get; set; }

    [JsonPropertyName("gt")]
    public string Gt { get; set; } = default!;

    [JsonPropertyName("challenge")]
    public string Challenge { get; set; } = default!;

    [JsonPropertyName("new_captcha")]
    public int NewCaptcha { get; set; }

    [JsonPropertyName("captcha_version")]
    public string CaptchaVersion { get; set; } = string.Empty;

    [JsonPropertyName("v4")]
    public GeetestV4Verification? V4 { get; set; }
}