using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.Settings;

namespace MnemoCalendar.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService;
    private AppSettings _settings;
    private readonly ThemeViewModel _themeVM;
    private readonly LanguageViewModel _languageVM;
    private readonly NotificationViewModel _notificationVM;
    private readonly AboutViewModel _aboutVM;

    private string _activeSectionKey = "Theme";

    [ObservableProperty]
    private ObservableObject _currentSectionViewModel;

    [ObservableProperty]
    private string _currentSectionName = string.Empty;

    [ObservableProperty]
    private string _sectionDescription = string.Empty;

    public SettingsViewModel()
    {
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();

        _themeVM = new ThemeViewModel(_settings, SaveSettings);
        _languageVM = new LanguageViewModel(_settings, SaveSettings, OnLanguageChanged);
        _notificationVM = new NotificationViewModel(_settings, SaveSettings);
        _aboutVM = new AboutViewModel(_settingsService.GetSettingsFilePath());

        CurrentSectionViewModel = _themeVM;
        RefreshSectionHeader();
    }

    private void SaveSettings()
    {
        _settingsService.Save(_settings);
    }

    private void OnLanguageChanged()
    {
        _languageVM.RefreshLocalizedOptions();
        _notificationVM.RefreshLocalizedOptions();
        RefreshSectionHeader();
    }

    private void RefreshSectionHeader()
    {
        (CurrentSectionName, SectionDescription) = _activeSectionKey switch
        {
            "Theme" => (
                LanguageService.GetString("Str_Nav_Theme", "Theme"),
                LanguageService.GetString("Str_Desc_Theme", "Customize color mode, primary accent color, and text scale across Mnemo Calendar.")),
            "Language" => (
                LanguageService.GetString("Str_Nav_Language", "Language"),
                LanguageService.GetString("Str_Desc_Language", "Choose display language, time format, and week start day.")),
            "Notification" => (
                LanguageService.GetString("Str_Nav_Notification", "Notifications"),
                LanguageService.GetString("Str_Desc_Notification", "Configure event reminders, notification sounds, and system ringtones.")),
            "Data" => (
                LanguageService.GetString("Str_Nav_Data", "Data"),
                LanguageService.GetString("Str_Desc_Data", "Import or Export your calendar data to bring to another devices")),
            "About" => (
                LanguageService.GetString("Str_Nav_About", "About"),
                LanguageService.GetString("Str_Desc_About", "Learn more about Mnemo Calendar, technology stack, and system details.")),
            _ => ("Theme", "")
        };
    }

    [RelayCommand]
    public void Navigate(string section)
    {
        _activeSectionKey = section;
        CurrentSectionViewModel = section switch
        {
            "Theme" => _themeVM,
            "Language" => _languageVM,
            "Notification" => _notificationVM,
            "About" => _aboutVM,
            _ => _themeVM
        };

        RefreshSectionHeader();
    }
}
