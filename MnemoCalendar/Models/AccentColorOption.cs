using CommunityToolkit.Mvvm.ComponentModel;

namespace MnemoCalendar.Models;

public partial class AccentColorOption : ObservableObject
{
    public string Name { get; set; } = string.Empty;
    public string Hex { get; set; } = "#67B0EB";

    [ObservableProperty]
    private bool _isSelected;
}
