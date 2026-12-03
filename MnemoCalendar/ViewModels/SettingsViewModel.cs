using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.Settings;

namespace MnemoCalendar.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService;
    private readonly AppSettings _settings;
    private readonly ThemeViewModel _themeVM;

    [ObservableProperty]
    private ObservableObject _currentSectionViewModel;

    [ObservableProperty]
    private string _currentSectionName = string.Empty;

    private readonly Dictionary<string, string> _sectionDescriptionPool = new()
    {
        {"Theme", "Customize color mode, primary accent color, and text scale across Mnemo Calendar."},
        {"Language","Select your language" },
        {"Notification", "Customize notification preferences"},
        {"Data", "Import or Export your calendar data to bring to another devices"},
        {"About", "See more about authors and app details"}
    };

    [ObservableProperty]
    private string _sectionDescription = string.Empty;

    public SettingsViewModel()
    {
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();
        _themeVM = new ThemeViewModel(_settings, () => _settingsService.Save(_settings));

        CurrentSectionViewModel = _themeVM;
        CurrentSectionName = "Theme";
        SectionDescription = _sectionDescriptionPool["Theme"];
    }

    [RelayCommand]
    public void Navigate(string section)
    {
        CurrentSectionViewModel = section switch
        {
            "Theme" => _themeVM,
            _ => _themeVM
        };
        CurrentSectionName = section;
        SectionDescription = _sectionDescriptionPool[section];
    }
}
