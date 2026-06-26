namespace SnsorPulse.Models;

public sealed class ComponentStats
{
    public TrackedMetric Temperature { get; } = new();
    public TrackedMetric Usage { get; } = new();

    public void Reset()
    {
        Temperature.Reset();
        Usage.Reset();
    }
}
