using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SnsorPulse.Models;

namespace SnsorPulse.Services;

public static class ThemeManager
{
    public static void Apply(string theme)
    {
        var app = System.Windows.Application.Current;
        if (app is null)
            return;

        var dictionaries = app.Resources.MergedDictionaries;
        var existing = dictionaries.FirstOrDefault(d =>
        {
            var src = d.Source?.OriginalString ?? "";
            return src.Contains("Themes/Dark", StringComparison.OrdinalIgnoreCase)
                   || src.Contains("Themes/Light", StringComparison.OrdinalIgnoreCase);
        });

        if (existing is not null)
            dictionaries.Remove(existing);

        var path = theme.Equals("light", StringComparison.OrdinalIgnoreCase)
            ? "Themes/Light.xaml"
            : "Themes/Dark.xaml";

        dictionaries.Add(new ResourceDictionary { Source = new Uri(path, UriKind.Relative) });
    }

    public static void ApplyFromSettings(AppSettings settings) => Apply(settings.Theme);
}
