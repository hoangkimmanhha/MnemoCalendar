using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Helpers;
using MnemoCalendar.Models;
using MnemoCalendar.Services;

namespace MnemoCalendar.ViewModels.Settings;

public partial class ThemeViewModel : ObservableObject
{
    private AppSettings _settings;
    private readonly Action _saveCallback;
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDarkMode))]
    [NotifyPropertyChangedFor(nameof(IsLightMode))]
    private string _selectedThemeMode = "Dark";

    [ObservableProperty]
    private string _selectedAccentHex = "#67B0EB";

    [ObservableProperty]
    private double _fontSizeRegular = 16;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<AccentColorOption> AccentColors { get; } = new();

    public bool IsDarkMode => string.Equals(SelectedThemeMode, "Dark", StringComparison.OrdinalIgnoreCase);
    public bool IsLightMode => string.Equals(SelectedThemeMode, "Light", StringComparison.OrdinalIgnoreCase);

    public ThemeViewModel(AppSettings settings, Action saveCallback)
    {
        _settings = settings;
        _saveCallback = saveCallback;

        LoadAccentPalette();
        Reload(settings);
    }

    private void LoadAccentPalette()
    {
        AccentColors.Clear();
        var configColors = ConfigReader.ParseDictionary("default.colors");

        if (configColors.Count > 0)
        {
            foreach (var (name, hex) in configColors)
            {
                AccentColors.Add(new AccentColorOption { Name = name, Hex = hex });
            }
        }
        else
        {
            AccentColors.Add(new AccentColorOption { Name = "Sky Blue", Hex = "#67B0EB" });
            AccentColors.Add(new AccentColorOption { Name = "Windows Blue", Hex = "#0078D4" });
            AccentColors.Add(new AccentColorOption { Name = "Emerald", Hex = "#3CB371" });
            AccentColors.Add(new AccentColorOption { Name = "Coral", Hex = "#FF7F50" });
            AccentColors.Add(new AccentColorOption { Name = "Purple", Hex = "#9370DB" });
            AccentColors.Add(new AccentColorOption { Name = "Teal", Hex = "#008080" });
        }
    }

    public void Reload(AppSettings settings)
    {
        _isLoading = true;
        _settings = settings;
        SelectedThemeMode = settings.ThemeMode;
        SelectedAccentHex = settings.AccentColorHex;
        FontSizeRegular = settings.FontSizeRegular;
        UpdateAccentSelectionState(SelectedAccentHex);
        StatusMessage = string.Empty;
        _isLoading = false;
    }

    partial void OnFontSizeRegularChanged(double value)
    {
        if (_isLoading)
            return;

        _settings.FontSizeRegular = value;
        ThemeService.ApplyFontSize(value);
        _saveCallback();
        StatusMessage = $"Font size updated to {value:0} pt.";
    }

    [RelayCommand]
    private void SelectTheme(string themeMode)
    {
        if (string.IsNullOrWhiteSpace(themeMode))
            return;

        SelectedThemeMode = themeMode;
        _settings.ThemeMode = themeMode;

        ThemeService.ApplyTheme(themeMode);
        ThemeService.ApplyAccentColor(SelectedAccentHex);
        _saveCallback();

        StatusMessage = $"Switched to {themeMode} theme.";
    }

    [RelayCommand]
    private void SelectAccentColor(AccentColorOption? option)
    {
        if (option is null)
            return;

        SelectedAccentHex = option.Hex;
        _settings.AccentColorHex = option.Hex;
        UpdateAccentSelectionState(option.Hex);

        ThemeService.ApplyAccentColor(option.Hex);
        _saveCallback();

        StatusMessage = $"Accent color changed to {option.Name}.";
    }

    [RelayCommand]
    private void ResetTheme()
    {
        var defaults = new AppSettings();
        _isLoading = true;
        SelectedThemeMode = defaults.ThemeMode;
        SelectedAccentHex = defaults.AccentColorHex;
        FontSizeRegular = defaults.FontSizeRegular;
        _isLoading = false;

        _settings.ThemeMode = defaults.ThemeMode;
        _settings.AccentColorHex = defaults.AccentColorHex;
        _settings.FontSizeRegular = defaults.FontSizeRegular;
        UpdateAccentSelectionState(defaults.AccentColorHex);

        ThemeService.ApplySettings(_settings);
        _saveCallback();

        StatusMessage = "Theme settings restored to defaults.";
    }

    private void UpdateAccentSelectionState(string hex)
    {
        foreach (var item in AccentColors)
        {
            item.IsSelected = string.Equals(item.Hex, hex, StringComparison.OrdinalIgnoreCase);
        }
    }
}