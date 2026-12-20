namespace MnemoCalendar.Models;

public class AppSettings
{
    // Theme settings
    public string ThemeMode { get; set; } = "Dark";
    public string AccentColorHex { get; set; } = "#6495ED";
    public double FontSizeRegular { get; set; } = 16;

    // Language & Regional settings
    public string LanguageCode { get; set; } = "en-US";
    public bool Use24HourFormat { get; set; } = true;
    public string FirstDayOfWeek { get; set; } = "Monday";

}
