using MnemoCalendar.Services;
using MnemoCalendar.ViewModels.UserControls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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
        private void EventItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: DayEventItem item })
                return;

            e.Handled = true;

            var fullEvent = new CalendarService().GetEventWithTagsById(item.Event.Id) ?? item.Event;

            var editWindow = new CreateWindow(existingEvent: fullEvent)
            {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                WindowStyle = WindowStyle.None,
            };
            editWindow.ShowDialog();

            if (DataContext is DayViewModel viewModel)
            {
                viewModel.LoadDay(viewModel.SelectedDate);
            }
        }
    }
}
