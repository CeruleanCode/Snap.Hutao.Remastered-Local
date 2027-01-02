// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Service.Geetest;

public sealed class GeetestV4VerificationPayload
{
    [JsonPropertyName("captcha_version")]
    public string CaptchaVersion { get; set; } = "v4";

    [JsonPropertyName("v4")]
    public GeetestV4VerificationResult V4 { get; set; } = default!;
}
