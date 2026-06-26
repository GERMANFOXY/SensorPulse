using System.Drawing;
using System.Windows.Forms;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public sealed class TrayService : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly ContextMenuStrip _menu;
    private readonly ToolStripMenuItem _showItem;
    private readonly ToolStripMenuItem _overlayItem;
    private readonly ToolStripMenuItem _updatesItem;
    private readonly ToolStripMenuItem _exitItem;

    public event Action? ShowRequested;
    public event Action? OverlayToggleRequested;
    public event Action? CheckUpdatesRequested;
    public event Action? ExitRequested;

    public TrayService()
    {
        _showItem = new ToolStripMenuItem();
        _overlayItem = new ToolStripMenuItem();
        _updatesItem = new ToolStripMenuItem();
        _exitItem = new ToolStripMenuItem();

        _menu = new ContextMenuStrip();
        _menu.Items.Add(_showItem);
        _menu.Items.Add(_overlayItem);
        _menu.Items.Add(_updatesItem);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(_exitItem);

        _showItem.Click += (_, _) => ShowRequested?.Invoke();
        _overlayItem.Click += (_, _) => OverlayToggleRequested?.Invoke();
        _updatesItem.Click += (_, _) => CheckUpdatesRequested?.Invoke();
        _exitItem.Click += (_, _) => ExitRequested?.Invoke();

        _icon = new NotifyIcon
        {
            Visible = true,
            ContextMenuStrip = _menu,
            Icon = CreateIcon(),
            Text = "SensorPulse"
        };

        _icon.DoubleClick += (_, _) => ShowRequested?.Invoke();
        UpdateLabels();
    }

    public void UpdateTooltip(string cpu, string gpu, string ram, string fps)
    {
        _icon.Text = L10n.Format("TrayTooltip", cpu, gpu, ram, fps);
        if (_icon.Text.Length > 63)
            _icon.Text = _icon.Text[..63];
    }

    public void ShowBalloon(string title, string message)
    {
        _icon.BalloonTipTitle = title;
        _icon.BalloonTipText = message;
        _icon.ShowBalloonTip(3000);
    }

    public void UpdateLabels()
    {
        _showItem.Text = L10n.Get("TrayShow");
        _overlayItem.Text = L10n.Get("TrayOverlay");
        _updatesItem.Text = L10n.Get("TrayCheckUpdates");
        _exitItem.Text = L10n.Get("TrayExit");
    }

    private static Icon CreateIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(13, 17, 23));
        using var brush = new SolidBrush(Color.FromArgb(88, 166, 255));
        g.FillEllipse(brush, 6, 6, 20, 20);
        return Icon.FromHandle(bmp.GetHicon());
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
        _menu.Dispose();
    }
}
