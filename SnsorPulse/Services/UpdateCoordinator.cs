using System.Windows;
using SnsorPulse.Models;
using SnsorPulse.Views;

namespace SnsorPulse.Services;

public sealed class UpdateCoordinator
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(24);

    private readonly UpdateService _updateService = new();
    private readonly SettingsService _settings;
    private readonly Func<Window?> _getOwner;
    private bool _isBusy;

    public UpdateCoordinator(SettingsService settings, Func<Window?> getOwner)
    {
        _settings = settings;
        _getOwner = getOwner;
    }

    public async Task CheckAsync(bool silent, CancellationToken cancellationToken = default)
    {
        if (_isBusy)
            return;

        var manifestUrl = UpdateService.ResolveManifestUrl(_settings.Current);
        if (string.IsNullOrWhiteSpace(manifestUrl))
        {
            if (!silent)
                await ShowInfoAsync(L10n.Get("UpdateNoManifestUrl"));
            return;
        }

        if (silent)
        {
            if (!_settings.Current.AutoCheckUpdates)
                return;

            if (!ShouldCheckNow())
                return;
        }

        _isBusy = true;
        try
        {
            var result = await _updateService.CheckAsync(manifestUrl, cancellationToken).ConfigureAwait(false);
            _settings.Update(s => s.LastUpdateCheckTicks = DateTime.UtcNow.Ticks);

            if (!string.IsNullOrWhiteSpace(result.Error))
            {
                if (!silent)
                    await ShowInfoAsync(L10n.Get("UpdateCheckFailed"));
                return;
            }

            if (!result.HasUpdate || result.Manifest is null)
            {
                if (!silent)
                    await ShowInfoAsync(L10n.Format("UpdateUpToDate", UpdateService.CurrentVersionLabel));
                return;
            }

            await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                ShowUpdateDialog(result.Manifest));
        }
        finally
        {
            _isBusy = false;
        }
    }

    private bool ShouldCheckNow()
    {
        if (_settings.Current.LastUpdateCheckTicks <= 0)
            return true;

        var last = new DateTime(_settings.Current.LastUpdateCheckTicks, DateTimeKind.Utc);
        return DateTime.UtcNow - last >= CheckInterval;
    }

    private void ShowUpdateDialog(UpdateManifest manifest)
    {
        var owner = _getOwner();
        var window = new UpdateWindow(_updateService, manifest) { Owner = owner };
        window.ShowDialog();
    }

    private static Task ShowInfoAsync(string message)
    {
        return System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            System.Windows.MessageBox.Show(
                message,
                "SensorPulse",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }).Task;
    }
}
