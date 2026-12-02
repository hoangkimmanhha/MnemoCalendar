using System.Windows;
using System.Windows.Media;
using MnemoCalendar.Models;

namespace MnemoCalendar.Services;

public static class ThemeService
{
    private const string DarkThemeSource = "/Resources/Dark.xaml";
    private const string LightThemeSource = "/Resources/Light.xaml";

    public static void ApplySettings(AppSettings settings)
    {
        ApplyTheme(settings.ThemeMode);
        ApplyAccentColor(settings.AccentColorHex);
        ApplyFontSize(settings.FontSizeRegular);
    }

    public static void ApplyTheme(string themeMode)
    {
        if (Application.Current is null)
            return;

        string targetSource = string.Equals(themeMode, "Light", StringComparison.OrdinalIgnoreCase)
            ? LightThemeSource
            : DarkThemeSource;

        var mergedDictionaries = Application.Current.Resources.MergedDictionaries;
        ResourceDictionary? existingTheme = mergedDictionaries.FirstOrDefault(d =>
            d.Source is not null &&
            (d.Source.OriginalString.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase) ||
             d.Source.OriginalString.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase)));

        var newTheme = new ResourceDictionary
        {
            Source = new Uri(targetSource, UriKind.Relative)
        };

        if (existingTheme is not null)
        {
            int index = mergedDictionaries.IndexOf(existingTheme);
            mergedDictionaries[index] = newTheme;
        }
        else
        {
            mergedDictionaries.Insert(0, newTheme);
        }
    }

    public static void ApplyAccentColor(string? hexColor)
    {
        if (Application.Current is null)
            return;

        string? validHex = ColorHelper.ValidateColorHex(hexColor);
        if (validHex is null)
            return;

        if (ColorConverter.ConvertFromString(validHex) is Color color)
        {
            Application.Current.Resources["PrimaryColor"] = new SolidColorBrush(color);
        }
    }

    public static void ApplyFontSize(double fontSize)
    {
        if (Application.Current is null)
            return;

        double clamped = Math.Clamp(fontSize, 12, 24);
        Application.Current.Resources["FontSizeRegular"] = clamped;
    }
}
