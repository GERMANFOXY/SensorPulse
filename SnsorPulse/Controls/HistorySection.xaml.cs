using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace SnsorPulse.Controls;

public partial class HistorySection : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(HistorySection));

    public static readonly DependencyProperty TempLabelProperty =
        DependencyProperty.Register(nameof(TempLabel), typeof(string), typeof(HistorySection));

    public static readonly DependencyProperty UsageLabelProperty =
        DependencyProperty.Register(nameof(UsageLabel), typeof(string), typeof(HistorySection));

    public static readonly DependencyProperty TempValuesProperty =
        DependencyProperty.Register(nameof(TempValues), typeof(IEnumerable), typeof(HistorySection));

    public static readonly DependencyProperty UsageValuesProperty =
        DependencyProperty.Register(nameof(UsageValues), typeof(IEnumerable), typeof(HistorySection));

    public static readonly DependencyProperty AccentBrushProperty =
        DependencyProperty.Register(nameof(AccentBrush), typeof(Brush), typeof(HistorySection));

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

    public IEnumerable? TempValues
    {
        get => (IEnumerable?)GetValue(TempValuesProperty);
        set => SetValue(TempValuesProperty, value);
    }

    public IEnumerable? UsageValues
    {
        get => (IEnumerable?)GetValue(UsageValuesProperty);
        set => SetValue(UsageValuesProperty, value);
    }

    public Brush AccentBrush
    {
        get => (Brush)GetValue(AccentBrushProperty);
        set => SetValue(AccentBrushProperty, value);
    }

    public HistorySection() => InitializeComponent();
}
