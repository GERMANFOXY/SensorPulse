using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SnsorPulse.Services;

public sealed class FpsMonitorService : IDisposable
{
    private readonly object _lock = new();
    private Thread? _thread;
    private volatile bool _running;
    private bool _disposed;

    public double CurrentFps { get; private set; }
    public double MinFps { get; private set; } = double.MaxValue;
    public double MaxFps { get; private set; }
    public double AverageFps { get; private set; }

    private double _fpsSum;
    private int _fpsSamples;

    public void Start()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_running)
            return;

        _running = true;
        _thread = new Thread(MonitorLoop)
        {
            IsBackground = true,
            Name = "FpsMonitor",
            Priority = ThreadPriority.BelowNormal
        };
        _thread.Start();
    }

    private void MonitorLoop()
    {
        var frames = 0;
        var sw = Stopwatch.StartNew();

        while (_running)
        {
            NativeMethods.DwmFlush();
            frames++;

            var elapsed = sw.Elapsed.TotalSeconds;
            if (elapsed < 0.5)
                continue;

            var fps = frames / elapsed;

            lock (_lock)
            {
                CurrentFps = fps;
                if (fps > 0)
                {
                    MinFps = Math.Min(MinFps, fps);
                    MaxFps = Math.Max(MaxFps, fps);
                    _fpsSum += fps;
                    _fpsSamples++;
                    AverageFps = _fpsSum / _fpsSamples;
                }
            }

            frames = 0;
            sw.Restart();
        }
    }

    public void Update()
    {
        // FPS wird im Hintergrundthread aktualisiert
    }

    public void Reset()
    {
        lock (_lock)
        {
            CurrentFps = 0;
            MinFps = double.MaxValue;
            MaxFps = 0;
            AverageFps = 0;
            _fpsSum = 0;
            _fpsSamples = 0;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _running = false;
        _thread?.Join(TimeSpan.FromSeconds(2));
        _disposed = true;
    }

    private static class NativeMethods
    {
        [DllImport("dwmapi.dll")]
        public static extern int DwmFlush();
    }
}
