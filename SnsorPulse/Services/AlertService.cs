using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class AlertService
{
    private readonly HashSet<string> _activeAlerts = new();

    public event Action<string, string>? AlertRaised;
    public event Action? AlertCleared;

    public void Check(AppSettings settings, double cpuTemp, double gpuTemp, double ramUsage)
    {
        if (!settings.AlertsEnabled)
        {
            if (_activeAlerts.Count > 0)
            {
                _activeAlerts.Clear();
                AlertCleared?.Invoke();
            }
            return;
        }

        var current = new HashSet<string>();

        if (settings.AlertCpuTempC > 0 && cpuTemp >= settings.AlertCpuTempC)
        {
            current.Add("cpu");
            if (!_activeAlerts.Contains("cpu"))
                AlertRaised?.Invoke("SensorPulse", L10n.Format("AlertCpu", (int)cpuTemp));
        }

        if (settings.AlertGpuTempC > 0 && gpuTemp >= settings.AlertGpuTempC)
        {
            current.Add("gpu");
            if (!_activeAlerts.Contains("gpu"))
                AlertRaised?.Invoke("SensorPulse", L10n.Format("AlertGpu", (int)gpuTemp));
        }

        if (settings.AlertRamPercent > 0 && ramUsage >= settings.AlertRamPercent)
        {
            current.Add("ram");
            if (!_activeAlerts.Contains("ram"))
                AlertRaised?.Invoke("SensorPulse", L10n.Format("AlertRam", (int)ramUsage));
        }

        if (_activeAlerts.SetEquals(current))
            return;

        _activeAlerts.Clear();
        foreach (var item in current)
            _activeAlerts.Add(item);
    }
}
