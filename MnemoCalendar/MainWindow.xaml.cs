using MnemoCalendar.Models;
using MnemoCalendar.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace MnemoCalendar
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void DayCell_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { ContextMenu: { } menu } cell)
                return;

            menu.PlacementTarget = cell;
            menu.Placement = cell.IsMouseOver ? PlacementMode.MousePoint : PlacementMode.Bottom;
            menu.IsOpen = true;
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { ContextMenu: { } menu } createBtn)
                return;

            menu.PlacementTarget = createBtn;
            menu.Placement = createBtn.IsMouseOver ? PlacementMode.MousePoint : PlacementMode.Bottom;
            menu.IsOpen = true;
        }
        private void ResultListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ResultListBox.SelectedItem is not CalendarEvent selectedEvent)
                return;

            ResultListBox.SelectedItem = null;

            if (DataContext is MainViewModel viewModel)
            {
                viewModel.OpenSearchResult(selectedEvent);
            }
        }
    }
}
