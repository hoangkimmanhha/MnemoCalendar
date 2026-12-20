using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Helpers;
using MnemoCalendar.Models;
using MnemoCalendar.Services;

namespace MnemoCalendar.ViewModels.Settings;

public partial class NotificationViewModel : ObservableObject
{
    private AppSettings _settings;
    private readonly Action _saveCallback;
    private bool _isLoading;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestRingtoneCommand))]
    [NotifyCanExecuteChangedFor(nameof(SendTestNotificationCommand))]
    private bool _notificationsEnabled = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestRingtoneCommand))]
    private bool _notificationSoundEnabled = true;

    [ObservableProperty]
    private ReminderOption? _selectedReminderOption;

    [ObservableProperty]
    private ReminderOption? _selectedSnoozeOption;

    [ObservableProperty]
    private string _selectedRingtone = "Alarm";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public ObservableCollection<ReminderOption> ReminderOptions { get; } = new()
    {
        new ReminderOption { Minutes = 5, ResourceKey = "Str_Rem_5m", Label = "5 minutes before" },
        new ReminderOption { Minutes = 10, ResourceKey = "Str_Rem_10m", Label = "10 minutes before" },
        new ReminderOption { Minutes = 15, ResourceKey = "Str_Rem_15m", Label = "15 minutes before" },
        new ReminderOption { Minutes = 30, ResourceKey = "Str_Rem_30m", Label = "30 minutes before" },
        new ReminderOption { Minutes = 60, ResourceKey = "Str_Rem_60m", Label = "1 hour before" }
    };

    public ObservableCollection<ReminderOption> SnoozeOptions { get; } = new()
    {
        new ReminderOption { Minutes = 5, ResourceKey = "Str_Snooze_5m", Label = "5 minutes" },
        new ReminderOption { Minutes = 10, ResourceKey = "Str_Snooze_10m", Label = "10 minutes" },
        new ReminderOption { Minutes = 15, ResourceKey = "Str_Snooze_15m", Label = "15 minutes" },
        new ReminderOption { Minutes = 30, ResourceKey = "Str_Snooze_30m", Label = "30 minutes" }
    };

    public ObservableCollection<string> AvailableRingtones { get; } = new();

    public NotificationViewModel(AppSettings settings, Action saveCallback)
    {
        _settings = settings;
        _saveCallback = saveCallback;

        LoadRingtones();
        RefreshLocalizedOptions();
        Reload(settings);
    }

    public void RefreshLocalizedOptions()
    {
        foreach (var option in ReminderOptions)
        {
            option.Label = LanguageService.GetString(option.ResourceKey, option.Label);
        }

        foreach (var option in SnoozeOptions)
        {
            option.Label = LanguageService.GetString(option.ResourceKey, option.Label);
        }
    }

    private void LoadRingtones()
    {
        AvailableRingtones.Clear();
        var ringtones = ConfigReader.ParseList("ringtone.list");
        if (ringtones.Count == 0)
        {
            ringtones.Add("Alarm");
        }

        foreach (var ringtone in ringtones)
        {
            AvailableRingtones.Add(ringtone);
        }
    }

    public void Reload(AppSettings settings)
    {
        _isLoading = true;
        _settings = settings;

        NotificationsEnabled = settings.NotificationsEnabled;
        NotificationSoundEnabled = settings.NotificationSoundEnabled;
        SelectedReminderOption = ReminderOptions.FirstOrDefault(r => r.Minutes == settings.DefaultReminderMinutes)
                                 ?? ReminderOptions[1];
        SelectedSnoozeOption = SnoozeOptions.FirstOrDefault(s => s.Minutes == settings.SnoozeMinutes)
                               ?? SnoozeOptions[1];

        string ringtone = AvailableRingtones.Contains(settings.Ringtone)
            ? settings.Ringtone
            : AvailableRingtones[0];
        SelectedRingtone = ringtone;

        IsErrorStatus = false;
        StatusMessage = string.Empty;
        _isLoading = false;
    }

    partial void OnNotificationsEnabledChanged(bool value)
    {
        if (_isLoading)
            return;

        _settings.NotificationsEnabled = value;
        _saveCallback();
        SetStatus(value
            ? LanguageService.GetString("Str_Status_NotifEnabled", "Desktop notifications enabled.")
            : LanguageService.GetString("Str_Status_NotifPaused", "Desktop notifications paused."));
    }

    partial void OnNotificationSoundEnabledChanged(bool value)
    {
        if (_isLoading)
            return;

        _settings.NotificationSoundEnabled = value;
        _saveCallback();
        SetStatus(value
            ? LanguageService.GetString("Str_Status_SoundOn", "Notification sound turned on.")
            : LanguageService.GetString("Str_Status_SoundOff", "Notification sound muted."));
    }

    partial void OnSelectedReminderOptionChanged(ReminderOption? value)
    {
        if (_isLoading || value is null)
            return;

        _settings.DefaultReminderMinutes = value.Minutes;
        ConfigWriter.Update("settings.notification", (value.Minutes * 60).ToString());
        _saveCallback();
        SetStatus(string.Format(
            LanguageService.GetString("Str_Status_ReminderSet", "Default reminder set to {0}."),
            value.Label));
    }

    partial void OnSelectedSnoozeOptionChanged(ReminderOption? value)
    {
        if (_isLoading || value is null)
            return;

        _settings.SnoozeMinutes = value.Minutes;
        _saveCallback();
        SetStatus(string.Format(
            LanguageService.GetString("Str_Status_SnoozeSet", "Snooze duration updated to {0}."),
            value.Label));
    }

    partial void OnSelectedRingtoneChanged(string value)
    {
        if (_isLoading || string.IsNullOrWhiteSpace(value))
            return;

        _settings.Ringtone = value;
        ConfigWriter.Update("ringtone.current", value);
        _saveCallback();
        SetStatus(string.Format(
            LanguageService.GetString("Str_Status_RingtoneChanged", "Ringtone changed to {0}."),
            value));
    }

    private bool CanPlayRingtone() => NotificationsEnabled && NotificationSoundEnabled && !string.IsNullOrWhiteSpace(SelectedRingtone);
    private bool CanSendToast() => NotificationsEnabled;

    [RelayCommand(CanExecute = nameof(CanPlayRingtone))]
    private void TestRingtone()
    {
        try
        {
            NotificationService.PlayRingtone(SelectedRingtone);
            SetStatus(string.Format(
                LanguageService.GetString("Str_Status_PlayingRingtone", "Playing ringtone preview: {0}."),
                SelectedRingtone));
        }
        catch (Exception ex)
        {
            SetStatus(string.Format(
                LanguageService.GetString("Str_Status_RingtoneError", "Unable to play ringtone preview: {0}"),
                ex.Message), isError: true);
        }
    }

    [RelayCommand(CanExecute = nameof(CanSendToast))]
    private void SendTestNotification()
    {
        try
        {
            string body = string.Format(
                LanguageService.GetString("Str_Status_TestToastBody", "Test reminder ({0} · Ringtone: {1})"),
                SelectedReminderOption?.Label ?? "10 minutes before",
                SelectedRingtone);
            NotificationService.ShowToast("Mnemo Calendar", body);
            SetStatus(LanguageService.GetString("Str_Status_TestToastSent", "Test notification sent to Windows Action Center."));
        }
        catch (Exception ex)
        {
            SetStatus(string.Format(
                LanguageService.GetString("Str_Status_TestToastError", "Unable to send test notification: {0}"),
                ex.Message), isError: true);
        }
    }

    [RelayCommand]
    private void ClearScheduled()
    {
        try
        {
            NotificationService.CancelAllScheduledEventNotification();
            SetStatus(LanguageService.GetString("Str_Status_ClearedScheduled", "All scheduled desktop reminders have been cleared."));
        }
        catch (Exception ex)
        {
            SetStatus(string.Format(
                LanguageService.GetString("Str_Status_ClearScheduledError", "Unable to clear scheduled reminders: {0}"),
                ex.Message), isError: true);
        }
    }

    [RelayCommand]
    private void ResetNotifications()
    {
        var defaults = new AppSettings();
        _settings.NotificationsEnabled = defaults.NotificationsEnabled;
        _settings.NotificationSoundEnabled = defaults.NotificationSoundEnabled;
        _settings.DefaultReminderMinutes = defaults.DefaultReminderMinutes;
        _settings.SnoozeMinutes = defaults.SnoozeMinutes;
        _settings.Ringtone = defaults.Ringtone;

        ConfigWriter.Update("settings.notification", (defaults.DefaultReminderMinutes * 60).ToString());
        ConfigWriter.Update("ringtone.current", defaults.Ringtone);
        _saveCallback();

        Reload(_settings);
        SetStatus(LanguageService.GetString("Str_Status_NotifReset", "Notification preferences restored to defaults."));
    }

    private void SetStatus(string message, bool isError = false)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
