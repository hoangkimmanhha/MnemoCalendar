using MnemoCalendar.ViewModels;
using System.Windows;

namespace MnemoCalendar.Views;

public partial class CreateWindow : Window
{
    public CreateWindow(DateOnly? initialDate = null, string initialSection = "Event")
    {
        InitializeComponent();
        DataContext = new CreateWindowViewModel(this.Close, initialDate, initialSection);
    }
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
