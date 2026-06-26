using System.Windows;
using System.Windows.Input;
using SnsorPulse.Models;
using SnsorPulse.Services;

namespace SnsorPulse.Views;

public partial class FpsOverlayWindow : Window
{
    private readonly SettingsService _settings;

    public FpsOverlayWindow(SettingsService settings)
    {
        _settings = settings;
        InitializeComponent();
        ApplySettings();
        LocationChanged += (_, _) => SavePosition();
    }

    public void ApplySettings()
    {
        var s = _settings.Current;
        Left = s.OverlayLeft;
        Top = s.OverlayTop;
        OverlayRoot.Opacity = s.OverlayOpacity;
        FpsText.FontSize = s.OverlayFontSize;
        LabelText.Text = L10n.Get("FpsOverlayLabel");
        LabelText.FontSize = Math.Max(11, s.OverlayFontSize * 0.55);
    }

    public void UpdateFps(double fps)
    {
        FpsText.Text = fps > 0 ? $"{fps:F0}" : "—";
    }

    private void SavePosition()
    {
        _settings.Update(s =>
        {
            s.OverlayLeft = Left;
            s.OverlayTop = Top;
        });
    }

    private void OnDragStart(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }
}
