using campusasset.Models;
using System.Globalization;

namespace campusasset.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ReportStatus status)
            {
                return status switch
                {
                    ReportStatus.Pending => Color.FromArgb("#FF6600"), // Orange
                    ReportStatus.InProgress => Color.FromArgb("#FFA500"), // Yellow/Orange
                    ReportStatus.Completed => Color.FromArgb("#00C853"), // Green
                    _ => Color.FromArgb("#9E9E9E") // Gray
                };
            }
            return Color.FromArgb("#9E9E9E");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StatusToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ReportStatus status)
            {
                return status switch
                {
                    ReportStatus.Pending => "pending",
                    ReportStatus.InProgress => "in-progress",
                    ReportStatus.Completed => "completed",
                    _ => "unknown"
                };
            }
            return "unknown";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StringNotEmptyConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is string str && !string.IsNullOrWhiteSpace(str);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
