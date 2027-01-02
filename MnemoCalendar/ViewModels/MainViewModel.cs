using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Helpers;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.UserControls;
using MnemoCalendar.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using Windows.Media.Core;

namespace MnemoCalendar.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const int WeeksInGrid = 6;

    private readonly CalendarService _calendarService = new();
    public SearchBarViewModel SearchBarVM { get; } = new();
    public ObservableCollection<CalendarEvent> SearchResults { get; } = new();
    public Action<DateOnly>? NavigateToDayRequested { get; set; }

    public ObservableCollection<TagFilterItem> AvailableTags { get; } = new();

    [ObservableProperty]
    public string _mascotPath = string.Empty;

    [ObservableProperty]
    private ObservableCollection<CalendarDay> _daysInMonth = new();

    [ObservableProperty]
    private DateOnly _currentMonth;

    public DayViewModel DayVM { get; } = new();

    private bool _isDayView;
    public bool IsDayView
    {
        get => _isDayView;
        set
        {
            if (value == _isDayView)
                return;

            if (value)
                ShowDay(DefaultDayInCurrentMonth());
            else
                ShowMonth(DayVM.SelectedDate);
        }
    }

    public MainViewModel()
    {
        SearchBarVM.PropertyChanged += OnSearchBarPropertyChanged;
        LoadTags();
        MascotPath = $"/Assets/Media/{ConfigReader.Parse("mascot")!}.gif";
        LoadMonth(DateOnly.FromDateTime(DateTime.Today));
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
            ev.StartAt = ev.StartAt.ToLocalTime();
            SearchResults.Add(ev);
        }
    }
    public void OpenSearchResult(CalendarEvent selectedEvent)
    {
        var fullEvent = _calendarService.GetEventWithTagsById(selectedEvent.Id) ?? selectedEvent;
        var targetDate = DateOnly.FromDateTime(fullEvent.StartAt.ToLocalTime().DateTime);

        NavigateToDayRequested?.Invoke(targetDate);

        var editWindow = new CreateWindow(existingEvent: fullEvent)
        {
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            WindowStyle = WindowStyle.None,
        };
        editWindow.ShowDialog();

        var latestEvent = _calendarService.GetEventWithTagsById(fullEvent.Id);
        var refreshDate = latestEvent is not null
            ? DateOnly.FromDateTime(latestEvent.StartAt.ToLocalTime().DateTime)
            : targetDate;

        NavigateToDayRequested?.Invoke(refreshDate);
        ExecuteSearch();
    }

    private void LoadMonth(DateOnly anyDayInMonth)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var firstDay = new DateOnly(anyDayInMonth.Year, anyDayInMonth.Month, 1);
        CurrentMonth = firstDay;
        int leadingDays = ((int)firstDay.DayOfWeek + 6) % 7;
        var gridStart = firstDay.AddDays(-leadingDays);

        var days = new ObservableCollection<CalendarDay>();
        for (int i = 0; i < WeeksInGrid * 7; i++)
        {
            var date = gridStart.AddDays(i);
            days.Add(new CalendarDay
            {
                Date = date,
                IsCurrentMonth = date.Month == firstDay.Month,
                IsToday = date == today
            });
        }
        DaysInMonth = days;
    }

    private void ShowDay(DateOnly date)
    {
        DayVM.LoadDay(date);
        SetProperty(ref _isDayView, true, nameof(IsDayView));
    }

    private void ShowMonth(DateOnly anyDayInMonth)
    {
        LoadMonth(anyDayInMonth);
        SetProperty(ref _isDayView, false, nameof(IsDayView));
    }

    private DateOnly DefaultDayInCurrentMonth()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        bool isCurrentMonth = today.Year == CurrentMonth.Year && today.Month == CurrentMonth.Month;
        return isCurrentMonth ? today : CurrentMonth;
    }

    [RelayCommand]
    void ShowPreviousPeriod()
    {
        if (IsDayView)
            DayVM.LoadDay(DayVM.SelectedDate.AddDays(-1));
        else
            LoadMonth(CurrentMonth.AddMonths(-1));
    }

    [RelayCommand]
    void ShowNextPeriod()
    {
        if (IsDayView)
            DayVM.LoadDay(DayVM.SelectedDate.AddDays(1));
        else
            LoadMonth(CurrentMonth.AddMonths(1));
    }

    [RelayCommand]
    void JumpToday()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (IsDayView)
            DayVM.LoadDay(today);
        else
            LoadMonth(today);
    }

    [RelayCommand]
    void CreateEvent(CalendarDay? day)
    {
        var createEventWindow = new CreateWindow(day?.Date, "Event")
        {
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            WindowStyle = WindowStyle.None,
        };
        createEventWindow.ShowDialog();
    }

    [RelayCommand]
    void CreateReminder(CalendarDay? day)
    {
        var createEventWindow = new CreateWindow(day?.Date, "Reminder")
        {
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            WindowStyle = WindowStyle.None,
        };
        createEventWindow.ShowDialog();
    }

    [RelayCommand]
    void CreateTag()
    {
        var createWindow = new CreateWindow(null, "Tag")
        {
            Owner = Application.Current.MainWindow,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            WindowStyle = WindowStyle.None,
        };
        createWindow.ShowDialog();
    }

    [RelayCommand]
    void OpenDayView(CalendarDay day)
    {
        ShowDay(day.Date);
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
