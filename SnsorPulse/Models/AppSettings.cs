namespace SnsorPulse.Models;

public sealed class AppSettings
{
    public string Language { get; set; } = "de";
    public string Theme { get; set; } = "dark";

    public bool MinimizeToTray { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public bool StartMinimized { get; set; }

    public bool OverlayVisible { get; set; }
    public double OverlayOpacity { get; set; } = 0.85;
    public double OverlayFontSize { get; set; } = 22;
    public double OverlayLeft { get; set; } = 20;
    public double OverlayTop { get; set; } = 20;

    public bool HotkeyEnabled { get; set; } = true;
    public bool HotkeyCtrl { get; set; } = true;
    public bool HotkeyShift { get; set; } = true;
    public bool HotkeyAlt { get; set; }
    public string HotkeyKey { get; set; } = "F";

    public bool AlertsEnabled { get; set; } = true;
    public int AlertCpuTempC { get; set; } = 85;
    public int AlertGpuTempC { get; set; } = 90;
    public int AlertRamPercent { get; set; } = 90;

    public int ChartMinutes { get; set; } = 10;

    public bool AutoCheckUpdates { get; set; } = true;
    public string UpdateManifestUrl { get; set; } = "";
    public long LastUpdateCheckTicks { get; set; }

    public static AppSettings CreateDefault() => new();
}
