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
    }
}
