// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Extensions.Caching.Memory;
using Snap.Hutao.Remastered.Core.DependencyInjection.Annotation.HttpClient;
using System.IO;
using System.Net.Http;

namespace Snap.Hutao.Remastered.Service.Yae.Metadata;

[Service(ServiceLifetime.Singleton, typeof(IYaeMetadataService))]
[HttpClient(HttpClientConfiguration.Default)]
internal sealed partial class YaeMetadataService : IYaeMetadataService
{
    private const string MetadataUrl = "https://rin.holohat.work/schicksal/metadata";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    private static readonly string? LocalMetadataPath = TryGetLocalMetadataPath();

    private readonly IHttpClientFactory httpClientFactory;
    private readonly IMemoryCache memoryCache;

    [GeneratedConstructor]
    public partial YaeMetadataService(IServiceProvider serviceProvider);

    public ValueTask<YaeNativeLibConfig?> GetNativeLibConfigAsync(CancellationToken token = default)
    {
        Task<YaeNativeLibConfig?> task = memoryCache.GetOrCreateAsync($"{nameof(YaeMetadataService)}.NativeLibConfig", async entry =>
        {
            try
            {
                byte[]? data = await TryReadLocalMetadataAsync(token).ConfigureAwait(false);
                data ??= await DownloadMetadataAsync(token).ConfigureAwait(false);

                YaeNativeLibConfig? config = YaeMetadataParser.ParseNativeLibConfig(data);
                if (config is null)
                {
                    // A null parse result must be retryable immediately, not cached for six hours.
                    entry.AbsoluteExpiration = DateTimeOffset.MinValue;
                }
                else
                {
                    entry.SetSlidingExpiration(CacheDuration);
                }

                return config;
            }
            catch
            {
                // Sliding expiration is only armed on success, so a failed entry never lingers.
                entry.AbsoluteExpiration = DateTimeOffset.MinValue;
                throw;
            }
        });

        return new ValueTask<YaeNativeLibConfig?>(task);
    }

    private static string? TryGetLocalMetadataPath()
    {
        try
        {
            // 本地排障用：%UserProfile%/Downloads/metadata 存在时优先读取，免去下载
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (string.IsNullOrEmpty(userProfile))
            {
                return default;
            }

            return Path.Combine(userProfile, "Downloads", "metadata");
        }
        catch (Exception)
        {
            return default;
        }
    }

    private static async ValueTask<byte[]?> TryReadLocalMetadataAsync(CancellationToken token)
    {
        string? localMetadataPath = LocalMetadataPath;
        if (string.IsNullOrEmpty(localMetadataPath) || !File.Exists(localMetadataPath))
        {
            return default;
        }

        byte[] data = await File.ReadAllBytesAsync(localMetadataPath, token).ConfigureAwait(false);
        return data.Length > 0 ? data : default;
    }

    private async ValueTask<byte[]> DownloadMetadataAsync(CancellationToken token)
    {
        using HttpClient httpClient = httpClientFactory.CreateClient(nameof(YaeMetadataService));
        return await httpClient.GetByteArrayAsync(MetadataUrl, token).ConfigureAwait(false);
    }
}
