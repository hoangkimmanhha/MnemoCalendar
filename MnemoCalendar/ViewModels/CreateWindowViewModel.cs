using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Repositories;
using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.Create;
using System.Diagnostics.Tracing;
using System.Windows;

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
    private Action RequestClose { get; set; }

    public CreateWindowViewModel(Action closeAction)
    {
        _createEventVM = new CreateEventViewModel();
        _createReminderVM = new CreateEventViewModel(isReminder: true);
        _createTagVM = new CreateTagViewModel();

        CurrentSectionViewModel = _createEventVM;
        RequestClose = closeAction;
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
        if (!string.IsNullOrEmpty(CheckCondition())) {
            MessageBox.Show(CheckCondition(), "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }
        if (CurrentSectionViewModel is CreateEventViewModel eventVm)
        {
            CalendarEvent calendarEvent = eventVm.BuildEvent();
            calendarEvent.Title = Title;

            var service = new CalendarService();
            service.CreateEventTag(calendarEvent);
            NotificationService.ShowToast("Created sucessfuly!", $"Created {(eventVm.IsReminder?"reminder":"event")}: {Title}");
        }
        else if (CurrentSectionViewModel is CreateTagViewModel tagVm)
        {
            Tag tag = tagVm.BuildTag();
            tag.Name = Title;
            var tagRepository = new SqliteTagRepository();
            tagRepository.CreateTag(tag);
            NotificationService.ShowToast("Created sucessfuly!", $"Created tag: {Title}");
        }
        RequestClose.Invoke();
    }

    private string CheckCondition()
    {
        if (string.IsNullOrEmpty(Title)) return "Please input event title!";
        if (CurrentSectionViewModel is CreateEventViewModel eventVm)
        {
            if (eventVm.EndAt is null && !eventVm.IsReminder) return "Please input event end time!";
            if (eventVm.StartAt >= eventVm.EndAt) return "Event start time cannot later than end time!";
        }
        return string.Empty;
    }
}
