using System.Windows;
using SnsorPulse.Services;
using SnsorPulse.ViewModels;

namespace SnsorPulse;

public partial class App : System.Windows.Application
{
    public static SettingsService SettingsService { get; private set; } = null!;

    private TrayService? _tray;
    private HotkeyService? _hotkey;
    private AlertService? _alerts;
    private MainWindow? _mainWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        SettingsService = new SettingsService();
        SettingsService.Load();

        L10n.SetLanguage(SettingsService.Current.Language);
        ThemeManager.ApplyFromSettings(SettingsService.Current);
        AutostartService.Apply(SettingsService.Current);

        _alerts = new AlertService();
        _hotkey = new HotkeyService();
        _tray = new TrayService();

        _alerts.AlertRaised += (_, message) => _tray.ShowBalloon("SensorPulse", message);
        _tray.ShowRequested += () => _mainWindow?.ShowFromTray();
        _tray.OverlayToggleRequested += () => _mainWindow?.Dispatcher.Invoke(() =>
        {
            if (_mainWindow.DataContext is MainViewModel vm)
                vm.ToggleOverlay();
        });
        _tray.CheckUpdatesRequested += () => _mainWindow?.Dispatcher.Invoke(() =>
            _mainWindow?.CheckForUpdates());
        _tray.ExitRequested += () =>
        {
            _tray.Dispose();
            _mainWindow?.ForceClose();
            Shutdown();
        };

        L10n.LanguageChanged += () => _tray.UpdateLabels();

        var viewModel = new MainViewModel(SettingsService, _alerts);
        _mainWindow = new MainWindow(SettingsService, _hotkey, _tray, viewModel);
        _mainWindow.Show();

        if (SettingsService.Current.StartMinimized && SettingsService.Current.MinimizeToTray)
            _mainWindow.Hide();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _tray?.Dispose();
        _hotkey?.Dispose();
        base.OnExit(e);
    }
}
