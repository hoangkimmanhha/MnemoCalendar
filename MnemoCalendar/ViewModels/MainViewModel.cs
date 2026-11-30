using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Helpers;
using MnemoCalendar.Services;
using MnemoCalendar.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace MnemoCalendar.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly CalendarService _calendarService = new();
    public SearchBarViewModel SearchBarVM { get; } = new();
    public ObservableCollection<string> SearchResults { get; } = new();

    public ObservableCollection<TagFilterItem> AvailableTags { get; } = new();

    [ObservableProperty]
    public string _mascotPath = string.Empty;

    public MainViewModel()
    {
        SearchBarVM.PropertyChanged += OnSearchBarPropertyChanged;
        LoadTags();
        MascotPath = $"/Assets/Media/{ConfigReader.Parse("mascot")!}.gif";
    }

    private void LoadTags()
    {
        AvailableTags.Clear();
        var tags = _calendarService.GetAllTags();
        if (tags is null) return;

        foreach (var tag in tags)
        {
            AvailableTags.Add(new TagFilterItem(ExecuteSearch)
            {
                Id = tag.Id,
                Name = tag.Name,
                ColorHex = tag.ColorHex!
            });
        }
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
        string keyword = SearchBarVM.SearchText ?? string.Empty;

        var selectedTagNames = AvailableTags
            .Where(t => t.IsSelected)
            .Select(t => t.Name)
            .ToList();

        SearchResults.Clear();

        if (string.IsNullOrWhiteSpace(keyword) && selectedTagNames.Count == 0)
        {
            return;
        }

        var events = _calendarService.SearchEventWithTags(
            keyword,
            selectedTagNames.Count > 0 ? selectedTagNames : null);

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
