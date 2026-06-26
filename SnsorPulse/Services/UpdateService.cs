using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class UpdateService
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(45)
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static Version CurrentVersion =>
        Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

    public static string CurrentVersionLabel => FormatVersion(CurrentVersion);

    public static string FormatVersion(Version version) => $"v{version.Major}.{version.Minor}.{version.Build}";

    public static string ResolveManifestUrl(AppSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.UpdateManifestUrl))
            return settings.UpdateManifestUrl.Trim();

        return UpdateConfig.DefaultManifestUrl.Trim();
    }

    public async Task<UpdateCheckResult> CheckAsync(string manifestUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(manifestUrl))
            return UpdateCheckResult.Failed("no_manifest_url");

        try
        {
            var json = await Http.GetStringAsync(manifestUrl, cancellationToken).ConfigureAwait(false);
            var manifest = JsonSerializer.Deserialize<UpdateManifest>(json, JsonOptions);
            if (manifest is null || string.IsNullOrWhiteSpace(manifest.Version))
                return UpdateCheckResult.Failed("invalid_manifest");

            if (string.IsNullOrWhiteSpace(manifest.DownloadUrl))
                manifest.DownloadUrl = ResolveDownloadUrl(manifestUrl, manifest.Version);

            if (!Version.TryParse(manifest.Version, out var remoteVersion))
                return UpdateCheckResult.Failed("invalid_version");

            if (remoteVersion <= CurrentVersion)
                return UpdateCheckResult.UpToDate();

            return UpdateCheckResult.Available(manifest);
        }
        catch (Exception ex)
        {
            return UpdateCheckResult.Failed(ex.Message);
        }
    }

    public async Task<string> DownloadAsync(
        UpdateManifest manifest,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var folder = Path.Combine(Path.GetTempPath(), "SensorPulse", "updates");
        Directory.CreateDirectory(folder);

        var targetPath = Path.Combine(folder, $"SensorPulse-{manifest.Version}.exe");
        if (File.Exists(targetPath))
            File.Delete(targetPath);

        using var response = await Http.GetAsync(
            manifest.DownloadUrl,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var total = response.Content.Headers.ContentLength ?? -1;
        await using var input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var output = File.Create(targetPath);

        var buffer = new byte[81920];
        long readTotal = 0;
        int read;
        while ((read = await input.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
            readTotal += read;
            if (total > 0)
                progress?.Report(readTotal / (double)total);
        }

        progress?.Report(1);

        if (!string.IsNullOrWhiteSpace(manifest.Sha256))
        {
            var hash = await ComputeSha256Async(targetPath, cancellationToken).ConfigureAwait(false);
            if (!hash.Equals(manifest.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(targetPath);
                throw new InvalidOperationException("checksum_mismatch");
            }
        }

        return targetPath;
    }

    public void ApplyAndRestart(string downloadedPath, string targetPath)
    {
        var batchPath = Path.Combine(Path.GetTempPath(), "SensorPulse", "apply-update.cmd");
        Directory.CreateDirectory(Path.GetDirectoryName(batchPath)!);

        var script = $"""
            @echo off
            ping 127.0.0.1 -n 3 > nul
            move /Y "{downloadedPath}" "{targetPath}"
            start "" "{targetPath}"
            del "%~f0"
            """;

        File.WriteAllText(batchPath, script);

        Process.Start(new ProcessStartInfo
        {
            FileName = batchPath,
            UseShellExecute = true,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        });
    }

    private static string ResolveDownloadUrl(string manifestUrl, string version)
    {
        if (!Uri.TryCreate(manifestUrl, UriKind.Absolute, out var manifestUri))
            return "";

        var baseUrl = manifestUrl[..manifestUrl.LastIndexOf('/')];
        return $"{baseUrl}/SensorPulse.exe";
    }

    private static async Task<string> ComputeSha256Async(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexString(hash);
    }
}
