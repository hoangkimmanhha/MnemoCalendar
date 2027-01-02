using MnemoCalendar.Models;
using MnemoCalendar.ViewModels;
using System.Windows;

namespace MnemoCalendar.Views;

public partial class CreateWindow : Window
{
    public CreateWindow(DateOnly? initialDate = null,
        string initialSection = "Event",
        CalendarEvent? existingEvent = null)
    {
        InitializeComponent();
        DataContext = new CreateWindowViewModel(Close, initialDate, initialSection, existingEvent);
    }
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
