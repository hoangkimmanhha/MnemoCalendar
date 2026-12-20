using CommunityToolkit.Mvvm.ComponentModel;

namespace MnemoCalendar.Models;

public partial class WeekStartOption : ObservableObject
{
    public string Value { get; set; } = "Monday";
    public string ResourceKey { get; set; } = string.Empty;

    [ObservableProperty]
    private string _label = string.Empty;
}
