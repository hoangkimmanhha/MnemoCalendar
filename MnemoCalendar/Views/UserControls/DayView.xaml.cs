using MnemoCalendar.ViewModels.UserControls;
using System.Windows;
using System.Windows.Controls;

namespace MnemoCalendar.Views.UserControls
{
    public partial class DayView : UserControl
    {
        private const double DefaultScrollHour = 7;

        public DayView()
        {
            InitializeComponent();
        }

        private void DayView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is not true || DataContext is not DayViewModel viewModel)
                return;

            double offset = viewModel.IsToday
                ? viewModel.NowTop - DayViewModel.HourHeight
                : DefaultScrollHour * DayViewModel.HourHeight;
            TimelineScrollViewer.ScrollToVerticalOffset(Math.Max(offset, 0));
        }
    }
}
