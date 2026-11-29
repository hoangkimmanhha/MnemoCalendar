using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.ViewModels.Settings;
using System.Data;

namespace MnemoCalendar.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ThemeViewModel _themeVM = new();

    [ObservableProperty]
    private ObservableObject _currentSectionViewModel;

    [ObservableProperty]
    private string _currentSectionName = string.Empty;

    private readonly Dictionary<string, string> _sectionDescriptionPool = new()
    {
        {"Theme", "Switch between dark mode and light mode"},
        {"Language","Select your language" },
        {"Notification", "Customize notification preferences"},
        {"Data", "Import or Export your calendar data to bring to another devices"},
        {"About", "See more about authors and app details"}
    };

    [ObservableProperty]
    private string _sectionDescription = string.Empty;

    public SettingsViewModel()
    {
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