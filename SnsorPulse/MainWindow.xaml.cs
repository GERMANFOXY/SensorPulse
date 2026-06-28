using System.Windows;
using System.Windows.Interop;
using SnsorPulse.Services;
using SnsorPulse.ViewModels;
using SnsorPulse.Views;

namespace SnsorPulse;

public partial class MainWindow : Window
{
    private readonly SettingsService _settings;
    private readonly HotkeyService _hotkey;
    private readonly TrayService _tray;
    private readonly MainViewModel _viewModel;
    private readonly UpdateCoordinator _updates;
    private FpsOverlayWindow? _overlay;
    private bool _forceClose;

    public MainWindow(
        SettingsService settings,
        HotkeyService hotkey,
        TrayService tray,
        MainViewModel viewModel)
    {
        _settings = settings;
        _hotkey = hotkey;
        _tray = tray;
        _viewModel = viewModel;
        _updates = new UpdateCoordinator(settings, () => this);

        InitializeComponent();
        DataContext = _viewModel;

        _viewModel.OverlayToggled += OnOverlayToggled;
        _viewModel.FpsUpdated += OnFpsUpdated;
        _viewModel.OpenSettingsRequested += OpenSettings;
        _viewModel.InstallPawnIoRequested += OpenPawnIoInstall;

        Loaded += OnLoaded;
        Closing += OnClosing;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        _hotkey.Register(handle, _settings.Current);

        if (_settings.Current.OverlayVisible)
            _viewModel.OverlayVisible = true;

        _viewModel.Start();
        _ = _updates.CheckAsync(silent: true);
    }

    private void OnOverlayToggled(bool visible)
    {
        if (visible)
        {
            _overlay = new FpsOverlayWindow(_settings);
            _overlay.Show();
            _overlay.UpdateFps(_viewModel.CurrentFps);
        }
        else
        {
            _overlay?.Close();
            _overlay = null;
        }
    }

    private void OnFpsUpdated(double fps)
    {
        _overlay?.UpdateFps(fps);
        _tray.UpdateTooltip(
            StripUnit(_viewModel.CpuTemp),
            StripUnit(_viewModel.GpuTemp),
            StripUnit(_viewModel.RamUsage),
            _viewModel.Fps);
    }

    private static string StripUnit(string value) =>
        value.Replace("°C", "", StringComparison.Ordinal).Replace("%", "", StringComparison.Ordinal).Trim();

    private void OpenPawnIoInstall()
    {
        var window = new PawnIoInstallWindow(
            onBeforeInstall: () => _viewModel.ReleaseHardware(),
            onAfterInstall: () => _viewModel.RestoreHardware())
        {
            Owner = IsVisible ? this : null
        };
        window.ShowDialog();
    }

    private void OpenSettings()
    {
        try
        {
            var vm = new SettingsViewModel(_settings, _updates);
            var window = new SettingsWindow(vm);
            if (IsVisible)
                window.Owner = this;

            if (window.ShowDialog() == true)
            {
                var handle = new WindowInteropHelper(this).Handle;
                _hotkey.Register(handle, _settings.Current);
                _overlay?.ApplySettings();
                _tray.UpdateLabels();
                _viewModel.RefreshAfterSettings();
            }
        }
        catch (Exception)
        {
            System.Windows.MessageBox.Show(
                L10n.Get("SettingsOpenFailed"),
                L10n.Get("SettingsTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    public void CheckForUpdates() => _ = _updates.CheckAsync(silent: false);

    public void ShowFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_forceClose)
            return;

        if (_settings.Current.MinimizeToTray)
        {
            e.Cancel = true;
            HideToTray();
        }
    }

    private void HideToTray()
    {
        Hide();
        _tray.ShowBalloon("SensorPulse", L10n.Get("TrayShow"));
    }

    public void ForceClose()
    {
        _forceClose = true;
        Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _overlay?.Close();
        _viewModel.Dispose();
        _hotkey.Dispose();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        source?.AddHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (_hotkey.ProcessMessage(msg, wParam))
        {
            _viewModel.ToggleOverlay();
            handled = true;
        }
        return IntPtr.Zero;
    }
}
