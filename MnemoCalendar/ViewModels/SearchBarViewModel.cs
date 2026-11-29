using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Models;
using MnemoCalendar.Services;

namespace MnemoCalendar.ViewModels;

/// <summary>
/// Search engine only use for searching events and tags.
/// </summary>
public partial class SearchBarViewModel : ObservableObject
{
    [ObservableProperty]
    private string _searchText = string.Empty;
}