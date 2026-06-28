using System.Diagnostics;
using System.Windows;
using SnsorPulse.Helpers;
using SnsorPulse.Services;

namespace SnsorPulse.Views;

public partial class PawnIoInstallWindow : Window
{
    private readonly PawnIoInstallService _service = new();
    private readonly Action? _onBeforeInstall;
    private readonly Action? _onAfterInstall;
    private readonly PawnIoInstallViewModel _viewModel;
    private CancellationTokenSource? _cts;

    public PawnIoInstallWindow(Action? onBeforeInstall = null, Action? onAfterInstall = null)
    {
        _onBeforeInstall = onBeforeInstall;
        _onAfterInstall = onAfterInstall;
        _viewModel = new PawnIoInstallViewModel();
        InitializeComponent();
        DataContext = _viewModel;
    }

    private async void OnInstallClick(object sender, RoutedEventArgs e)
    {
        if (PawnIoInstallService.IsInstalled)
        {
            _viewModel.SetSuccess(L10n.Get("PawnIoInstallAlready"));
            return;
        }

        _viewModel.IsInstalling = true;
        _viewModel.StatusText = L10n.Get("PawnIoInstallPreparing");
        _cts = new CancellationTokenSource();

        try
        {
            _onBeforeInstall?.Invoke();

            var downloadProgress = new Progress<double>(v => _viewModel.Progress = v * 100);
            var statusProgress = new Progress<string>(s => _viewModel.StatusText = s);

            var result = await _service.InstallAsync(downloadProgress, statusProgress, _cts.Token);

            if (result.AlreadyInstalled || result.Success)
            {
                if (result.NeedsReboot)
                    _viewModel.SetSuccess(L10n.Get("PawnIoInstallReboot"));
                else
                    _viewModel.SetSuccess(L10n.Get("PawnIoInstallSuccess"));
            }
            else
            {
                var message = result.ErrorKey is not null
                    ? L10n.Get(result.ErrorKey)
                    : L10n.Get("PawnIoInstallFailed");
                _viewModel.SetError(message);
            }
        }
        catch (Exception)
        {
            _viewModel.SetError(L10n.Get("PawnIoInstallFailed"));
        }
        finally
        {
            _onAfterInstall?.Invoke();
            _viewModel.IsInstalling = false;
        }
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsInstalling)
            _cts?.Cancel();
        else
            Close();
    }

    private void OnBrowserClick(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(L10n.Get("PawnIoInstallUrl"))
            {
                UseShellExecute = true
            });
        }
        catch
        {
            // ignore
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        base.OnClosed(e);
    }
}

internal sealed class PawnIoInstallViewModel : ObservableObject
{
    private bool _isInstalling;
    private double _progress;
    private string _statusText = "";
    private string _resultText = "";
    private bool _hasResult;
    private bool _isSuccess;

    public PawnIoInstallViewModel()
    {
        StatusText = L10n.Get("PawnIoInstallReady");
    }

    public string Title => L10n.Get("PawnIoInstallTitle");
    public string Description => L10n.Get("PawnIoInstallDescription");
    public string InstallLabel => L10n.Get("PawnIoInstallStart");
    public string CancelLabel => L10n.Get("Cancel");
    public string BrowserLabel => L10n.Get("PawnIoOpenBrowser");

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public string ResultText
    {
        get => _resultText;
        set => SetProperty(ref _resultText, value);
    }

    public bool HasResult
    {
        get => _hasResult;
        set
        {
            if (!SetProperty(ref _hasResult, value))
                return;
            OnPropertyChanged(nameof(ShowBrowser));
        }
    }

    public bool IsInstalling
    {
        get => _isInstalling;
        set
        {
            if (!SetProperty(ref _isInstalling, value))
                return;
            OnPropertyChanged(nameof(CanInstall));
            OnPropertyChanged(nameof(CanCancel));
            OnPropertyChanged(nameof(ShowProgress));
        }
    }

    public bool CanInstall => !IsInstalling && (!_hasResult || !_isSuccess);
    public bool CanCancel => true;
    public bool ShowProgress => IsInstalling;
    public bool ShowBrowser => HasResult && !_isSuccess;

    public double Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }

    public void SetSuccess(string message)
    {
        _isSuccess = true;
        ResultText = message;
        HasResult = true;
        StatusText = L10n.Get("PawnIoInstallDone");
        OnPropertyChanged(nameof(CanInstall));
        OnPropertyChanged(nameof(ShowBrowser));
    }

    public void SetError(string message)
    {
        _isSuccess = false;
        ResultText = message;
        HasResult = true;
        StatusText = L10n.Get("PawnIoInstallFailedShort");
        OnPropertyChanged(nameof(CanInstall));
        OnPropertyChanged(nameof(ShowBrowser));
    }
}
