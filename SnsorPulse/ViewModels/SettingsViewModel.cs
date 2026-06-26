using SnsorPulse.Helpers;
using SnsorPulse.Models;
using SnsorPulse.Services;

namespace SnsorPulse.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settings;
    private readonly UpdateCoordinator? _updates;
    private AppSettings _edit;

    public SettingsViewModel(SettingsService settings, UpdateCoordinator? updates = null)
    {
        _settings = settings;
        _updates = updates;
        _edit = Clone(settings.Current);
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => CancelRequested?.Invoke());
        CheckUpdatesCommand = new RelayCommand(() => _ = CheckForUpdatesAsync());
        L10n.LanguageChanged += OnLanguageChanged;
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand CheckUpdatesCommand { get; }

    public event Action? Saved;
    public event Action? CancelRequested;

    public string Title => L10n.Get("SettingsTitle");
    public string GeneralHeader => L10n.Get("SettingsGeneral");
    public string GeneralHint => L10n.Get("SettingsGeneralHint");
    public string OverlayHeader => L10n.Get("SettingsOverlay");
    public string OverlayHint => L10n.Get("SettingsOverlayHint");
    public string AlertsHeader => L10n.Get("SettingsAlerts");
    public string AlertsHint => L10n.Get("SettingsAlertsHint");
    public string PrivacyHeader => L10n.Get("SettingsPrivacy");
    public string SaveLabel => L10n.Get("Save");
    public string CancelLabel => L10n.Get("Cancel");
    public string LanguageLabel => L10n.Get("Language");
    public string ThemeLabel => L10n.Get("Theme");
    public string MinimizeToTrayLabel => L10n.Get("MinimizeToTray");
    public string MinimizeToTrayDesc => L10n.Get("MinimizeToTrayDesc");
    public string StartWithWindowsLabel => L10n.Get("StartWithWindows");
    public string StartWithWindowsDesc => L10n.Get("StartWithWindowsDesc");
    public string StartMinimizedLabel => L10n.Get("StartMinimized");
    public string StartMinimizedDesc => L10n.Get("StartMinimizedDesc");
    public string ChartDurationLabel => L10n.Get("ChartDuration");
    public string ChartDurationDesc => L10n.Get("ChartDurationDesc");
    public string OverlayOpacityLabel => L10n.Get("OverlayOpacity");
    public string OverlayFontSizeLabel => L10n.Get("OverlayFontSize");
    public string HotkeyEnabledLabel => L10n.Get("HotkeyEnabled");
    public string HotkeyCtrlLabel => L10n.Get("HotkeyCtrl");
    public string HotkeyShiftLabel => L10n.Get("HotkeyShift");
    public string HotkeyAltLabel => L10n.Get("HotkeyAlt");
    public string HotkeyKeyLabel => L10n.Get("HotkeyKeyLabel");
    public string HotkeyKeyDesc => L10n.Get("HotkeyKeyDesc");
    public string AlertsEnabledLabel => L10n.Get("AlertsEnabled");
    public string AlertCpuLabel => L10n.Get("AlertCpuThreshold");
    public string AlertGpuLabel => L10n.Get("AlertGpuThreshold");
    public string AlertRamLabel => L10n.Get("AlertRamThreshold");
    public string UpdatesHeader => L10n.Get("SettingsUpdates");
    public string UpdatesHint => L10n.Get("SettingsUpdatesHint");
    public string AutoCheckUpdatesLabel => L10n.Get("AutoCheckUpdates");
    public string UpdateManifestUrlLabel => L10n.Get("UpdateManifestUrlLabel");
    public string UpdateManifestUrlDesc => L10n.Get("UpdateManifestUrlDesc");
    public string CheckForUpdatesLabel => L10n.Get("CheckForUpdates");
    public string AppVersionLabel => L10n.Get("AppVersionLabel");
    public string AppVersion => UpdateService.CurrentVersionLabel;
    public string AppVersionLine => $"{AppVersionLabel}: {AppVersion}";

    public string Language
    {
        get => _edit.Language;
        set { _edit.Language = value; OnPropertyChanged(nameof(Language)); }
    }

    public string Theme
    {
        get => _edit.Theme;
        set { _edit.Theme = value; OnPropertyChanged(nameof(Theme)); }
    }

    public bool MinimizeToTray
    {
        get => _edit.MinimizeToTray;
        set { _edit.MinimizeToTray = value; OnPropertyChanged(nameof(MinimizeToTray)); }
    }

    public bool StartWithWindows
    {
        get => _edit.StartWithWindows;
        set { _edit.StartWithWindows = value; OnPropertyChanged(nameof(StartWithWindows)); }
    }

    public bool StartMinimized
    {
        get => _edit.StartMinimized;
        set { _edit.StartMinimized = value; OnPropertyChanged(nameof(StartMinimized)); }
    }

    public double OverlayOpacity
    {
        get => _edit.OverlayOpacity;
        set { _edit.OverlayOpacity = value; OnPropertyChanged(nameof(OverlayOpacity)); }
    }

    public double OverlayFontSize
    {
        get => _edit.OverlayFontSize;
        set { _edit.OverlayFontSize = value; OnPropertyChanged(nameof(OverlayFontSize)); }
    }

    public bool HotkeyEnabled
    {
        get => _edit.HotkeyEnabled;
        set { _edit.HotkeyEnabled = value; OnPropertyChanged(nameof(HotkeyEnabled)); }
    }

    public bool HotkeyCtrl
    {
        get => _edit.HotkeyCtrl;
        set { _edit.HotkeyCtrl = value; OnPropertyChanged(nameof(HotkeyCtrl)); }
    }

    public bool HotkeyShift
    {
        get => _edit.HotkeyShift;
        set { _edit.HotkeyShift = value; OnPropertyChanged(nameof(HotkeyShift)); }
    }

    public bool HotkeyAlt
    {
        get => _edit.HotkeyAlt;
        set { _edit.HotkeyAlt = value; OnPropertyChanged(nameof(HotkeyAlt)); }
    }

    public string HotkeyKey
    {
        get => _edit.HotkeyKey;
        set { _edit.HotkeyKey = value; OnPropertyChanged(nameof(HotkeyKey)); }
    }

    public bool AlertsEnabled
    {
        get => _edit.AlertsEnabled;
        set { _edit.AlertsEnabled = value; OnPropertyChanged(nameof(AlertsEnabled)); }
    }

    public int AlertCpuTempC
    {
        get => _edit.AlertCpuTempC;
        set { _edit.AlertCpuTempC = value; OnPropertyChanged(nameof(AlertCpuTempC)); }
    }

    public int AlertGpuTempC
    {
        get => _edit.AlertGpuTempC;
        set { _edit.AlertGpuTempC = value; OnPropertyChanged(nameof(AlertGpuTempC)); }
    }

    public int AlertRamPercent
    {
        get => _edit.AlertRamPercent;
        set { _edit.AlertRamPercent = value; OnPropertyChanged(nameof(AlertRamPercent)); }
    }

    public int ChartMinutes
    {
        get => _edit.ChartMinutes;
        set { _edit.ChartMinutes = value; OnPropertyChanged(nameof(ChartMinutes)); }
    }

    public bool AutoCheckUpdates
    {
        get => _edit.AutoCheckUpdates;
        set { _edit.AutoCheckUpdates = value; OnPropertyChanged(nameof(AutoCheckUpdates)); }
    }

    public string UpdateManifestUrl
    {
        get => _edit.UpdateManifestUrl;
        set { _edit.UpdateManifestUrl = value; OnPropertyChanged(nameof(UpdateManifestUrl)); }
    }

    public string PrivacyText => L10n.Get("PrivacyText");

    private async Task CheckForUpdatesAsync()
    {
        if (_updates is null)
            return;

        await _updates.CheckAsync(silent: false);
    }

    private void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(GeneralHeader));
        OnPropertyChanged(nameof(GeneralHint));
        OnPropertyChanged(nameof(OverlayHeader));
        OnPropertyChanged(nameof(OverlayHint));
        OnPropertyChanged(nameof(AlertsHeader));
        OnPropertyChanged(nameof(AlertsHint));
        OnPropertyChanged(nameof(PrivacyHeader));
        OnPropertyChanged(nameof(SaveLabel));
        OnPropertyChanged(nameof(CancelLabel));
        OnPropertyChanged(nameof(LanguageLabel));
        OnPropertyChanged(nameof(ThemeLabel));
        OnPropertyChanged(nameof(MinimizeToTrayLabel));
        OnPropertyChanged(nameof(MinimizeToTrayDesc));
        OnPropertyChanged(nameof(StartWithWindowsLabel));
        OnPropertyChanged(nameof(StartWithWindowsDesc));
        OnPropertyChanged(nameof(StartMinimizedLabel));
        OnPropertyChanged(nameof(StartMinimizedDesc));
        OnPropertyChanged(nameof(ChartDurationLabel));
        OnPropertyChanged(nameof(ChartDurationDesc));
        OnPropertyChanged(nameof(OverlayOpacityLabel));
        OnPropertyChanged(nameof(OverlayFontSizeLabel));
        OnPropertyChanged(nameof(HotkeyEnabledLabel));
        OnPropertyChanged(nameof(HotkeyCtrlLabel));
        OnPropertyChanged(nameof(HotkeyShiftLabel));
        OnPropertyChanged(nameof(HotkeyAltLabel));
        OnPropertyChanged(nameof(HotkeyKeyLabel));
        OnPropertyChanged(nameof(HotkeyKeyDesc));
        OnPropertyChanged(nameof(AlertsEnabledLabel));
        OnPropertyChanged(nameof(AlertCpuLabel));
        OnPropertyChanged(nameof(AlertGpuLabel));
        OnPropertyChanged(nameof(AlertRamLabel));
        OnPropertyChanged(nameof(UpdatesHeader));
        OnPropertyChanged(nameof(UpdatesHint));
        OnPropertyChanged(nameof(AutoCheckUpdatesLabel));
        OnPropertyChanged(nameof(UpdateManifestUrlLabel));
        OnPropertyChanged(nameof(UpdateManifestUrlDesc));
        OnPropertyChanged(nameof(CheckForUpdatesLabel));
        OnPropertyChanged(nameof(AppVersionLabel));
        OnPropertyChanged(nameof(AppVersion));
        OnPropertyChanged(nameof(AppVersionLine));
        OnPropertyChanged(nameof(PrivacyText));
    }

    private void Save()
    {
        _settings.Current = Clone(_edit);
        _settings.Save();
        L10n.SetLanguage(_settings.Current.Language);
        ThemeManager.ApplyFromSettings(_settings.Current);
        AutostartService.Apply(_settings.Current);
        Saved?.Invoke();
    }

    private static AppSettings Clone(AppSettings source) => new()
    {
        Language = source.Language,
        Theme = source.Theme,
        MinimizeToTray = source.MinimizeToTray,
        StartWithWindows = source.StartWithWindows,
        StartMinimized = source.StartMinimized,
        OverlayVisible = source.OverlayVisible,
        OverlayOpacity = source.OverlayOpacity,
        OverlayFontSize = source.OverlayFontSize,
        OverlayLeft = source.OverlayLeft,
        OverlayTop = source.OverlayTop,
        HotkeyEnabled = source.HotkeyEnabled,
        HotkeyCtrl = source.HotkeyCtrl,
        HotkeyShift = source.HotkeyShift,
        HotkeyAlt = source.HotkeyAlt,
        HotkeyKey = source.HotkeyKey,
        AlertsEnabled = source.AlertsEnabled,
        AlertCpuTempC = source.AlertCpuTempC,
        AlertGpuTempC = source.AlertGpuTempC,
        AlertRamPercent = source.AlertRamPercent,
        ChartMinutes = source.ChartMinutes,
        AutoCheckUpdates = source.AutoCheckUpdates,
        UpdateManifestUrl = source.UpdateManifestUrl,
        LastUpdateCheckTicks = source.LastUpdateCheckTicks,
    };
}
