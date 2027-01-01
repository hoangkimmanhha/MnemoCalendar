using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Helpers;
using MnemoCalendar.Models;
using MnemoCalendar.Services;

namespace MnemoCalendar.ViewModels.Settings;

public partial class LanguageViewModel : ObservableObject
{
    private AppSettings _settings;
    private readonly Action _saveCallback;
    private readonly Action _languageChangedCallback;
    private bool _isLoading;

    [ObservableProperty]
    private string _selectedLanguageCode = "en-US";

    [ObservableProperty]
    private bool _use24HourFormat = true;

    [ObservableProperty]
    private WeekStartOption? _selectedFirstDayOfWeek;

    [ObservableProperty]
    private string _datePreview = string.Empty;

    [ObservableProperty]
    private string _timePreview = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<LanguageOption> Languages { get; } = new()
    {
        new LanguageOption
        {
            Code = "en-US",
            DisplayName = "English (United States)",
            NativeName = "English",
            RegionLabel = "en-US"
        },
        new LanguageOption
        {
            Code = "vi-VN",
            DisplayName = "Vietnamese (Vietnam)",
            NativeName = "Tiếng Việt",
            RegionLabel = "vi-VN"
        }
    };

    public ObservableCollection<WeekStartOption> WeekStartOptions { get; } = new()
    {
        new WeekStartOption { Value = "Monday", ResourceKey = "Str_Week_Monday", Label = "Monday" },
        new WeekStartOption { Value = "Sunday", ResourceKey = "Str_Week_Sunday", Label = "Sunday" }
    };

    public LanguageViewModel(AppSettings settings, Action saveCallback, Action languageChangedCallback)
    {
        _settings = settings;
        _saveCallback = saveCallback;
        _languageChangedCallback = languageChangedCallback;

        RefreshLocalizedOptions();
        Reload(settings);
    }

    public void RefreshLocalizedOptions()
    {
        foreach (var option in WeekStartOptions)
        {
            option.Label = LanguageService.GetString(option.ResourceKey, option.Label);
        }
    }

    public void Reload(AppSettings settings)
    {
        _isLoading = true;
        _settings = settings;
        SelectedLanguageCode = settings.LanguageCode;
        Use24HourFormat = settings.Use24HourFormat;
        SelectedFirstDayOfWeek = WeekStartOptions.FirstOrDefault(w =>
                                     string.Equals(w.Value, settings.FirstDayOfWeek, StringComparison.OrdinalIgnoreCase))
                                 ?? WeekStartOptions[0];

        UpdateSelectionState(SelectedLanguageCode);
        UpdatePreviews();
        StatusMessage = string.Empty;
        _isLoading = false;
    }

    partial void OnUse24HourFormatChanged(bool value)
    {
        if (_isLoading)
            return;

        _settings.Use24HourFormat = value;
        _saveCallback();
        UpdatePreviews();
        StatusMessage = value
            ? LanguageService.GetString("Str_Status_Clock24", "Switched to 24-hour clock format.")
            : LanguageService.GetString("Str_Status_Clock12", "Switched to 12-hour (AM/PM) clock format.");
    }

    partial void OnSelectedFirstDayOfWeekChanged(WeekStartOption? value)
    {
        if (_isLoading || value is null)
            return;

        _settings.FirstDayOfWeek = value.Value;
        _saveCallback();
        StatusMessage = string.Format(
            LanguageService.GetString("Str_Status_WeekStartSet", "First day of week set to {0}."),
            value.Label);
    }

    [RelayCommand]
    private void SelectLanguage(LanguageOption? option)
    {
        if (option is null)
            return;

        SelectedLanguageCode = option.Code;
        _settings.LanguageCode = option.Code;
        UpdateSelectionState(option.Code);

        LanguageService.ApplyLanguage(option.Code);
        ConfigWriter.Update("settings.language", option.Code.ToLowerInvariant());
        _saveCallback();
        _languageChangedCallback();
        UpdatePreviews();

        StatusMessage = string.Format(
            LanguageService.GetString("Str_Status_LangSwitched", "Language switched to {0} ({1})."),
            option.NativeName,
            option.Code);
    }

    [RelayCommand]
    private void ResetLanguage()
    {
        var defaults = new AppSettings();
        _isLoading = true;
        SelectedLanguageCode = defaults.LanguageCode;
        Use24HourFormat = defaults.Use24HourFormat;
        SelectedFirstDayOfWeek = WeekStartOptions.FirstOrDefault(w =>
                                     string.Equals(w.Value, defaults.FirstDayOfWeek, StringComparison.OrdinalIgnoreCase))
                                 ?? WeekStartOptions[0];
        _isLoading = false;

        _settings.LanguageCode = defaults.LanguageCode;
        _settings.Use24HourFormat = defaults.Use24HourFormat;
        _settings.FirstDayOfWeek = defaults.FirstDayOfWeek;

        UpdateSelectionState(defaults.LanguageCode);
        LanguageService.ApplyLanguage(defaults.LanguageCode);
        ConfigWriter.Update("settings.language", defaults.LanguageCode.ToLowerInvariant());
        _saveCallback();
        _languageChangedCallback();
        UpdatePreviews();

        StatusMessage = LanguageService.GetString("Str_Status_LangReset", "Language & regional settings restored to defaults.");
    }

    private void UpdateSelectionState(string code)
    {
        foreach (var item in Languages)
        {
            item.IsSelected = string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void UpdatePreviews()
    {
        var culture = new CultureInfo(
            string.Equals(SelectedLanguageCode, "vi-VN", StringComparison.OrdinalIgnoreCase) ? "vi-VN" : "en-US");
        var sampleDate = new DateTime(2026, 12, 20, 14, 30, 0);

        DatePreview = sampleDate.ToString("dddd, dd MMMM yyyy", culture);
        TimePreview = Use24HourFormat
            ? sampleDate.ToString("HH:mm", culture)
            : sampleDate.ToString("hh:mm tt", culture);
    }
}
