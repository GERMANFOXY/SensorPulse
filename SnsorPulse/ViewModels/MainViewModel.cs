using System.Windows.Threading;
using SnsorPulse.Helpers;
using SnsorPulse.Models;
using SnsorPulse.Services;

namespace SnsorPulse.ViewModels;

public sealed class MainViewModel : ObservableObject, IDisposable
{
    private readonly SettingsService _settings;
    private readonly AlertService _alerts;
    private HardwareMonitorService _hardware;
    private readonly FpsMonitorService _fps;
    private readonly DispatcherTimer _timer;
    private HistoryBuffer _cpuTempHistory;
    private HistoryBuffer _cpuUsageHistory;
    private HistoryBuffer _gpuTempHistory;
    private HistoryBuffer _gpuUsageHistory;
    private HistoryBuffer _ramUsageHistory;
    private int _tickCount;
    private bool _overlayVisible;
    private bool _disposed;

    public MainViewModel(SettingsService settings, AlertService alerts)
    {
        _settings = settings;
        _alerts = alerts;
        _hardware = new HardwareMonitorService();
        _fps = new FpsMonitorService();

        _cpuTempHistory = CreateHistoryBuffer();
        _cpuUsageHistory = CreateHistoryBuffer();
        _gpuTempHistory = CreateHistoryBuffer();
        _gpuUsageHistory = CreateHistoryBuffer();
        _ramUsageHistory = CreateHistoryBuffer();

        ToggleOverlayCommand = new RelayCommand(ToggleOverlay);
        ResetStatsCommand = new RelayCommand(ResetStats);
        OpenSettingsCommand = new RelayCommand(() => OpenSettingsRequested?.Invoke());
        InstallPawnIoCommand = new RelayCommand(() => InstallPawnIoRequested?.Invoke());

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _timer.Tick += OnTick;

        L10n.LanguageChanged += OnLanguageChanged;
        _settings.SettingsChanged += OnSettingsChanged;

        _overlayVisible = _settings.Current.OverlayVisible;
    }

    public RelayCommand ToggleOverlayCommand { get; }
    public RelayCommand ResetStatsCommand { get; }
    public RelayCommand OpenSettingsCommand { get; }
    public RelayCommand InstallPawnIoCommand { get; }

    public event Action<bool>? OverlayToggled;
    public event Action<double>? FpsUpdated;
    public event Action? OpenSettingsRequested;
    public event Action? InstallPawnIoRequested;

    public bool OverlayVisible
    {
        get => _overlayVisible;
        set
        {
            if (!SetProperty(ref _overlayVisible, value))
                return;

            _settings.Update(s => s.OverlayVisible = value);
            OverlayToggled?.Invoke(value);
            OnPropertyChanged(nameof(OverlayButtonText));
        }
    }

    public string OverlayButtonText => OverlayVisible
        ? L10n.Get("HideOverlay")
        : L10n.Get("ToggleOverlay");

