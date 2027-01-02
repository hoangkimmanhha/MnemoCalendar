using CommunityToolkit.Mvvm.ComponentModel;
using MnemoCalendar.Helpers;
using MnemoCalendar.Models;
using MnemoCalendar.Services;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Threading;

namespace MnemoCalendar.ViewModels.UserControls;

public partial class DayViewModel : ObservableObject
{
    public const double HourHeight = 60;
    private const double MinEventHeight = 22;
    private const double DayHeight = 24 * HourHeight;

    private readonly CalendarService _calendarService = new();
    private readonly DispatcherTimer _timer;

    public IReadOnlyList<string> HourLabels { get; } =
        Enumerable.Range(0, 24).Select(hour => $"{hour:00}:00").ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsToday))]
    [NotifyPropertyChangedFor(nameof(IsSunday))]
    private DateOnly _selectedDate = DateOnly.FromDateTime(DateTime.Today);

    [ObservableProperty]
    private ObservableCollection<DayEventItem> _events = new();

    [ObservableProperty]
    private double _nowTop;

    public bool IsToday => SelectedDate == DateOnly.FromDateTime(DateTime.Today);
    public bool IsSunday => SelectedDate.DayOfWeek == DayOfWeek.Sunday;

    public DayViewModel()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        _timer.Tick += (_, _) => UpdateNow();
        _timer.Start();
        UpdateNow();
    }

    public void LoadDay(DateOnly date)
    {
        SelectedDate = date;
        var dayStart = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue));
        var nextDayStart = new DateTimeOffset(date.AddDays(1).ToDateTime(TimeOnly.MinValue));
        var events = _calendarService.GetEventsInRange(dayStart, nextDayStart) ?? new List<CalendarEvent>();

        Events = new ObservableCollection<DayEventItem>(BuildItems(date, events));
        UpdateNow();
    }

    public static List<DayEventItem> BuildItems(DateOnly date, IEnumerable<CalendarEvent> events)
    {
        var dayStart = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue));
        string defaultColor = ColorHelper.ColorHexCode(ConfigReader.Parse("default.tag.color")) ?? "#6495ED";

        var items = new List<DayEventItem>();
        foreach (var calendarEvent in events)
        {
            double startMinute = Math.Clamp((calendarEvent.StartAt - dayStart).TotalMinutes, 0, 24 * 60);
            double endMinute = calendarEvent.EndAt is DateTimeOffset endAt
                ? Math.Clamp((endAt - dayStart).TotalMinutes, 0, 24 * 60)
                : startMinute;
            double height = Math.Max((endMinute - startMinute) * HourHeight / 60, MinEventHeight);

            string colorHex = calendarEvent.Tags
                .Select(tag => ColorHelper.ColorHexCode(tag.ColorHex))
                .FirstOrDefault(hex => !string.IsNullOrWhiteSpace(hex))
                ?? defaultColor;

            string startText = FormatTime(calendarEvent.StartAt, date);
            string timeText = calendarEvent.EndAt is DateTimeOffset end
                ? $"{startText} – {FormatTime(end, date)}"
                : $"{startText} (Reminder)";

            items.Add(new DayEventItem
            {
                Event = calendarEvent,
                Top = Math.Min(startMinute * HourHeight / 60, DayHeight - height),
                Height = height,
                ColorHex = colorHex,
                TimeText = timeText
            });
        }

        items.Sort((a, b) => a.Top != b.Top ? a.Top.CompareTo(b.Top) : b.Height.CompareTo(a.Height));
        AssignColumns(items);
        return items;
    }

    private static void AssignColumns(List<DayEventItem> items)
    {
        var group = new List<DayEventItem>();
        var columnBottoms = new List<double>();
        double groupBottom = 0;

        void CloseGroup()
        {
            foreach (var item in group)
                item.ColumnCount = columnBottoms.Count;
            group.Clear();
            columnBottoms.Clear();
        }

        foreach (var item in items)
        {
            if (group.Count > 0 && item.Top >= groupBottom)
                CloseGroup();

            int column = columnBottoms.FindIndex(bottom => bottom <= item.Top);
            if (column < 0)
            {
                column = columnBottoms.Count;
                columnBottoms.Add(0);
            }
            columnBottoms[column] = item.Top + item.Height;
            item.Column = column;

            groupBottom = group.Count == 0 ? item.Top + item.Height : Math.Max(groupBottom, item.Top + item.Height);
            group.Add(item);
        }
        CloseGroup();
    }

    private static string FormatTime(DateTimeOffset time, DateOnly date)
    {
        var local = time.ToLocalTime();
        string format = DateOnly.FromDateTime(local.DateTime) == date ? "HH:mm" : "dd/MM HH:mm";
        return local.ToString(format, CultureInfo.InvariantCulture);
    }

    private void UpdateNow()
    {
        var now = DateTime.Now;
        NowTop = now.TimeOfDay.TotalMinutes * HourHeight / 60;
        OnPropertyChanged(nameof(IsToday));
    }
}
