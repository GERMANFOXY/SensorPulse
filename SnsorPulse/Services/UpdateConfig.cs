namespace SnsorPulse.Services;

/// <summary>
/// URL to update-manifest.json on your release server (e.g. GitHub Releases).
/// Leave empty to configure only via settings.json → updateManifestUrl.
/// </summary>
public static class UpdateConfig
{
    public const string DefaultManifestUrl =
        "https://github.com/GERMANFOXY/SensorPulse/releases/latest/download/update-manifest.json";
}
