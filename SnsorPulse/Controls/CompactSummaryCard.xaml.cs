using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

namespace SnsorPulse.Controls;

public partial class CompactSummaryCard : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(CompactSummaryCard));

    public static readonly DependencyProperty TempLabelProperty =
        DependencyProperty.Register(nameof(TempLabel), typeof(string), typeof(CompactSummaryCard));

    public static readonly DependencyProperty UsageLabelProperty =
        DependencyProperty.Register(nameof(UsageLabel), typeof(string), typeof(CompactSummaryCard));

    public static readonly DependencyProperty TempValueProperty =
        DependencyProperty.Register(nameof(TempValue), typeof(string), typeof(CompactSummaryCard));

    public static readonly DependencyProperty UsageValueProperty =
        DependencyProperty.Register(nameof(UsageValue), typeof(string), typeof(CompactSummaryCard));

    public static readonly DependencyProperty AccentBrushProperty =
        DependencyProperty.Register(nameof(AccentBrush), typeof(Brush), typeof(CompactSummaryCard),
            new PropertyMetadata(Brushes.White));

    public static readonly DependencyProperty ShowUsageBarProperty =
        DependencyProperty.Register(nameof(ShowUsageBar), typeof(bool), typeof(CompactSummaryCard),
            new PropertyMetadata(true));

    public static readonly DependencyProperty UsageBarWidthProperty =
        DependencyProperty.Register(nameof(UsageBarWidth), typeof(double), typeof(CompactSummaryCard));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string TempLabel
    {
        get => (string)GetValue(TempLabelProperty);
        set => SetValue(TempLabelProperty, value);
    }

    public string UsageLabel
    {
        get => (string)GetValue(UsageLabelProperty);
        set => SetValue(UsageLabelProperty, value);
    }

    public string TempValue
    {
        get => (string)GetValue(TempValueProperty);
        set => SetValue(TempValueProperty, value);
    }

    public string UsageValue
    {
        get => (string)GetValue(UsageValueProperty);
        set => SetValue(UsageValueProperty, value);
    }

    public Brush AccentBrush
    {
        get => (Brush)GetValue(AccentBrushProperty);
        set => SetValue(AccentBrushProperty, value);
    }

    public bool ShowUsageBar
    {
        get => (bool)GetValue(ShowUsageBarProperty);
        set => SetValue(ShowUsageBarProperty, value);
    }

    public double UsageBarWidth
    {
        get => (double)GetValue(UsageBarWidthProperty);
        set => SetValue(UsageBarWidthProperty, value);
    }

    public CompactSummaryCard() => InitializeComponent();
}
