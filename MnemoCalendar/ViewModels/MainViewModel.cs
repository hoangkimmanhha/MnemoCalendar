using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Services;
using MnemoCalendar.Views;
using System.Collections.ObjectModel; // Thêm để dùng ObservableCollection cập nhật UI tự động
using System.ComponentModel; // Thêm để dùng PropertyChangedEventArgs
using System.Windows;

namespace MnemoCalendar.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly CalendarService _calendarService = new();
    public SearchBarViewModel SearchBarVM { get; } = new();

    public ObservableCollection<string> SearchResults { get; } = new();

    public MainViewModel()
    {
        SearchBarVM.PropertyChanged += OnSearchBarPropertyChanged;
    }

    private void OnSearchBarPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SearchBarViewModel.SearchText))
        {
            ExecuteSearch();
        }
    }

    private void ExecuteSearch()
    {
        string keyword = SearchBarVM.SearchText;

        SearchResults.Clear();
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return;
        }

        var events = _calendarService.SearchEventWithTags(keyword, null);

        if (events is null) return;

        foreach (var ev in events)
        {
            SearchResults.Add($"[{ev.Id}] {ev.Title}");
        }
    }

    [RelayCommand]
    void ShowSettingsWindow()
    {
        var settingsWindow = new SettingsWindow
        {
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        settingsWindow.ShowDialog();
    }
}