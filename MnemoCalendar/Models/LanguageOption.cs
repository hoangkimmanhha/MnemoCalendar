using CommunityToolkit.Mvvm.ComponentModel;

namespace MnemoCalendar.Models;

public partial class LanguageOption : ObservableObject
{
    public string Code { get; set; } = "en-US";
    public string DisplayName { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;
    public string RegionLabel { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;
}
