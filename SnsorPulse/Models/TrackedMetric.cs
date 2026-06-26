namespace SnsorPulse.Models;

public sealed class TrackedMetric
{
    private double _sum;
    private int _count;
    private bool _hasValue;

    public double Current { get; private set; }
    public double Min { get; private set; }
    public double Max { get; private set; }
    public double Average => _count > 0 ? _sum / _count : 0;

    public void Update(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            return;

        Current = value;

        if (!_hasValue)
        {
            Min = Max = value;
            _hasValue = true;
        }
        else
        {
            Min = Math.Min(Min, value);
            Max = Math.Max(Max, value);
        }

        _sum += value;
        _count++;
    }

    public void Reset()
    {
        Current = 0;
        Min = 0;
        Max = 0;
        _sum = 0;
        _count = 0;
        _hasValue = false;
    }
}