    public string AppSubtitle => L10n.Get("AppSubtitle");
    public string Legend => L10n.Get("Legend");
    public string RefreshRateLabel => L10n.Get("RefreshRate");
    public string CpuTitle => L10n.Get("Cpu");
    public string GpuTitle => L10n.Get("Gpu");
    public string RamTitle => L10n.Get("Ram");
    public string DiskTitle => L10n.Get("Disk");
    public string NetworkTitle => L10n.Get("Network");
    public string FanTitle => L10n.Get("Fan");
    public string TemperatureLabel => L10n.Get("Temperature");
    public string UsageLabel => L10n.Get("Usage");
    public string DownloadLabel => L10n.Get("Download");
    public string UploadLabel => L10n.Get("Upload");
    public string ResetHistoryLabel => L10n.Get("ResetHistory");
    public string SettingsLabel => L10n.Get("Settings");
    public string RamTempUnavailable => L10n.Get("RamTempUnavailable");
    public string HistorySinceStart => L10n.Get("HistorySinceStart");
    public string MinimumLabel => L10n.Get("Minimum");
    public string AverageLabel => L10n.Get("Average");
    public string MaximumLabel => L10n.Get("Maximum");
    public string CatOverview => L10n.Get("CatOverview");
    public string CatHardware => L10n.Get("CatHardware");
    public string CatSystem => L10n.Get("CatSystem");
    public string CatHistory => L10n.Get("CatHistory");
    public string CatOverviewHint => L10n.Get("CatOverviewHint");
    public string CatHardwareHint => L10n.Get("CatHardwareHint");
    public string CatSystemHint => L10n.Get("CatSystemHint");
    public string CatHistoryHint => L10n.Format("CatHistoryHint", _settings.Current.ChartMinutes);
    public string FpsHint => L10n.Get("FpsHint");
    public string DiskDesc => L10n.Get("DiskDesc");
    public string NetworkDesc => L10n.Get("NetworkDesc");
    public string FanDesc => L10n.Get("FanDesc");
    public string ResetHistoryTooltip => L10n.Get("ResetHistoryTooltip");
    public string OverlayTooltip => L10n.Get("OverlayTooltip");
    public string NoSystemSensors => L10n.Get("NoSystemSensors");

    public bool HasAnySystemSensor => HasDiskUsage || HasNetwork || HasFanSpeed;

    public string ChartCpuTitle => L10n.Format("HistoryChart", _settings.Current.ChartMinutes);
    public string ChartGpuTitle => L10n.Format("HistoryChart", _settings.Current.ChartMinutes);
    public string ChartRamTitle => L10n.Format("HistoryChart", _settings.Current.ChartMinutes);

    public string CpuTemp => FormatTemp(_hardware.Cpu.Temperature.Current);
    public string CpuTempMin => FormatTemp(_hardware.Cpu.Temperature.Min);
    public string CpuTempMax => FormatTemp(_hardware.Cpu.Temperature.Max);
    public string CpuTempAvg => FormatTemp(_hardware.Cpu.Temperature.Average);
    public string CpuUsage => FormatPercent(_hardware.Cpu.Usage.Current);
    public string CpuUsageMin => FormatPercent(_hardware.Cpu.Usage.Min);
    public string CpuUsageMax => FormatPercent(_hardware.Cpu.Usage.Max);
    public string CpuUsageAvg => FormatPercent(_hardware.Cpu.Usage.Average);
    public double CpuUsageBar => Clamp(_hardware.Cpu.Usage.Current);

    public string GpuTemp => FormatTemp(_hardware.Gpu.Temperature.Current);
    public string GpuTempMin => FormatTemp(_hardware.Gpu.Temperature.Min);
    public string GpuTempMax => FormatTemp(_hardware.Gpu.Temperature.Max);
    public string GpuTempAvg => FormatTemp(_hardware.Gpu.Temperature.Average);
    public string GpuUsage => FormatPercent(_hardware.Gpu.Usage.Current);
    public string GpuUsageMin => FormatPercent(_hardware.Gpu.Usage.Min);
    public string GpuUsageMax => FormatPercent(_hardware.Gpu.Usage.Max);
    public string GpuUsageAvg => FormatPercent(_hardware.Gpu.Usage.Average);
    public double GpuUsageBar => Clamp(_hardware.Gpu.Usage.Current);

    public string RamUsage => FormatPercent(_hardware.Ram.Usage.Current);
    public string RamUsageMin => FormatPercent(_hardware.Ram.Usage.Min);
    public string RamUsageMax => FormatPercent(_hardware.Ram.Usage.Max);
    public string RamUsageAvg => FormatPercent(_hardware.Ram.Usage.Average);
    public double RamUsageBar => Clamp(_hardware.Ram.Usage.Current);
    public string RamTemp => HasRamTemp ? FormatTemp(_hardware.Ram.Temperature.Current) : "—";
    public string RamTempMin => HasRamTemp ? FormatTemp(_hardware.Ram.Temperature.Min) : "—";
    public string RamTempMax => HasRamTemp ? FormatTemp(_hardware.Ram.Temperature.Max) : "—";
    public string RamTempAvg => HasRamTemp ? FormatTemp(_hardware.Ram.Temperature.Average) : "—";
    public bool HasRamTemp => _hardware.HasRamTemp;

