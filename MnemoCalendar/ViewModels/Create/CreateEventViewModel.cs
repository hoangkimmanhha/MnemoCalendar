using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;

namespace MnemoCalendar.ViewModels.Create;

public partial class CreateEventViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isReminder;
    [ObservableProperty]
    private bool _canEditEndTime;
    [ObservableProperty]
    private string _modeIcon;
    [ObservableProperty]
    private string _description = string.Empty;
    [ObservableProperty]
    private string _location = string.Empty;
    [ObservableProperty]
    private DateTime _startAt = DateTime.Now;
    [ObservableProperty]
    private DateTime? _endAt = null;
    [ObservableProperty]
    private int _reminderMinute = 0;
    [ObservableProperty]
    private string _reminderTimeType = string.Empty;

    public ObservableCollection<Tag> SelectedTags { get; set; } = new ObservableCollection<Tag>();
    public List<Tag> AvailableTags { get; }
    public List<string> ReminderTimeTypesSamples { get; }

    public CreateEventViewModel(bool isReminder = false, DateTime? initialStartAt = null)
    {
        IsReminder = isReminder;
        CanEditEndTime = !isReminder;
        ModeIcon = isReminder switch
        {
            false => "CalendarPlusOutline",
            _ => "BellPlusOutline"
        };

        StartAt = initialStartAt ?? DateTime.Now;
        EndAt = isReminder ? null : StartAt.AddHours(1);

        var service = new Services.CalendarService();

        AvailableTags = service.GetAllTags()!;
        ReminderTimeTypesSamples = [ "Minutes", "Hours", "Days", "Weeks", "Months"];
        ReminderTimeType = ReminderTimeTypesSamples[0];
        ReminderMinute = 10;
    }
    /// <summary>
    /// Return a CalendarEvent object without Title
    /// </summary>
    public CalendarEvent BuildEvent()
    {
        int ReminderMinuteAfter = ReminderMinute * ReminderTimeType switch
        {
            "Minutes" => 1,
            "Hours" => 60,
            "Days" => 60 * 24,
            "Weeks" => 60 * 24 * 7,
            "Months" => 60 * 24 * 30,
            _ => 1
        }; 
        return new CalendarEvent
        {
            Id = 0,
            Title = string.Empty, // Title will be filled in CreateWindowViewModel.cs
            StartAt = DateTime.SpecifyKind(StartAt, DateTimeKind.Utc),
            EndAt = EndAt is DateTime end ? DateTime.SpecifyKind(end, DateTimeKind.Utc) : null,
            Location = Location,
            Description = Description,
            Tags = SelectedTags.ToList(),
            ReminderMinute = ReminderMinuteAfter
        };
    }
}
