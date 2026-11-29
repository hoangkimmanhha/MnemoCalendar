using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using Windows.ApplicationModel.VoiceCommands;

namespace MnemoCalendar.ViewModels;

/// <summary>
/// Search engine only use for searching events and tags.
/// </summary>
public partial class SearchBarViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearCommand))]
    private string _searchText = string.Empty;

    [RelayCommand(CanExecute = nameof(IsNotEmpty))]
    private void Clear()
    {
        SearchText = string.Empty;
    }

    private bool IsNotEmpty()
    {
        return !string.IsNullOrWhiteSpace(SearchText);
    }
}