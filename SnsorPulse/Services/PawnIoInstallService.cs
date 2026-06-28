using System.Diagnostics;
using System.IO;
using System.Net.Http;
using LibreHardwareMonitor.PawnIo;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class PawnIoInstallService
{
    private const int ExitSuccessRebootRequired = 3010;

    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromMinutes(5)
    };

    public const string DownloadUrl =
        "https://github.com/namazso/PawnIO.Setup/releases/latest/download/PawnIO_setup.exe";

    public static bool IsInstalled => PawnIo.IsInstalled;

    public async Task<PawnIoInstallResult> InstallAsync(
        IProgress<double>? downloadProgress = null,
        IProgress<string>? statusProgress = null,
        CancellationToken cancellationToken = default)
    {
        if (PawnIo.IsInstalled)
            return PawnIoInstallResult.AlreadyPresent();

        var folder = Path.Combine(Path.GetTempPath(), "SensorPulse", "pawnio");
        Directory.CreateDirectory(folder);
        var setupPath = Path.Combine(folder, "PawnIO_setup.exe");

        try
        {
            statusProgress?.Report(L10n.Get("PawnIoInstallDownloading"));
            await DownloadAsync(setupPath, downloadProgress, cancellationToken).ConfigureAwait(false);

            statusProgress?.Report(L10n.Get("PawnIoInstallRunning"));
            var exitCode = RunSetup(setupPath);

            if (exitCode is 0 or ExitSuccessRebootRequired)
            {
                if (PawnIo.IsInstalled)
                    return PawnIoInstallResult.Ok(exitCode == ExitSuccessRebootRequired);

                if (exitCode == ExitSuccessRebootRequired)
                    return PawnIoInstallResult.Ok(needsReboot: true);

                return PawnIoInstallResult.Fail("PawnIoInstallVerifyFailed");
            }

            return PawnIoInstallResult.Fail("PawnIoInstallFailed");
        }
        catch (OperationCanceledException)
        {
            return PawnIoInstallResult.Fail("PawnIoInstallCancelled");
        }
        catch
        {
            return PawnIoInstallResult.Fail("PawnIoInstallFailed");
        }
    }

    private static async Task DownloadAsync(
        string targetPath,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        if (File.Exists(targetPath))
            File.Delete(targetPath);

        using var response = await Http.GetAsync(
            DownloadUrl,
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
    }

    private static int RunSetup(string setupPath)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = setupPath,
            Arguments = "-install -silent",
            UseShellExecute = true,
            CreateNoWindow = true,
        };

        if (!Environment.IsPrivilegedProcess)
            startInfo.Verb = "runas";

        using var process = Process.Start(startInfo);
        if (process is null)
            throw new InvalidOperationException("pawnio_start_failed");

        process.WaitForExit();
        return process.ExitCode;
    }
}