    public string DiskUsage => FormatPercent(_hardware.Disk.Usage.Current);
    public string DiskUsageMin => FormatPercent(_hardware.Disk.Usage.Min);
    public string DiskUsageMax => FormatPercent(_hardware.Disk.Usage.Max);
    public string DiskUsageAvg => FormatPercent(_hardware.Disk.Usage.Average);
    public double DiskUsageBar => Clamp(_hardware.Disk.Usage.Current);
    public bool HasDiskUsage => _hardware.HasDiskUsage;

    public string NetworkDownload => FormatSpeed(_hardware.NetworkDownloadMbps.Current);
    public string NetworkUpload => FormatSpeed(_hardware.NetworkUploadMbps.Current);
    public bool HasNetwork => _hardware.HasNetwork;

    public string FanSpeed => _hardware.HasFanSpeed
        ? $"{_hardware.FanSpeed.Current:F0} {L10n.Get("Rpm")}"
        : "—";
    public bool HasFanSpeed => _hardware.HasFanSpeed;

    public string Fps => FormatFps(_fps.CurrentFps);
    public double CurrentFps => _fps.CurrentFps;

    public IEnumerable<double> CpuTempChart => _cpuTempHistory.Values;
    public IEnumerable<double> CpuUsageChart => _cpuUsageHistory.Values;
    public IEnumerable<double> GpuTempChart => _gpuTempHistory.Values;
    public IEnumerable<double> GpuUsageChart => _gpuUsageHistory.Values;
    public IEnumerable<double> RamUsageChart => _ramUsageHistory.Values;

    public string SensorStatusMessage
    {
        get
        {
            var messages = new List<string>();
            if (!_hardware.HasCpuTemp)
            {
                var key = _hardware.CpuTempIssueKey;
                messages.Add(string.IsNullOrEmpty(key)
                    ? L10n.Get("SensorCpuTempMissing")
                    : L10n.Get(key));
            }
            if (!_hardware.HasGpuTemp) messages.Add(L10n.Get("SensorGpuTempMissing"));
            return string.Join("  ·  ", messages);
        }
    }

    public bool HasSensorWarnings => !_hardware.HasCpuTemp || !_hardware.HasGpuTemp;
    public bool ShowPawnIoHelp => _hardware.CpuTempIssueKey == "SensorCpuTempMissingPawnIO";
    public string InstallPawnIoLabel => L10n.Get("InstallPawnIoLabel");

    public bool Started { get; private set; }

    public void Start()
    {
        if (Started) return;
        try { _fps.Start(); } catch { /* optional */ }
        _timer.Start();
        Started = true;
    }

    public void RefreshAfterSettings() => NotifyAll();

    public void ReleaseHardware()
    {
        _timer.Stop();
        _hardware.Dispose();
    }

    public void RestoreHardware()
    {
        _hardware = new HardwareMonitorService();
        if (Started)
            _timer.Start();
        NotifyAll();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _hardware.Update();
        _fps.Update();
        _tickCount++;

        if (_tickCount % 2 == 0)
        {
            _cpuTempHistory.Add(_hardware.Cpu.Temperature.Current);
            _cpuUsageHistory.Add(_hardware.Cpu.Usage.Current);
            _gpuTempHistory.Add(_hardware.Gpu.Temperature.Current);
            _gpuUsageHistory.Add(_hardware.Gpu.Usage.Current);
            _ramUsageHistory.Add(_hardware.Ram.Usage.Current);
        }

        _alerts.Check(
            _settings.Current,
            _hardware.Cpu.Temperature.Current,
            _hardware.Gpu.Temperature.Current,
            _hardware.Ram.Usage.Current);

        NotifyAll();
        FpsUpdated?.Invoke(_fps.CurrentFps);
    }

