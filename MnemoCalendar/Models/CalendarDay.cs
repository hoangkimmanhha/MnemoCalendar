namespace MnemoCalendar.Models;

public class CalendarDay
{
    public DateOnly Date { get; set; }
    public bool IsCurrentMonth { get; set; }
    public bool IsToday { get; set; }
    public int DayNumber => Date.Day;
    public bool IsSunday => Date.DayOfWeek == DayOfWeek.Sunday;
}
