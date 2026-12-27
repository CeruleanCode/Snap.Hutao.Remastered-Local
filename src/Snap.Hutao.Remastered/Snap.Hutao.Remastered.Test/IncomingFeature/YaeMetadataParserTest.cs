// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.IO;
using Snap.Hutao.Remastered.Service.Yae.Achievement;
using Snap.Hutao.Remastered.Service.Yae.Metadata;

namespace Snap.Hutao.Remastered.Test.IncomingFeature;

[TestClass]
public class YaeMetadataParserTest
{
    private const string FixtureRelativePath = "artifacts/yae/schicksal-metadata";

    [TestMethod]
    public void RealFixtureParsesNativeConfig()
    {
        string? fixturePath = FindFixture();
        if (fixturePath is null)
        {
            Assert.Inconclusive("fixture not found");
            return;
        }

        byte[] data = File.ReadAllBytes(fixturePath);
        YaeNativeLibConfig? config = YaeMetadataParser.ParseNativeLibConfig(data);

        Assert.IsNotNull(config);
        Assert.AreEqual(28546u, config.StoreCmdId);
        Assert.AreEqual(23781u, config.AchievementCmdId);

        Assert.IsTrue(config.MethodRva.TryGetValue(0xd5de2b76u, out MethodRva? first));
        Assert.IsNotNull(first);
        Assert.AreEqual(142191824u, first.UpdateNormalProperty);
        Assert.AreEqual(114450240u, first.Decompress);
        Assert.AreEqual(91166320u, first.TcpStatePtr);
        Assert.AreEqual(91166328u, first.SharedInfoPtr);
        Assert.IsNotNull(first.ToUInt16);
        Assert.AreEqual(347430928u, first.ToUInt16.Value);
        Assert.IsNull(first.LegacyToInt32);

        Assert.IsTrue(config.MethodRva.TryGetValue(0x1be82e2bu, out MethodRva? second));
        Assert.IsNotNull(second);
        Assert.AreEqual(142155600u, second.UpdateNormalProperty);
        Assert.IsNotNull(second.ToUInt16);
        Assert.AreEqual(347495296u, second.ToUInt16.Value);
    }

    [TestMethod]
    public void NullEmptyOrGarbageReturnsNull()
    {
        Assert.IsNull(YaeMetadataParser.ParseNativeLibConfig(null));
        Assert.IsNull(YaeMetadataParser.ParseNativeLibConfig([]));
        Assert.IsNull(YaeMetadataParser.ParseNativeLibConfig([0xFF, 0xFF, 0xFF, 0xFF]));

        // Truncated varint / dangling length-delimited length must not throw.
        Assert.IsNull(YaeMetadataParser.ParseNativeLibConfig([0x2A, 0x80]));
        Assert.IsNull(YaeMetadataParser.ParseNativeLibConfig([0x2A, 0x05]));
    }

    [TestMethod]
    public void MissingMapReturnsNull()
    {
        // NativeConfig with only store/achievement cmd ids, no method_rva entries.
        byte[] nativeConfig = [0x08, 0x01, 0x10, 0x02];
        byte[] data = WrapField(5, nativeConfig);

        YaeNativeLibConfig? config = YaeMetadataParser.ParseNativeLibConfig(data);
        Assert.IsNull(config);
    }

    [TestMethod]
    public void Tag64MapsToToUInt16()
    {
        byte[] methodRva = [0x40, 0x03]; // field 8 (tag 64) = 3
        byte[] entry = [0x08, 0x10]; // key = 16
        entry = Concat(entry, WrapField(2, methodRva)); // value = method rva
        byte[] nativeConfig = Concat([0x08, 0x05, 0x10, 0x06], WrapField(10, entry));
        byte[] data = WrapField(5, nativeConfig);

        YaeNativeLibConfig? config = YaeMetadataParser.ParseNativeLibConfig(data);

        Assert.IsNotNull(config);
        Assert.AreEqual(5u, config.StoreCmdId);
        Assert.AreEqual(6u, config.AchievementCmdId);
        Assert.IsTrue(config.MethodRva.TryGetValue(16u, out MethodRva? parsed));
        Assert.IsNotNull(parsed);
        Assert.AreEqual(3u, parsed.ToUInt16);
        Assert.IsNull(parsed.LegacyToInt32);
    }

    private static byte[] WrapField(int fieldNumber, byte[] payload)
    {
        byte[] tag = [(byte)((fieldNumber << 3) | 2)];
        return [.. tag, .. WriteVarint((uint)payload.Length), .. payload];
    }

    private static byte[] WriteVarint(uint value)
    {
        List<byte> bytes = [];
        while (value >= 0x80)
        {
            bytes.Add((byte)((value & 0x7F) | 0x80));
            value >>= 7;
        }

        bytes.Add((byte)value);
        return [.. bytes];
    }

    private static byte[] Concat(byte[] a, byte[] b)
    {
        byte[] result = new byte[a.Length + b.Length];
        Buffer.BlockCopy(a, 0, result, 0, a.Length);
        Buffer.BlockCopy(b, 0, result, a.Length, b.Length);
        return result;
    }

    private static string? FindFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        for (int i = 0; i < 10 && directory is not null; i++)
        {
            string candidate = Path.Combine(directory.FullName, FixtureRelativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
