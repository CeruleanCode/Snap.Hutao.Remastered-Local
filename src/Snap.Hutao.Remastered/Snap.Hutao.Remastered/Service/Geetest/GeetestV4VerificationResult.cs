// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Service.Geetest;

public sealed class GeetestV4VerificationResult
{
    [JsonPropertyName("lot_number")]
    public JsonElement LotNumber { get; set; }

    [JsonPropertyName("captcha_output")]
    public JsonElement CaptchaOutput { get; set; }

    [JsonPropertyName("pass_token")]
    public JsonElement PassToken { get; set; }

    [JsonPropertyName("gen_time")]
    public JsonElement GenTime { get; set; }
}
