using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using SnsorPulse.Services;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;

namespace SnsorPulse.Controls;

public partial class SparklineChart : System.Windows.Controls.UserControl
{
    private const double PadX = 10;
    private const double PadY = 8;

    public static readonly DependencyProperty ValuesProperty =
        DependencyProperty.Register(nameof(Values), typeof(IEnumerable<double>), typeof(SparklineChart),
            new PropertyMetadata(null, OnChartChanged));

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(SparklineChart));

    public static readonly DependencyProperty UnitSuffixProperty =
        DependencyProperty.Register(nameof(UnitSuffix), typeof(string), typeof(SparklineChart),
            new PropertyMetadata("", OnChartChanged));

    public static readonly DependencyProperty StrokeBrushProperty =
        DependencyProperty.Register(nameof(StrokeBrush), typeof(Brush), typeof(SparklineChart),
            new PropertyMetadata(Brushes.DodgerBlue, OnChartChanged));

    public IEnumerable<double>? Values
    {
        get => (IEnumerable<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string UnitSuffix
    {
        get => (string)GetValue(UnitSuffixProperty);
        set => SetValue(UnitSuffixProperty, value);
    }

    public Brush StrokeBrush
    {
        get => (Brush)GetValue(StrokeBrushProperty);
        set => SetValue(StrokeBrushProperty, value);
    }

    public SparklineChart()
    {
        InitializeComponent();
        Loaded += (_, _) => Redraw();
        SizeChanged += (_, _) => Redraw();
    }

    private static void OnChartChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SparklineChart chart)
            chart.Redraw();
    }

    private void Redraw()
    {
        ChartCanvas.Children.Clear();
        GridCanvas.Children.Clear();

        var data = Values?.Where(v => v > 0).ToList() ?? [];
        if (data.Count < 2)
        {
            EmptyText.Visibility = Visibility.Visible;
            CurrentValueText.Text = "—";
            MinValueText.Text = "";
            MaxValueText.Text = "";
            return;
        }

        EmptyText.Visibility = Visibility.Collapsed;

        var host = ChartCanvas.Parent as FrameworkElement;
        var width = host?.ActualWidth > 0 ? host.ActualWidth : 280;
        var height = host?.ActualHeight > 0 ? host.ActualHeight : 72;

        DrawGridLines(width, height);

        var min = data.Min();
        var max = data.Max();
        var range = max - min;
        if (range < 0.01)
        {
            min -= 1;
            max += 1;
            range = max - min;
        }
        else
        {
            var pad = range * 0.12;
            min -= pad;
            max += pad;
            range = max - min;
        }

        var chartW = Math.Max(1, width - PadX * 2);
        var chartH = Math.Max(1, height - PadY * 2);

        var points = new PointCollection();
        for (var i = 0; i < data.Count; i++)
        {
            var x = PadX + i / (double)(data.Count - 1) * chartW;
            var y = PadY + chartH - (data[i] - min) / range * chartH;
            points.Add(new System.Windows.Point(x, y));
        }

        var fillPoints = new PointCollection(points);
        fillPoints.Add(new System.Windows.Point(PadX + chartW, PadY + chartH));
        fillPoints.Add(new System.Windows.Point(PadX, PadY + chartH));

        var accentColor = StrokeBrush is SolidColorBrush solid ? solid.Color : Color.FromRgb(88, 166, 255);
        var fillBrush = new LinearGradientBrush
        {
            StartPoint = new System.Windows.Point(0, 0),
            EndPoint = new System.Windows.Point(0, 1),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(70, accentColor.R, accentColor.G, accentColor.B), 0),
                new GradientStop(Color.FromArgb(8, accentColor.R, accentColor.G, accentColor.B), 1)
            }
        };

        ChartCanvas.Children.Add(new Polygon
        {
            Points = fillPoints,
            Fill = fillBrush,
            Stroke = null
        });

        ChartCanvas.Children.Add(new Polyline
        {
            Points = points,
            Stroke = StrokeBrush,
            StrokeThickness = 2,
            StrokeLineJoin = PenLineJoin.Round,
            Fill = Brushes.Transparent
        });

        var last = data[^1];
        CurrentValueText.Text = FormatValue(last);
        MinValueText.Text = $"{L10n.Get("ChartMin")} {FormatValue(data.Min())}";
        MaxValueText.Text = $"{L10n.Get("ChartMax")} {FormatValue(data.Max())}";
    }

    private void DrawGridLines(double width, double height)
    {
        var gridBrush = new SolidColorBrush(Color.FromArgb(40, 139, 148, 158));
        for (var i = 1; i <= 3; i++)
        {
            var y = height * i / 4;
            GridCanvas.Children.Add(new Line
            {
                X1 = PadX,
                X2 = width - PadX,
                Y1 = y,
                Y2 = y,
                Stroke = gridBrush,
                StrokeThickness = 1
            });
        }
    }

    private string FormatValue(double value)
    {
        var suffix = UnitSuffix;
        if (suffix is "°C")
            return $"{value:F0}{suffix}";
        if (suffix is "%")
            return $"{value:F0}{suffix}";
        return value.ToString("F1", CultureInfo.CurrentCulture);
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        Redraw();
    }
}