    public void ToggleOverlay() => OverlayVisible = !OverlayVisible;

    private void ResetStats()
    {
        _hardware.ResetStats();
        _fps.Reset();
        _cpuTempHistory.Clear();
        _cpuUsageHistory.Clear();
        _gpuTempHistory.Clear();
        _gpuUsageHistory.Clear();
        _ramUsageHistory.Clear();
        NotifyAll();
    }

    private void OnLanguageChanged() => NotifyAll();

    private void OnSettingsChanged()
    {
        RecreateHistoryBuffers();
        OnPropertyChanged(nameof(ChartCpuTitle));
        OnPropertyChanged(nameof(ChartGpuTitle));
        OnPropertyChanged(nameof(ChartRamTitle));
        OnPropertyChanged(nameof(CatHistoryHint));
    }

    private void RecreateHistoryBuffers()
    {
        _cpuTempHistory = CreateHistoryBuffer();
        _cpuUsageHistory = CreateHistoryBuffer();
        _gpuTempHistory = CreateHistoryBuffer();
        _gpuUsageHistory = CreateHistoryBuffer();
        _ramUsageHistory = CreateHistoryBuffer();
        NotifyChartProperties();
    }

    private HistoryBuffer CreateHistoryBuffer()
    {
        var minutes = Math.Clamp(_settings.Current.ChartMinutes, 1, 60);
        var capacity = minutes * 30;
        return new HistoryBuffer(capacity);
    }

