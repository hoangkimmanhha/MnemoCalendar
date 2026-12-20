using CommunityToolkit.Mvvm.ComponentModel;

namespace MnemoCalendar.Models;

public partial class ReminderOption : ObservableObject
{
    public int Minutes { get; set; }
    public string ResourceKey { get; set; } = string.Empty;

    [ObservableProperty]
    private string _label = string.Empty;
}
