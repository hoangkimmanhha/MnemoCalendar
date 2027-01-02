namespace MnemoCalendar.Models;

public class AppSettings
{
    // Theme settings
    public string ThemeMode { get; set; } = "Dark";
    public string AccentColorHex { get; set; } = "#6495ED";
    public double FontSizeRegular { get; set; } = 16;
    public string Mascot { get; set; } = "Rocket";

    // Language & Regional settings
    public string LanguageCode { get; set; } = "en-US";
    public bool Use24HourFormat { get; set; } = true;
    public string FirstDayOfWeek { get; set; } = "Monday";

    // Notification settings
    public bool NotificationsEnabled { get; set; } = true;
    public bool NotificationSoundEnabled { get; set; } = true;
    public int DefaultReminderMinutes { get; set; } = 10;
    public int SnoozeMinutes { get; set; } = 10;
    public string Ringtone { get; set; } = "Alarm";
}
