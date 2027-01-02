using Snap.Hutao.Remastered.Web.Bridge.Model;

namespace Snap.Hutao.Remastered.Test.RuntimeBehavior;

[TestClass]
public sealed class DataSignV2PayloadTest
{
    private static DataSignV2Payload Deserialize(string json)
    {
        return JsonSerializer.Deserialize<DataSignV2Payload>(json)!;
    }

    [TestMethod]
    public void GameRecordQueryUsesSortedKeyValuePairs()
    {
        DataSignV2Payload payload = Deserialize("""
            {"query":{"server":"cn_gf01","role_id":"234257494"},"body":""}
            """);

        Assert.AreEqual("role_id=234257494&server=cn_gf01", payload.GetQueryParam());
    }

    [TestMethod]
    public void BooleansAreLowercaseAndUnquoted()
    {
        DataSignV2Payload payload = Deserialize("""
            {"query":{"off":false,"is_high":true,"captcha_version":"v4","size":1},"body":""}
            """);

        Assert.AreEqual("captcha_version=v4&is_high=true&off=false&size=1", payload.GetQueryParam());
    }

    [TestMethod]
    public void EmptyQueryProducesEmptyString()
    {
        DataSignV2Payload payload = Deserialize("""
            {"query":{},"body":""}
            """);

        Assert.AreEqual(string.Empty, payload.GetQueryParam());
    }
}
