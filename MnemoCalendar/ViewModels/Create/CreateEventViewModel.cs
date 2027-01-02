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
    private readonly long _editingEventId;
    public CreateEventViewModel(bool isReminder = false,
        DateTime? initialStartAt = null,
        CalendarEvent? existingEvent = null)
    {
        IsReminder = isReminder;
        CanEditEndTime = !isReminder;
        ModeIcon = isReminder switch
        {
            false => "CalendarPlusOutline",
            _ => "BellPlusOutline"
        };

        var service = new Services.CalendarService();

        AvailableTags = service.GetAllTags()!;
        ReminderTimeTypesSamples = [ "Minutes", "Hours", "Days", "Weeks", "Months"];


        if (existingEvent is not null)
        {
            _editingEventId = existingEvent.Id;
            Description = existingEvent.Description ?? string.Empty;
            Location = existingEvent.Location ?? string.Empty;
            StartAt = existingEvent.StartAt.ToLocalTime().DateTime;
            EndAt = existingEvent.EndAt?.ToLocalTime().DateTime;


            var existingTagIds = (existingEvent.Tags ?? []).Select(t => t.Id).ToHashSet();
            foreach (var tag in AvailableTags.Where(t => existingTagIds.Contains(t.Id)))
            {
                SelectedTags.Add(tag);
            }

            (ReminderMinute, ReminderTimeType) = SplitReminderMinutes(existingEvent.ReminderMinute);
        }
        else
        {
            _editingEventId = 0;
            StartAt = initialStartAt ?? DateTime.Now;
            EndAt = isReminder ? null : StartAt.AddHours(1);
            ReminderTimeType = ReminderTimeTypesSamples[0];
            ReminderMinute = 10;
        }
    }
    private static (int Value, string Unit) SplitReminderMinutes(int? totalMinutes)
    {
        if (totalMinutes is not int minutes || minutes <= 0)
            return (0, "Minutes");

        const int day = 60 * 24;
        if (minutes % (day * 30) == 0) return (minutes / (day * 30), "Months");
        if (minutes % (day * 7) == 0) return (minutes / (day * 7), "Weeks");
        if (minutes % day == 0) return (minutes / day, "Days");
        if (minutes % 60 == 0) return (minutes / 60, "Hours");
        return (minutes, "Minutes");
    }
    /// <summary>
    /// Return a CalendarEvent object (reminder/event) without Title
    /// </summary>
    public CalendarEvent BuildEvent()
    {
        int reminderMinuteAfter = ReminderMinute * ReminderTimeType switch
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
            Id = _editingEventId,
            Title = string.Empty, // Title will be filled in CreateWindowViewModel.cs
            StartAt = new DateTimeOffset(DateTime.SpecifyKind(StartAt, DateTimeKind.Local)).ToUniversalTime(),
            EndAt = EndAt is DateTime end
                ? new DateTimeOffset(DateTime.SpecifyKind(end, DateTimeKind.Local)).ToUniversalTime()
                : null,
            Location = Location,
            Description = Description,
            Tags = SelectedTags.ToList(),
            ReminderMinute = reminderMinuteAfter
        };
    }
}
