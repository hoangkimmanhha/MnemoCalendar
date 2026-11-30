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

    public SettingsViewModel()
    {
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();
        _themeVM = new ThemeViewModel(_settings, () => _settingsService.Save(_settings));

        CurrentSectionViewModel = _themeVM;
    }

    [RelayCommand]
    public void Navigate(string section)
    {
        CurrentSectionViewModel = section switch
        {
            "Theme" => _themeVM,
            _ => _themeVM
        };
    }
}