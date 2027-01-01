using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.Create;

namespace MnemoCalendar.ViewModels;

public partial class CreateWindowViewModel : ObservableObject
{
    private readonly CreateEventViewModel _createEventVM;
    private readonly CreateEventViewModel _createReminderVM;
    private readonly CreateTagViewModel _createTagVM;
    [ObservableProperty]
    private ObservableObject _currentSectionViewModel;
    [ObservableProperty]
    private string _title = string.Empty;

    public CreateWindowViewModel()
    {
        _createEventVM = new CreateEventViewModel();
        _createReminderVM = new CreateEventViewModel(isReminder: true);
        _createTagVM = new CreateTagViewModel();

        CurrentSectionViewModel = _createEventVM;
    }

    [RelayCommand]
    public void Navigate(string section)
    {
        CurrentSectionViewModel = section switch
        {
            "Event" => _createEventVM,
            "Reminder" => _createReminderVM,
            "Tag" => _createTagVM,
            _ => _createEventVM
        };
    }

    [RelayCommand]
    public void SaveButton()
    {
        if (CurrentSectionViewModel is CreateEventViewModel eventVm)
        {
            CalendarEvent calendarEvent = eventVm.BuildEvent();
            calendarEvent.Title = Title;

            var service = new CalendarService();
            service.CreateEventTag(calendarEvent);
        }
        else if (CurrentSectionViewModel is CreateTagViewModel tagVm)
        {
            ///
        }
    }
}
