// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Model.Metadata;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Snap.Hutao.Remastered.Web.Endpoint.Hutao;

/// <remarks>
/// Statically reachable on purpose: XAML value converters (which build icon urls from their static field
/// initializers and <c>Convert</c> methods) are instantiated by the XAML parser and cannot take injected
/// services. The domain itself is owned by <see cref="IServerDomainService"/>.
/// </remarks>
public static class StaticResourcesEndpoints
{
    private const string OfficialGameRecordRoot = "https://upload-bbs.miyoushe.com/game_record/genshin";
    private const string OfficialGameRecordHost = "upload-bbs.miyoushe.com";
    private const string OfficialGameRecordPathPrefix = "/game_record/genshin/";
    private const string MirrorRoot = "https://enka.network/ui";
    private const string OfficialPlaceholderETag = "\"3E069931B48A7875F82C9F079E4F213E\"";
    private const string OfficialPlaceholderContentMD5 = "PgaZMbSKeHX4LJ8Hnk8hPg==";
    private const long OfficialPlaceholderLength = 55633;
    private const string CharacterIconDirectory = "character_icon";
    private const string CharacterSideIconDirectory = "character_side_icon";
    private const string CharacterCardIconDirectory = "character_card_icon";
    private const string EquipIconDirectory = "equip";
    private const string TalentIconDirectory = "constellation_icon";
    private const string ChapterIconDirectory = "city_icon";
    private const string LocalIconPlaceholder = "ms-appx:///Resource/Icon/UI_Icon_Paimon.png";

    public static string Root { get => ServerDomainService.Current.GetApiRoot(); }

    public static Uri UIIconNone { get => StaticRaw("Bg", "UI_Icon_None.png").ToUri(); }

    public static Uri UIItemIconNone { get => StaticRaw("Bg", "UI_ItemIcon_None.png").ToUri(); }

    public static Uri UIAvatarIconSideNone { get => StaticRaw("AvatarIcon", "UI_AvatarIcon_Side_None.png").ToUri(); }

    // The icon of an UnknownMetadata stand-in. It only exists under ItemIcon, whichever icon kind asks for it.
    public static Uri ItemIconUnknown { get => StaticRaw("ItemIcon", $"{UnknownMetadata.UnknownIconName}.png").ToUri(); }

    public static string StaticRaw(string category, string fileName)
    {
        return string.Intern(ResolveStaticRaw(category, fileName));
    }

    internal static bool TryGetImageMirrorUri(Uri uri, [NotNullWhen(true)] out Uri? mirrorUri)
    {
        mirrorUri = default;
        if (uri.Scheme != Uri.UriSchemeHttps
            || !uri.Host.Equals(OfficialGameRecordHost, StringComparison.OrdinalIgnoreCase)
            || !uri.AbsolutePath.StartsWith(OfficialGameRecordPathPrefix, StringComparison.Ordinal))
        {
            return false;
        }

        string fileName = Path.GetFileName(uri.AbsolutePath);
        if (string.IsNullOrEmpty(fileName))
        {
            return false;
        }

        mirrorUri = new Uri($"{MirrorRoot}/{fileName}");
        return true;
    }

    // The official CDN answers 200 with a generic "missing picture" placeholder for unknown objects.
    internal static bool IsOfficialPlaceholderImage(Uri uri, HttpResponseMessage responseMessage)
    {
        if (!uri.Host.Equals(OfficialGameRecordHost, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        HttpContentHeaders headers = responseMessage.Content.Headers;
        bool isPlaceholderDigest = string.Equals(responseMessage.Headers.ETag?.Tag, OfficialPlaceholderETag, StringComparison.OrdinalIgnoreCase)
            || string.Equals(headers.ContentMD5 is { } md5 ? Convert.ToBase64String(md5) : null, OfficialPlaceholderContentMD5, StringComparison.Ordinal);
        return headers.ContentLength == OfficialPlaceholderLength && isPlaceholderDigest;
    }

    private static string ResolveStaticRaw(string category, string fileName)
    {
        string? officialRelativePath = category switch
        {
            "AvatarIcon" => ResolveOfficialAvatarIconPath(fileName),
            "AvatarCard" => $"{CharacterCardIconDirectory}/{fileName}",
            "EquipIcon" or "RelicIcon" => $"{EquipIconDirectory}/{fileName}",
            "Talent" => $"{TalentIconDirectory}/{fileName}",
            "ChapterIcon" => $"{ChapterIconDirectory}/{fileName}",
            _ => null,
        };

        if (officialRelativePath is not null)
        {
            return $"{OfficialGameRecordRoot}/{officialRelativePath}";
        }

        return category switch
        {
            "Bg" when fileName.StartsWith("UI_QUALITY_", StringComparison.Ordinal) => $"ms-appx:///Resource/ItemIcon/{fileName}",
            "Bg" or "Property" => LocalIconPlaceholder,
            "IconElement" when TryGetElementIcon(fileName, out string? elementIcon) => elementIcon,
            "IconElement" => LocalIconPlaceholder,
            "ItemIcon" when fileName == $"{UnknownMetadata.UnknownIconName}.png" => LocalIconPlaceholder,
            _ => $"{MirrorRoot}/{fileName}",
        };
    }

    private static string? ResolveOfficialAvatarIconPath(string fileName)
    {
        if (fileName is "UI_AvatarIcon_None.png" or "UI_AvatarIcon_Side_None.png")
        {
            return null;
        }

        return fileName.Contains("_Side_", StringComparison.Ordinal)
            ? $"{CharacterSideIconDirectory}/{fileName}"
            : $"{CharacterIconDirectory}/{fileName}";
    }

    private static bool TryGetElementIcon(string fileName, [NotNullWhen(true)] out string? icon)
    {
        const string prefix = "UI_Icon_Element_";
        const string extension = ".png";
        if (fileName.StartsWith(prefix, StringComparison.Ordinal) && fileName.EndsWith(extension, StringComparison.Ordinal) && fileName.Length > prefix.Length + extension.Length)
        {
            string element = fileName[prefix.Length..^extension.Length];
            icon = $"ms-appx:///Resource/Icon/UI_Gcg_Buff_Common_Element_{element}.png";
            return true;
        }

        icon = null;
        return false;
    }

    public static string StaticZip(string fileName)
    {
        return $"{Root}/static/zip/{fileName}.zip";
    }

    public static string StaticSize()
    {
        return $"{Root}/static/size";
    }
}
