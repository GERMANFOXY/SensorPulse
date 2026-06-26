using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;

namespace SnsorPulse.Controls;

public partial class MetricGroup : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(MetricGroup));

    public static readonly DependencyProperty CurrentValueProperty =
        DependencyProperty.Register(nameof(CurrentValue), typeof(string), typeof(MetricGroup));

    public static readonly DependencyProperty MinValueProperty =
        DependencyProperty.Register(nameof(MinValue), typeof(string), typeof(MetricGroup));

    public static readonly DependencyProperty AvgValueProperty =
        DependencyProperty.Register(nameof(AvgValue), typeof(string), typeof(MetricGroup));

    public static readonly DependencyProperty MaxValueProperty =
        DependencyProperty.Register(nameof(MaxValue), typeof(string), typeof(MetricGroup));

    public static readonly DependencyProperty HistoryCaptionProperty =
        DependencyProperty.Register(nameof(HistoryCaption), typeof(string), typeof(MetricGroup),
            new PropertyMetadata("Verlauf seit App-Start"));

    public static readonly DependencyProperty MinLabelProperty =
        DependencyProperty.Register(nameof(MinLabel), typeof(string), typeof(MetricGroup),
            new PropertyMetadata("Minimum"));

    public static readonly DependencyProperty AvgLabelProperty =
        DependencyProperty.Register(nameof(AvgLabel), typeof(string), typeof(MetricGroup),
            new PropertyMetadata("Durchschnitt"));

    public static readonly DependencyProperty MaxLabelProperty =
        DependencyProperty.Register(nameof(MaxLabel), typeof(string), typeof(MetricGroup),
            new PropertyMetadata("Maximum"));

    public static readonly DependencyProperty AccentBrushProperty =
        DependencyProperty.Register(nameof(AccentBrush), typeof(Brush), typeof(MetricGroup),
            new PropertyMetadata(Brushes.White));

    public static readonly DependencyProperty ShowProgressBarProperty =
        DependencyProperty.Register(nameof(ShowProgressBar), typeof(bool), typeof(MetricGroup),
            new PropertyMetadata(false, OnShowProgressBarChanged));

    public static readonly DependencyProperty ProgressBarWidthProperty =
        DependencyProperty.Register(nameof(ProgressBarWidth), typeof(double), typeof(MetricGroup));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string CurrentValue
    {
        get => (string)GetValue(CurrentValueProperty);
        set => SetValue(CurrentValueProperty, value);
    }

    public string MinValue
    {
        get => (string)GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }

    public string AvgValue
    {
        get => (string)GetValue(AvgValueProperty);
        set => SetValue(AvgValueProperty, value);
    }

    public string MaxValue
    {
        get => (string)GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    public string HistoryCaption
    {
        get => (string)GetValue(HistoryCaptionProperty);
        set => SetValue(HistoryCaptionProperty, value);
    }

    public string MinLabel
    {
        get => (string)GetValue(MinLabelProperty);
        set => SetValue(MinLabelProperty, value);
    }

    public string AvgLabel
    {
        get => (string)GetValue(AvgLabelProperty);
        set => SetValue(AvgLabelProperty, value);
    }

    public string MaxLabel
    {
        get => (string)GetValue(MaxLabelProperty);
        set => SetValue(MaxLabelProperty, value);
    }

    public Brush AccentBrush
    {
        get => (Brush)GetValue(AccentBrushProperty);
        set => SetValue(AccentBrushProperty, value);
    }

    public bool ShowProgressBar
    {
        get => (bool)GetValue(ShowProgressBarProperty);
        set => SetValue(ShowProgressBarProperty, value);
    }

    public double ProgressBarWidth
    {
        get => (double)GetValue(ProgressBarWidthProperty);
        set => SetValue(ProgressBarWidthProperty, value);
    }

    public MetricGroup()
    {
        InitializeComponent();
    }

    private static void OnShowProgressBarChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MetricGroup group)
            group.ProgressHost.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
    }
}
