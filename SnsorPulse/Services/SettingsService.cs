using System.IO;
using System.Text.Json;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class SettingsService
{
    private static readonly string SettingsDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SensorPulse");

    private static readonly string SettingsPath = Path.Combine(SettingsDir, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AppSettings Current { get; set; } = AppSettings.CreateDefault();

    public event Action? SettingsChanged;

    public void Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                Current = AppSettings.CreateDefault();
                return;
            }

            var json = File.ReadAllText(SettingsPath);
            Current = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? AppSettings.CreateDefault();
        }
        catch
        {
            Current = AppSettings.CreateDefault();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(SettingsDir);
        var json = JsonSerializer.Serialize(Current, JsonOptions);
        File.WriteAllText(SettingsPath, json);
        SettingsChanged?.Invoke();
    }

    public void Update(Action<AppSettings> configure)
    {
        configure(Current);
        Save();
    }
}
