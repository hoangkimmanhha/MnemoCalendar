using System.Globalization;
using System.Windows.Data;

namespace MnemoCalendar.Converters;

public class EventColumnConverter : IMultiValueConverter
{
    private const double ColumnGap = 2;

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 3
            || values[0] is not int column
            || values[1] is not int columnCount
            || values[2] is not double totalWidth
            || columnCount <= 0)
            return 0.0;

        double columnWidth = totalWidth / columnCount;
        return parameter as string == "Width"
            ? Math.Max(columnWidth - ColumnGap, 0)
            : column * columnWidth;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
