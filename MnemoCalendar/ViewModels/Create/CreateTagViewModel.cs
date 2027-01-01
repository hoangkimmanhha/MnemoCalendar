using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Models;
using MnemoCalendar.Helpers;

namespace MnemoCalendar.ViewModels.Create;

public partial class CreateTagViewModel : ObservableObject
{
    public record ColorOption(string Name, string? Hex, bool IsCustom = false);
    public List<ColorOption> DefaultColors { get; } =
        ConfigReader.ParseDictionary("default.colors")
        .Select(kvp => new ColorOption(kvp.Key, kvp.Value))
        .Append(new ColorOption("Custom...", null, IsCustom: true))
        .ToList();

    [ObservableProperty]
    private ColorOption? _selectedColorOption;

    [ObservableProperty]
    private System.Windows.Media.Color _customColor = System.Windows.Media.Colors.CornflowerBlue;

    public string? SelectedColorHex =>
 
        SelectedColorOption?.IsCustom == true
            ? $"#{CustomColor.R:X2}{CustomColor.G:X2}{CustomColor.B:X2}"
            : SelectedColorOption?.Hex;

    public CreateTagViewModel()
    {
        SelectedColorOption = DefaultColors[0];
    }
    public Tag BuildTag()
    {
        return new Tag
        {
            Id = 0,
            Name = string.Empty, // Title will be filled in CreateWindowViewModel.cs
            NameAscii = string.Empty,
            ColorHex = SelectedColorHex,
        };
    }
}
