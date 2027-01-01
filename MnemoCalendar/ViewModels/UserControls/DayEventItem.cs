using MnemoCalendar.Models;

namespace MnemoCalendar.ViewModels.UserControls;

public class DayEventItem
{
    public CalendarEvent Event { get; set; } = new();
    public double Top { get; set; }
    public double Height { get; set; }
    public int Column { get; set; }
    public int ColumnCount { get; set; } = 1;
    public string ColorHex { get; set; } = string.Empty;
    public string TimeText { get; set; } = string.Empty;
}
