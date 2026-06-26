namespace SnsorPulse.Services;

public sealed class HistoryBuffer
{
    private readonly int _capacity;
    private readonly Queue<double> _values = new();

    public HistoryBuffer(int capacity) => _capacity = capacity;

    public IReadOnlyList<double> Values => _values.ToList();

    public void Add(double value)
    {
        if (double.IsNaN(value) || value <= 0)
            return;

        _values.Enqueue(value);
        while (_values.Count > _capacity)
            _values.Dequeue();
    }

    public void Clear() => _values.Clear();
}
