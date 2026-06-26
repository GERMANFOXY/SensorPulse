using System.Globalization;
using System.Windows.Data;

namespace SnsorPulse.Converters;

public sealed class PercentToWidthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not double percent)
            return 0.0;

        var maxWidth = 200.0;
        if (parameter is string s && double.TryParse(s, NumberStyles.Any, culture, out var parsed))
            maxWidth = parsed;
        else if (parameter is double d)
            maxWidth = d;

        return Math.Clamp(percent, 0, 100) / 100.0 * maxWidth;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
