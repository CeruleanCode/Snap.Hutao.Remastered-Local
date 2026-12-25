// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core;
using Snap.Hutao.Remastered.Core.ExceptionService;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Snap.Hutao.Remastered.Service.Game.Island;

internal static class ContentDeliveryManifest
{
    private const string ExpectedRepository = "CeruleanCode/Snap.ContentDelivery";
    private const string FullTrustFileName = "Snap.Hutao.Remastered.FullTrust.exe";
    private const string PublicKeyPem = """
        -----BEGIN PUBLIC KEY-----
        MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEj53UgVeSlJPJoD4ggmExQiPZTPvC
        Eirlqes3fA0lUN3Kp7D4wuaGX1WGE5HZMJIjjbEWpzoWFqH5YhHYPQnRew==
        -----END PUBLIC KEY-----
        """;

    public static string RepositoryDirectory => Path.Combine(HutaoRuntime.GetDataRepositoryDirectory(), "Snap.ContentDelivery");

    public static string VerifyFullTrust(string repositoryDirectory)
    {
        using JsonDocument document = LoadVerifiedManifest(repositoryDirectory, out string repositoryRoot);
        if (!document.RootElement.TryGetProperty("fullTrust", out JsonElement fullTrust))
        {
            throw Fail("Manifest is missing fullTrust.");
        }

        return VerifyArtifact(fullTrust, repositoryRoot, FullTrustFileName);
    }

    public static string VerifyIsland(string repositoryDirectory, string gameVersion)
    {
        using JsonDocument document = LoadVerifiedManifest(repositoryDirectory, out string repositoryRoot);
        if (!document.RootElement.TryGetProperty("island", out JsonElement islands) || islands.ValueKind != JsonValueKind.Array)
        {
            throw Fail("Manifest is missing island.");
        }

        foreach (JsonElement entry in islands.EnumerateArray())
        {
            if (entry.TryGetProperty("gameVersion", out JsonElement version) && string.Equals(version.GetString(), gameVersion, StringComparison.Ordinal))
            {
                string expectedName = $"Snap.Hutao.Remastered.UnlockerIsland_{gameVersion}.dll";
                return VerifyArtifact(entry, repositoryRoot, expectedName);
            }
        }

        throw HutaoException.InvalidOperation(SH.ServiceGameIslandTargetVersionFileNotExists);
    }

    private static JsonDocument LoadVerifiedManifest(string repositoryDirectory, out string repositoryRoot)
    {
        repositoryRoot = Path.GetFullPath(repositoryDirectory);
        string manifestPath = Path.Combine(repositoryRoot, "manifest.json");
        string signaturePath = Path.Combine(repositoryRoot, "manifest.sig");
        if (!File.Exists(manifestPath) || !File.Exists(signaturePath))
        {
            throw Fail("manifest.json or manifest.sig is missing.");
        }

        byte[] manifestBytes = File.ReadAllBytes(manifestPath);
        byte[] signatureBytes;
        try
        {
            signatureBytes = Convert.FromBase64String(File.ReadAllText(signaturePath).Trim());
        }
        catch (FormatException)
        {
            throw Fail("manifest.sig is not valid base64.");
        }

        using ECDsa ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(PublicKeyPem);
        if (!ecdsa.VerifyData(manifestBytes, signatureBytes, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence))
        {
            throw Fail("manifest.sig is invalid.");
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(manifestBytes);
        }
        catch (JsonException)
        {
            throw Fail("manifest.json is invalid JSON.");
        }

        try
        {
            JsonElement root = document.RootElement;
            if (!root.TryGetProperty("schemaVersion", out JsonElement schemaVersion) || schemaVersion.GetInt32() != 1)
            {
                throw Fail("Unsupported manifest schemaVersion.");
            }

            if (!root.TryGetProperty("repository", out JsonElement repository) || !string.Equals(repository.GetString(), ExpectedRepository, StringComparison.Ordinal))
            {
                throw Fail("Unexpected manifest repository.");
            }

            return document;
        }
        catch
        {
            document.Dispose();
            throw;
        }
    }

    private static string VerifyArtifact(JsonElement artifact, string repositoryRoot, string expectedFileName)
    {
        if (artifact.ValueKind != JsonValueKind.Object)
        {
            throw Fail("Artifact entry is not an object.");
        }

        string? fileName = artifact.TryGetProperty("fileName", out JsonElement fileNameElement) ? fileNameElement.GetString() : null;
        if (!string.Equals(fileName, expectedFileName, StringComparison.Ordinal))
        {
            throw Fail($"Unexpected artifact file name: {fileName ?? "<null>"}");
        }

        if (expectedFileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || expectedFileName is "." or "..")
        {
            throw Fail("Artifact file name is not a safe relative path.");
        }

        string path = Path.GetFullPath(Path.Combine(repositoryRoot, expectedFileName));
        string rootWithSeparator = Path.TrimEndingDirectorySeparator(repositoryRoot) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            throw Fail("Artifact path escapes the repository directory.");
        }

        FileInfo info = new(path);
        if (!info.Exists)
        {
            throw Fail($"Artifact is missing: {expectedFileName}");
        }

        long expectedSize = artifact.GetProperty("size").GetInt64();
        if (info.Length != expectedSize)
        {
            throw Fail($"Artifact size mismatch: {expectedFileName}");
        }

        byte[] expectedHash;
        try
        {
            expectedHash = Convert.FromHexString(artifact.GetProperty("sha256").GetString() ?? string.Empty);
        }
        catch (FormatException)
        {
            throw Fail($"Artifact SHA-256 is not valid hex: {expectedFileName}");
        }

        if (expectedHash.Length != SHA256.HashSizeInBytes)
        {
            throw Fail($"Artifact SHA-256 has the wrong length: {expectedFileName}");
        }

        byte[] actualHash;
        using (FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            actualHash = SHA256.HashData(stream);
        }

        if (!CryptographicOperations.FixedTimeEquals(expectedHash, actualHash))
        {
            throw Fail($"Artifact SHA-256 mismatch: {expectedFileName}");
        }

        return path;
    }

    private static Exception Fail(string message)
    {
        return HutaoException.InvalidOperation($"Content delivery verification failed: {message}");
    }
}
