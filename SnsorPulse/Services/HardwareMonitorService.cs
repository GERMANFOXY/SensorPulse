using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.PawnIo;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class HardwareMonitorService : IDisposable
{
    private readonly Computer _computer;
    private bool _disposed;

    private static readonly string[] CpuTempNames =
    [
        "Core (Tctl/Tdie)", "CPU Package", "Package", "Tctl", "Tdie", "Core Max"
    ];

    private static readonly string[] GpuTempNames =
    [
        "GPU Core", "GPU Hot Spot", "GPU Memory Junction"
    ];

    public ComponentStats Cpu { get; } = new();
    public ComponentStats Gpu { get; } = new();
    public ComponentStats Ram { get; } = new();
    public ComponentStats Disk { get; } = new();
    public TrackedMetric NetworkDownloadMbps { get; } = new();
    public TrackedMetric NetworkUploadMbps { get; } = new();
    public TrackedMetric FanSpeed { get; } = new();

    public bool HasCpuTemp { get; private set; }
    public bool HasGpuTemp { get; private set; }
    public bool HasRamTemp { get; private set; }
    public bool HasDiskUsage { get; private set; }
    public bool HasNetwork { get; private set; }
    public bool HasFanSpeed { get; private set; }

    public static bool IsRunningAsAdmin => Environment.IsPrivilegedProcess;
    public static bool IsPawnIoInstalled => PawnIo.IsInstalled;

    public string CpuTempIssueKey
    {
        get
        {
            if (HasCpuTemp) return "";
            if (!IsRunningAsAdmin) return "SensorCpuTempMissingAdmin";
            if (!IsPawnIoInstalled) return "SensorCpuTempMissingPawnIO";
            return "SensorCpuTempMissingDriver";
        }
    }

    public HardwareMonitorService()
    {
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsStorageEnabled = true,
            IsNetworkEnabled = true,
        };
        _computer.Open();
    }

    public void Update()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        foreach (var hardware in _computer.Hardware)
            UpdateRecursive(hardware);

        UpdateCpu();
        UpdateGpu();
        UpdateRam();
        UpdateDisk();
        UpdateNetwork();
        UpdateFans();
    }

    public void ResetStats()
    {
        Cpu.Reset();
        Gpu.Reset();
        Ram.Reset();
        Disk.Reset();
        NetworkDownloadMbps.Reset();
        NetworkUploadMbps.Reset();
        FanSpeed.Reset();
    }

    private static void UpdateRecursive(IHardware hardware)
    {
        hardware.Update();
        foreach (var sub in hardware.SubHardware)
            UpdateRecursive(sub);
    }

    private void UpdateCpu()
    {
        var cpu = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu);
        if (cpu is null)
        {
            HasCpuTemp = false;
            return;
        }

        var temp = GetBestTemperature(cpu, CpuTempNames);
        var load = GetSensorValue(cpu, SensorType.Load, "CPU Total")
                   ?? GetSensorValue(cpu, SensorType.Load, "CPU Core Max");

        HasCpuTemp = temp.HasValue;
        if (temp.HasValue) Cpu.Temperature.Update(temp.Value);
        if (load.HasValue) Cpu.Usage.Update(load.Value);
    }

    private void UpdateGpu()
    {
        var gpu = _computer.Hardware
            .Where(h => h.HardwareType is HardwareType.GpuAmd or HardwareType.GpuNvidia or HardwareType.GpuIntel)
            .FirstOrDefault();

        if (gpu is null)
        {
            HasGpuTemp = false;
            return;
        }

        var temp = GetBestTemperature(gpu, GpuTempNames);
        var load = GetSensorValue(gpu, SensorType.Load, "GPU Core")
                   ?? GetSensorValue(gpu, SensorType.Load, "D3D 3D")
                   ?? GetSensorValue(gpu, SensorType.Load);

        HasGpuTemp = temp.HasValue;
        if (temp.HasValue) Gpu.Temperature.Update(temp.Value);
        if (load.HasValue) Gpu.Usage.Update(load.Value);
    }

    private void UpdateRam()
    {
        var memory = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Memory);
        if (memory is null)
        {
            HasRamTemp = false;
            return;
        }

        var used = GetSensorValue(memory, SensorType.Data, "Memory Used");
        var available = GetSensorValue(memory, SensorType.Data, "Memory Available");

        if (used.HasValue && available.HasValue && used.Value + available.Value > 0)
            Ram.Usage.Update(used.Value / (used.Value + available.Value) * 100.0);
        else if (GetSensorValue(memory, SensorType.Load, "Memory") is { } load)
            Ram.Usage.Update(load);

        var temp = GetBestTemperature(memory, ["Memory", "DIMM"]);
        HasRamTemp = temp.HasValue;
        if (temp.HasValue)
            Ram.Temperature.Update(temp.Value);
    }

    private void UpdateDisk()
    {
        var storage = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Storage);
        if (storage is null)
        {
            HasDiskUsage = false;
            return;
        }

        var load = GetSensorValue(storage, SensorType.Load, "Used Space")
                   ?? GetSensorValue(storage, SensorType.Load);

        HasDiskUsage = load.HasValue;
        if (load.HasValue)
            Disk.Usage.Update(load.Value);
    }

    private void UpdateNetwork()
    {
        var network = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Network);
        if (network is null)
        {
            HasNetwork = false;
            return;
        }

        var download = GetSensorValue(network, SensorType.Throughput, "Download")
                       ?? GetSensorValue(network, SensorType.Data, "Download");
        var upload = GetSensorValue(network, SensorType.Throughput, "Upload")
                     ?? GetSensorValue(network, SensorType.Data, "Upload");

        HasNetwork = download.HasValue || upload.HasValue;

        if (download.HasValue)
            NetworkDownloadMbps.Update(ToMbps(download.Value));
        if (upload.HasValue)
            NetworkUploadMbps.Update(ToMbps(upload.Value));
    }

    private void UpdateFans()
    {
        var maxRpm = 0.0;

        foreach (var hardware in _computer.Hardware)
            maxRpm = Math.Max(maxRpm, GetMaxFanRpm(hardware));

        HasFanSpeed = maxRpm > 0;
        if (maxRpm > 0)
            FanSpeed.Update(maxRpm);
    }

    private static double GetMaxFanRpm(IHardware hardware)
    {
        var max = 0.0;

        void Search(IHardware hw)
        {
            foreach (var sensor in hw.Sensors.Where(s => s.SensorType == SensorType.Fan))
            {
                if (sensor.Value is float value && value > max)
                    max = value;
            }

            foreach (var sub in hw.SubHardware)
                Search(sub);
        }

        Search(hardware);
        return max;
    }

    private static double ToMbps(double bytesPerSecond) => bytesPerSecond / (1024 * 1024);

    private static double? GetBestTemperature(IHardware hardware, IEnumerable<string> preferredNames)
    {
        foreach (var name in preferredNames)
        {
            var value = GetSensorValue(hardware, SensorType.Temperature, name);
            if (value.HasValue)
                return value;
        }

        var allTemps = CollectTemperatures(hardware);
        return allTemps.Count > 0 ? allTemps.Max() : null;
    }

    private static List<double> CollectTemperatures(IHardware hardware)
    {
        var temps = new List<double>();

        void Collect(IHardware hw)
        {
            foreach (var sensor in hw.Sensors.Where(s => s.SensorType == SensorType.Temperature))
            {
                if (sensor.Value is float value && IsValidTemperature(value))
                    temps.Add(value);
            }

            foreach (var sub in hw.SubHardware)
                Collect(sub);
        }

        Collect(hardware);
        return temps;
    }

    private static double? GetSensorValue(IHardware hardware, SensorType type, string? preferredName = null)
    {
        var sensor = !string.IsNullOrEmpty(preferredName)
            ? FindSensor(hardware, type, preferredName)
            : FindFirstSensor(hardware, type);

        if (sensor?.Value is float value)
        {
            if (type == SensorType.Temperature && !IsValidTemperature(value))
                return null;

            if (!float.IsNaN(value))
                return value;
        }

        return null;
    }

    private static ISensor? FindSensor(IHardware hardware, SensorType type, string preferredName)
    {
        ISensor? found = null;

        void Search(IHardware hw)
        {
            if (found is not null) return;
            found = hw.Sensors.FirstOrDefault(s =>
                s.SensorType == type &&
                s.Name.Contains(preferredName, StringComparison.OrdinalIgnoreCase));
            foreach (var sub in hw.SubHardware) Search(sub);
        }

        Search(hardware);
        return found;
    }

    private static ISensor? FindFirstSensor(IHardware hardware, SensorType type)
    {
        ISensor? found = null;

        void Search(IHardware hw)
        {
            if (found is not null) return;
            found = hw.Sensors.FirstOrDefault(s => s.SensorType == type);
            foreach (var sub in hw.SubHardware) Search(sub);
        }

        Search(hardware);
        return found;
    }

    private static bool IsValidTemperature(float value)
        => !float.IsNaN(value) && value > 0 && value < 150;

    public void Dispose()
    {
        if (_disposed) return;
        _computer.Close();
        _disposed = true;
    }
}
