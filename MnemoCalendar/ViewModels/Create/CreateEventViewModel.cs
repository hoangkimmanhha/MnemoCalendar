using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Models;

namespace MnemoCalendar.ViewModels.Create;

public partial class CreateEventViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isReminder;

    public CreateEventViewModel(bool isReminder = false)
    {
        IsReminder = isReminder;
    }
    public CalendarEvent BuildEvent()
    {
        return new CalendarEvent
        {
            Id = 0,
            Title = string.Empty,
        };
    }
}
