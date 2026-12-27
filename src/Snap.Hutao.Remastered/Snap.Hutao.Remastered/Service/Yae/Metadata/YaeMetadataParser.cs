// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Google.Protobuf;
using Snap.Hutao.Remastered.Core.Protobuf;
using Snap.Hutao.Remastered.Service.Yae.Achievement;

namespace Snap.Hutao.Remastered.Service.Yae.Metadata;

internal static class YaeMetadataParser
{
    // AchievementInfo.native_config: field 5, wire type length-delimited
    private const uint AchievementInfoNativeConfigTag = 42;
    // NativeConfig: field 1 store_cmd_id (varint), field 2 achievement_cmd_id (varint), field 10 method_rva (map)
    private const uint NativeConfigStoreCmdIdTag = 8;
    private const uint NativeConfigAchievementCmdIdTag = 16;
    private const uint NativeConfigMethodRvaTag = 82;

    // Map entry: field 1 key (varint), field 2 value (length-delimited)
    private const uint MapEntryKeyTag = 8;
    private const uint MapEntryValueTag = 18;

    // MethodRva
    private const uint MethodRvaDoCmdTag = 8;
    private const uint MethodRvaUpdateNormalPropTag = 24;
    private const uint MethodRvaNewStringTag = 32;
    private const uint MethodRvaFindGameObjectTag = 40;
    private const uint MethodRvaEventSystemUpdateTag = 48;
    private const uint MethodRvaSimulatePointerClickTag = 56;
    private const uint MethodRvaToUInt16Tag = 64; // older configs named this field "toInt32"
    private const uint MethodRvaTcpStatePtrTag = 72;
    private const uint MethodRvaSharedInfoPtrTag = 80;
    private const uint MethodRvaDecompressTag = 88;

    public static YaeNativeLibConfig? ParseNativeLibConfig(byte[]? data)
    {
        if (data is null || data.Length is 0)
        {
            return null;
        }

        try
        {
            return ParseCore(data);
        }
        catch (InvalidProtocolBufferException)
        {
            return null;
        }
    }

    private static YaeNativeLibConfig? ParseCore(byte[] data)
    {
        uint storeCmdId = 0;
        uint achievementCmdId = 0;
        Dictionary<uint, MethodRva> methodRva = [];
        bool hasNativeConfig = false;

        CodedInputStream input = new(data);
        while (input.TryReadTag(out uint tag))
        {
            switch (tag)
            {
                case AchievementInfoNativeConfigTag:
                    hasNativeConfig = true;
                    using (CodedInputStream nativeConfigStream = input.UnsafeReadLengthDelimitedStream())
                    {
                        ParseNativeConfig(nativeConfigStream, ref storeCmdId, ref achievementCmdId, methodRva);
                    }

                    break;
                default:
                    input.SkipLastField();
                    break;
            }
        }

        if (!hasNativeConfig || methodRva.Count is 0)
        {
            return null;
        }

        return new YaeNativeLibConfig
        {
            StoreCmdId = storeCmdId,
            AchievementCmdId = achievementCmdId,
            MethodRva = methodRva,
        };
    }

    private static void ParseNativeConfig(CodedInputStream input, ref uint storeCmdId, ref uint achievementCmdId, Dictionary<uint, MethodRva> methodRva)
    {
        while (input.TryReadTag(out uint tag))
        {
            switch (tag)
            {
                case NativeConfigStoreCmdIdTag:
                    storeCmdId = input.ReadUInt32();
                    break;
                case NativeConfigAchievementCmdIdTag:
                    achievementCmdId = input.ReadUInt32();
                    break;
                case NativeConfigMethodRvaTag:
                    using (CodedInputStream entryStream = input.UnsafeReadLengthDelimitedStream())
                    {
                        ParseMethodRvaEntry(entryStream, methodRva);
                    }

                    break;
                default:
                    input.SkipLastField();
                    break;
            }
        }
    }

    private static void ParseMethodRvaEntry(CodedInputStream input, Dictionary<uint, MethodRva> methodRva)
    {
        uint key = 0;
        MethodRva? value = null;

        while (input.TryReadTag(out uint tag))
        {
            switch (tag)
            {
                case MapEntryKeyTag:
                    key = input.ReadUInt32();
                    break;
                case MapEntryValueTag:
                    using (CodedInputStream valueStream = input.UnsafeReadLengthDelimitedStream())
                    {
                        value = ParseMethodRvaConfig(valueStream);
                    }

                    break;
                default:
                    input.SkipLastField();
                    break;
            }
        }

        if (value is not null)
        {
            methodRva[key] = value;
        }
    }

    private static MethodRva ParseMethodRvaConfig(CodedInputStream input)
    {
        uint doCmd = 0;
        uint updateNormalProp = 0;
        uint newString = 0;
        uint findGameObject = 0;
        uint eventSystemUpdate = 0;
        uint simulatePointerClick = 0;
        uint toUInt16 = 0;
        uint tcpStatePtr = 0;
        uint sharedInfoPtr = 0;
        uint decompress = 0;

        while (input.TryReadTag(out uint tag))
        {
            switch (tag)
            {
                case MethodRvaDoCmdTag:
                    doCmd = input.ReadUInt32();
                    break;
                case MethodRvaUpdateNormalPropTag:
                    updateNormalProp = input.ReadUInt32();
                    break;
                case MethodRvaNewStringTag:
                    newString = input.ReadUInt32();
                    break;
                case MethodRvaFindGameObjectTag:
                    findGameObject = input.ReadUInt32();
                    break;
                case MethodRvaEventSystemUpdateTag:
                    eventSystemUpdate = input.ReadUInt32();
                    break;
                case MethodRvaSimulatePointerClickTag:
                    simulatePointerClick = input.ReadUInt32();
                    break;
                case MethodRvaToUInt16Tag:
                    toUInt16 = input.ReadUInt32();
                    break;
                case MethodRvaTcpStatePtrTag:
                    tcpStatePtr = input.ReadUInt32();
                    break;
                case MethodRvaSharedInfoPtrTag:
                    sharedInfoPtr = input.ReadUInt32();
                    break;
                case MethodRvaDecompressTag:
                    decompress = input.ReadUInt32();
                    break;
                default:
                    input.SkipLastField();
                    break;
            }
        }

        return new MethodRva
        {
            DoCmd = doCmd,
            UpdateNormalProperty = updateNormalProp,
            NewString = newString,
            FindGameObject = findGameObject,
            EventSystemUpdate = eventSystemUpdate,
            SimulatePointerClick = simulatePointerClick,
            ToUInt16 = toUInt16,
            LegacyToInt32 = null,
            TcpStatePtr = tcpStatePtr,
            SharedInfoPtr = sharedInfoPtr,
            Decompress = decompress,
        };
    }
}
