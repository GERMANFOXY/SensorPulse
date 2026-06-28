namespace SnsorPulse.Models;

public sealed class PawnIoInstallResult
{
    public bool Success { get; init; }
    public bool NeedsReboot { get; init; }
    public bool AlreadyInstalled { get; init; }
    public string? ErrorKey { get; init; }

    public static PawnIoInstallResult Ok(bool needsReboot = false) =>
        new() { Success = true, NeedsReboot = needsReboot };

    public static PawnIoInstallResult AlreadyPresent() =>
        new() { Success = true, AlreadyInstalled = true };

    public static PawnIoInstallResult Fail(string errorKey) =>
        new() { Success = false, ErrorKey = errorKey };
}
