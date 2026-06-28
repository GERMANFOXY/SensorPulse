using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.PawnIo;

using var writer = new StreamWriter("out.txt");

writer.WriteLine($"Admin: {Environment.IsPrivilegedProcess}");
writer.WriteLine($"PawnIO installed: {PawnIo.IsInstalled}");
try { writer.WriteLine($"PawnIO version: {PawnIo.Version}"); } catch { writer.WriteLine("PawnIO version: n/a"); }

var computer = new Computer
{
    IsCpuEnabled = true,
    IsGpuEnabled = true,
    IsMemoryEnabled = true,
    IsMotherboardEnabled = true,
};
computer.Open();

void UpdateAll(IHardware hw)
{
    hw.Update();
    foreach (var sub in hw.SubHardware)
        UpdateAll(sub);
}

foreach (var hw in computer.Hardware)
    UpdateAll(hw);

for (var i = 0; i < 5; i++)
{
    Thread.Sleep(500);
    foreach (var hw in computer.Hardware)
        UpdateAll(hw);
}

foreach (var hw in computer.Hardware)
{
    writer.WriteLine($"=== {hw.HardwareType}: {hw.Name} ===");
    PrintSensors(hw, 0);
}

void PrintSensors(IHardware hw, int depth)
{
    var pad = new string(' ', depth * 2);
    foreach (var s in hw.Sensors)
    {
        if (s.SensorType == SensorType.Temperature || s.SensorType == SensorType.Load)
            writer.WriteLine($"{pad}{s.SensorType}: {s.Name} = {s.Value}");
    }
    foreach (var sub in hw.SubHardware)
    {
        writer.WriteLine($"{pad}  [Sub] {sub.Name}");
        PrintSensors(sub, depth + 2);
    }
}

computer.Close();
