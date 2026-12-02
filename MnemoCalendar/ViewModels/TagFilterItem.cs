using CommunityToolkit.Mvvm.ComponentModel;

namespace MnemoCalendar.ViewModels;

public partial class TagFilterItem : ObservableObject
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ColorHex { get; init; } = "#FFFFFF";

    private readonly Action _onSelectionChanged;

    [ObservableProperty]
    private bool _isSelected;

    public TagFilterItem(Action onSelectionChanged)
    {
        _onSelectionChanged = onSelectionChanged;
    }

    partial void OnIsSelectedChanged(bool value)
    {
        _onSelectionChanged.Invoke();
    }
}