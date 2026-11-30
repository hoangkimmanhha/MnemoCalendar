using System.DirectoryServices.ActiveDirectory;
using System.Windows;
using System.Windows.Controls;

namespace MnemoCalendar.Views.UserControls
{
    public partial class SearchBar : UserControl
    {
        public SearchBar()
        {
            InitializeComponent();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBarInput.Focus();
        }
    }
}
