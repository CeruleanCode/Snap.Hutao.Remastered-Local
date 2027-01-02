// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Service.Geetest;

public sealed class GeetestV4Verification
{
    [JsonPropertyName("captcha_id")]
    public string CaptchaId { get; set; } = string.Empty;

    [JsonPropertyName("risk_type")]
    public string RiskType { get; set; } = string.Empty;
}
