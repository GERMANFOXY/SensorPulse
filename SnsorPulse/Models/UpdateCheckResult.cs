namespace SnsorPulse.Models;

public sealed class UpdateCheckResult
{
    public bool HasUpdate { get; init; }
    public UpdateManifest? Manifest { get; init; }
    public string? Error { get; init; }

    public static UpdateCheckResult UpToDate() => new() { HasUpdate = false };

    public static UpdateCheckResult Available(UpdateManifest manifest) =>
        new() { HasUpdate = true, Manifest = manifest };

    public static UpdateCheckResult Failed(string error) =>
        new() { HasUpdate = false, Error = error };
}
