using MnemoCalendar.ViewModels;
using System.Windows;

namespace MnemoCalendar.Views;

public partial class CreateWindow : Window
{
    public CreateWindow()
    {
        InitializeComponent();
        DataContext = new CreateWindowViewModel(this.Close);
    }
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
