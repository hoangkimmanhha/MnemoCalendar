using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Services;

namespace MnemoCalendar.ViewModels.Settings;

public partial class AboutViewModel : ObservableObject
{
    public string AppName => "Mnemo Calendar";
    public string AppVersion => "1.0.0";
    public string CourseInfo => "IT008 — Visual Programming (Lập trình trực quan)";
    public string LicenseInfo => "MIT License";
    public string DotNetVersion => RuntimeInformation.FrameworkDescription;
    public string OsDescription => RuntimeInformation.OSDescription;
    public string SettingsFilePath { get; }

    public ObservableCollection<string> TechStackItems { get; } = new()
    {
        "WPF (.NET 10)",
        "MVVM Architecture",
        "Data Binding & Commands",
        "ControlTemplate & DataTemplate",
        "DynamicResource Themes",
        "2D Graphics & Storyboard",
        "Task.Run Multithreading",
        "Microsoft.Data.Sqlite",
        "CommunityToolkit.Mvvm",
        "WPF-UI"
    };

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public AboutViewModel(string settingsFilePath)
    {
        SettingsFilePath = settingsFilePath;
    }

    [RelayCommand]
    private void CopySystemInfo()
    {
        string summary =
            $"{AppName} v{AppVersion}\n" +
            $"Course: {CourseInfo}\n" +
            $"Runtime: {DotNetVersion}\n" +
            $"OS: {OsDescription}\n" +
            $"Settings: {SettingsFilePath}";

        try
        {
            Clipboard.SetText(summary);
            StatusMessage = LanguageService.GetString("Str_Status_CopiedInfo", "System information copied to clipboard.");
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format(
                LanguageService.GetString("Str_Status_CopyError", "Unable to copy: {0}"),
                ex.Message);
        }
    }
}
