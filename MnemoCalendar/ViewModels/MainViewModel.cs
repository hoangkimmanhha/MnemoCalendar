using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Views;
using System.Collections.ObjectModel;
using System.Windows;

namespace MnemoCalendar.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<CalendarDay> _daysInMonth = new();

    [ObservableProperty]
    private DateOnly _currentMonth;

    public MainViewModel()
    {
        LoadMonth(DateOnly.FromDateTime(DateTime.Today));
    }

    private void LoadMonth(DateOnly anyDayInMonth)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var firstDay = new DateOnly(anyDayInMonth.Year, anyDayInMonth.Month, 1);
        CurrentMonth = firstDay;
        int leadingDays = ((int)firstDay.DayOfWeek + 6) % 7;
        int weeks = (leadingDays + DateTime.DaysInMonth(firstDay.Year, firstDay.Month) + 6) / 7;
        var gridStart = firstDay.AddDays(-leadingDays);

        var days = new ObservableCollection<CalendarDay>();
        for (int i = 0; i < weeks * 7; i++)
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

    [RelayCommand]
    void ShowPreviousMonth()
    {
        LoadMonth(CurrentMonth.AddMonths(-1));
    }

    [RelayCommand]
    void ShowNextMonth()
    {
        LoadMonth(CurrentMonth.AddMonths(1));
    }

    [RelayCommand]
    void JumpToday()
    {
        LoadMonth(DateOnly.FromDateTime(DateTime.Today));
    }

    [RelayCommand]
    void CreateEvent(CalendarDay day)
    {
        
    }

    [RelayCommand]
    void CreateReminder(CalendarDay day)
    {
        
    }

    [RelayCommand]
    void OpenDayView(CalendarDay day)
    {
        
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
