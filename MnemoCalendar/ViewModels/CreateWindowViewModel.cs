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
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEventSelected))]
    [NotifyPropertyChangedFor(nameof(IsReminderSelected))]
    [NotifyPropertyChangedFor(nameof(IsTagSelected))]
    private ObservableObject _currentSectionViewModel = null!;
    public bool IsEventSelected => CurrentSectionViewModel == _createEventVM;
    public bool IsReminderSelected => CurrentSectionViewModel == _createReminderVM;
    public bool IsTagSelected => CurrentSectionViewModel == _createTagVM;
    private readonly CreateEventViewModel _createEventVM;
    private readonly CreateEventViewModel _createReminderVM;
    private readonly CreateTagViewModel _createTagVM;
    
    [ObservableProperty]
    private string _title = string.Empty;
    private Action RequestClose { get; set; }
    public bool IsEditMode { get; }
    public bool CanSwitchSection => !IsEditMode;
    public CreateWindowViewModel(Action closeAction,
        DateOnly? initialDate = null,
        string initialSection = "Event",
        CalendarEvent? existingEvent = null)
    {
        RequestClose = closeAction;
        IsEditMode = existingEvent is not null;

        if (existingEvent is not null)
        {
            bool isReminder = existingEvent.EndAt is null;
            Title = existingEvent.Title;

            _createEventVM = new CreateEventViewModel(
                isReminder: false,
                existingEvent: isReminder ? null : existingEvent);
            _createReminderVM = new CreateEventViewModel(
                isReminder: true,
                existingEvent: isReminder ? existingEvent : null);
            _createTagVM = new CreateTagViewModel();

            Navigate(initialSection);
        }
        else
        {
            DateTime? startAt = initialDate.HasValue
                ? initialDate.Value.ToDateTime(new TimeOnly(9, 0))
                : null;

            _createEventVM = new CreateEventViewModel(isReminder: false, initialStartAt: startAt);
            _createReminderVM = new CreateEventViewModel(isReminder: true, initialStartAt: startAt);
            _createTagVM = new CreateTagViewModel();

            Navigate(initialSection);
        }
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
