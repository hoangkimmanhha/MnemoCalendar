using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Models;
using System.Collections.ObjectModel;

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

    public ObservableCollection<Tag> SelectedTags { get; set; } = new ObservableCollection<Tag>();
    public List<Tag> AvailableTags { get; }

    public CreateEventViewModel(bool isReminder = false)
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
    }
    public CalendarEvent BuildEvent()
    {
        return new CalendarEvent
        {
            // Id = 0,
            // Title = string.Empty,
        };
    }
}