    private void NotifyAll()
    {
        OnPropertyChanged(nameof(AppSubtitle));
        OnPropertyChanged(nameof(Legend));
        OnPropertyChanged(nameof(RefreshRateLabel));
        OnPropertyChanged(nameof(CpuTitle));
        OnPropertyChanged(nameof(GpuTitle));
        OnPropertyChanged(nameof(RamTitle));
        OnPropertyChanged(nameof(DiskTitle));
        OnPropertyChanged(nameof(NetworkTitle));
        OnPropertyChanged(nameof(FanTitle));
        OnPropertyChanged(nameof(TemperatureLabel));
        OnPropertyChanged(nameof(UsageLabel));
        OnPropertyChanged(nameof(DownloadLabel));
        OnPropertyChanged(nameof(UploadLabel));
        OnPropertyChanged(nameof(ResetHistoryLabel));
        OnPropertyChanged(nameof(SettingsLabel));
        OnPropertyChanged(nameof(OverlayButtonText));
        OnPropertyChanged(nameof(RamTempUnavailable));
        OnPropertyChanged(nameof(HistorySinceStart));
        OnPropertyChanged(nameof(MinimumLabel));
        OnPropertyChanged(nameof(AverageLabel));
        OnPropertyChanged(nameof(MaximumLabel));
        OnPropertyChanged(nameof(CatOverview));
        OnPropertyChanged(nameof(CatHardware));
        OnPropertyChanged(nameof(CatSystem));
        OnPropertyChanged(nameof(CatHistory));
        OnPropertyChanged(nameof(CatOverviewHint));
        OnPropertyChanged(nameof(CatHardwareHint));
        OnPropertyChanged(nameof(CatSystemHint));
        OnPropertyChanged(nameof(CatHistoryHint));
        OnPropertyChanged(nameof(FpsHint));
        OnPropertyChanged(nameof(DiskDesc));
        OnPropertyChanged(nameof(NetworkDesc));
        OnPropertyChanged(nameof(FanDesc));
        OnPropertyChanged(nameof(ResetHistoryTooltip));
        OnPropertyChanged(nameof(OverlayTooltip));
        OnPropertyChanged(nameof(NoSystemSensors));
        OnPropertyChanged(nameof(HasAnySystemSensor));

        OnPropertyChanged(nameof(CpuTemp));
        OnPropertyChanged(nameof(CpuTempMin));
        OnPropertyChanged(nameof(CpuTempMax));
        OnPropertyChanged(nameof(CpuTempAvg));
        OnPropertyChanged(nameof(CpuUsage));
        OnPropertyChanged(nameof(CpuUsageMin));
        OnPropertyChanged(nameof(CpuUsageMax));
        OnPropertyChanged(nameof(CpuUsageAvg));
        OnPropertyChanged(nameof(CpuUsageBar));

        OnPropertyChanged(nameof(GpuTemp));
        OnPropertyChanged(nameof(GpuTempMin));
        OnPropertyChanged(nameof(GpuTempMax));
        OnPropertyChanged(nameof(GpuTempAvg));
        OnPropertyChanged(nameof(GpuUsage));
        OnPropertyChanged(nameof(GpuUsageMin));
        OnPropertyChanged(nameof(GpuUsageMax));
        OnPropertyChanged(nameof(GpuUsageAvg));
        OnPropertyChanged(nameof(GpuUsageBar));

        OnPropertyChanged(nameof(RamUsage));
        OnPropertyChanged(nameof(RamUsageMin));
        OnPropertyChanged(nameof(RamUsageMax));
        OnPropertyChanged(nameof(RamUsageAvg));
        OnPropertyChanged(nameof(RamUsageBar));
        OnPropertyChanged(nameof(RamTemp));
        OnPropertyChanged(nameof(RamTempMin));
        OnPropertyChanged(nameof(RamTempMax));
        OnPropertyChanged(nameof(RamTempAvg));
        OnPropertyChanged(nameof(HasRamTemp));

        OnPropertyChanged(nameof(DiskUsage));
        OnPropertyChanged(nameof(DiskUsageMin));
        OnPropertyChanged(nameof(DiskUsageMax));
        OnPropertyChanged(nameof(DiskUsageAvg));
        OnPropertyChanged(nameof(DiskUsageBar));
        OnPropertyChanged(nameof(HasDiskUsage));

        OnPropertyChanged(nameof(HasAnySystemSensor));

        OnPropertyChanged(nameof(NetworkDownload));
        OnPropertyChanged(nameof(NetworkUpload));
        OnPropertyChanged(nameof(HasNetwork));

        OnPropertyChanged(nameof(FanSpeed));
        OnPropertyChanged(nameof(HasFanSpeed));

        OnPropertyChanged(nameof(Fps));
        OnPropertyChanged(nameof(SensorStatusMessage));
        OnPropertyChanged(nameof(HasSensorWarnings));
        OnPropertyChanged(nameof(ShowPawnIoHelp));
        OnPropertyChanged(nameof(InstallPawnIoLabel));

        NotifyChartProperties();
    }

    private void NotifyChartProperties()
    {
        OnPropertyChanged(nameof(CpuTempChart));
        OnPropertyChanged(nameof(CpuUsageChart));
        OnPropertyChanged(nameof(GpuTempChart));
        OnPropertyChanged(nameof(GpuUsageChart));
        OnPropertyChanged(nameof(RamUsageChart));
    }

    private static string FormatTemp(double value) => value > 0 ? $"{value:F0}°C" : "—";
    private static string FormatPercent(double value) => value > 0 ? $"{value:F0}%" : "—";
    private static string FormatFps(double value) => value > 0 ? $"{value:F0}" : "—";
    private static string FormatSpeed(double mbps) => mbps > 0 ? $"{mbps:F1} MB/s" : "—";
    private static double Clamp(double value) => Math.Clamp(value, 0, 100);

    public void Dispose()
    {
        if (_disposed) return;
        L10n.LanguageChanged -= OnLanguageChanged;
        _settings.SettingsChanged -= OnSettingsChanged;
        _timer.Stop();
        _hardware.Dispose();
        _fps.Dispose();
        _disposed = true;
    }
}
