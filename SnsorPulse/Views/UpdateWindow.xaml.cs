using System.IO;
using System.Windows;
using SnsorPulse.Helpers;
using SnsorPulse.Models;
using SnsorPulse.Services;

namespace SnsorPulse.Views;

public partial class UpdateWindow : Window
{
    private readonly UpdateService _updateService;
    private readonly UpdateManifest _manifest;
    private readonly UpdateWindowViewModel _viewModel;
    private CancellationTokenSource? _cts;

    public UpdateWindow(UpdateService updateService, UpdateManifest manifest)
    {
        _updateService = updateService;
        _manifest = manifest;
        _viewModel = new UpdateWindowViewModel(manifest);
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void OnLaterClick(object sender, RoutedEventArgs e) => Close();

    private async void OnInstallClick(object sender, RoutedEventArgs e)
    {
        var targetPath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(targetPath) || !File.Exists(targetPath))
        {
            System.Windows.MessageBox.Show(
                L10n.Get("UpdateInstallFailed"),
                "SensorPulse",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        _viewModel.IsInstalling = true;
        _cts = new CancellationTokenSource();

        try
        {
            var progress = new Progress<double>(value => _viewModel.Progress = value * 100);
            var downloaded = await _updateService.DownloadAsync(_manifest, progress, _cts.Token);
            _updateService.ApplyAndRestart(downloaded, targetPath);
            System.Windows.Application.Current.Shutdown();
        }
        catch (Exception)
        {
            _viewModel.IsInstalling = false;
            System.Windows.MessageBox.Show(
                L10n.Get("UpdateInstallFailed"),
                "SensorPulse",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        base.OnClosed(e);
    }
}

internal sealed class UpdateWindowViewModel : ObservableObject
{
    private bool _isInstalling;
    private double _progress;

    public UpdateWindowViewModel(UpdateManifest manifest)
    {
        Manifest = manifest;
    }

    public UpdateManifest Manifest { get; }

    public string Title => L10n.Get("UpdateAvailableTitle");
    public string LaterLabel => L10n.Get("UpdateLater");
    public string InstallLabel => L10n.Get("UpdateInstall");
    public string VersionLine => L10n.Format(
        "UpdateVersionLine",
        UpdateService.CurrentVersionLabel,
        $"v{Manifest.Version}");
    public string ReleaseNotes => string.IsNullOrWhiteSpace(Manifest.ReleaseNotes)
        ? L10n.Get("UpdateNoReleaseNotes")
        : Manifest.ReleaseNotes;

    public bool IsInstalling
    {
        get => _isInstalling;
        set
        {
            if (!SetProperty(ref _isInstalling, value))
                return;
            OnPropertyChanged(nameof(CanInstall));
            OnPropertyChanged(nameof(ShowProgress));
        }
    }

    public bool CanInstall => !IsInstalling;

    public bool ShowProgress => IsInstalling;

    public double Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }
}
