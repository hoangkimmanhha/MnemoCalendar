using System.Globalization;
using System.Windows;

namespace MnemoCalendar.Services;

public static class LanguageService
{
    private const string EnUsSource = "/Resources/Strings.en-US.xaml";
    private const string ViVnSource = "/Resources/Strings.vi-VN.xaml";

    public static void ApplyLanguage(string languageCode)
    {
        string normalized = string.Equals(languageCode, "vi-VN", StringComparison.OrdinalIgnoreCase)
            ? "vi-VN"
            : "en-US";

        var culture = new CultureInfo(normalized);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        if (Application.Current is null)
            return;

        string targetSource = normalized == "vi-VN" ? ViVnSource : EnUsSource;
        var mergedDictionaries = Application.Current.Resources.MergedDictionaries;

        ResourceDictionary? existingStrings = mergedDictionaries.FirstOrDefault(d =>
            d.Source is not null &&
            (d.Source.OriginalString.EndsWith("Strings.en-US.xaml", StringComparison.OrdinalIgnoreCase) ||
             d.Source.OriginalString.EndsWith("Strings.vi-VN.xaml", StringComparison.OrdinalIgnoreCase)));

        var newStrings = new ResourceDictionary
        {
            Source = new Uri(targetSource, UriKind.Relative)
        };

        if (existingStrings is not null)
        {
            int index = mergedDictionaries.IndexOf(existingStrings);
            mergedDictionaries[index] = newStrings;
        }
        else
        {
            mergedDictionaries.Add(newStrings);
        }
    }

    public static string GetString(string resourceKey, string fallback = "")
    {
        if (Application.Current?.TryFindResource(resourceKey) is string value)
        {
            return value;
        }

        return fallback;
    }
}
