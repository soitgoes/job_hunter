using JobHunter.Core.Models;

namespace JobHunter.Converters;

public class DirectionToIndexConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is CommunicationDirection d)
            return d == CommunicationDirection.Outbound ? 0 : 1;
        return 0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is int i)
            return i == 0 ? CommunicationDirection.Outbound : CommunicationDirection.Inbound;
        return CommunicationDirection.Outbound;
    }
}
