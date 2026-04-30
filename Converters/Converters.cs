using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DziennikSzkolny.Converters
{
    public class StringToVisibilityConverter : IValueConverter
    {
        public static StringToVisibilityConverter Instance { get; } = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => string.IsNullOrEmpty(value as string) ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public static BoolToVisibilityConverter Instance { get; } = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public static InverseBoolToVisibilityConverter Instance { get; } = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class BoolToErrorColorConverter : IValueConverter
    {
        public static BoolToErrorColorConverter Instance { get; } = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true
                ? System.Windows.Media.Brushes.Red
                : System.Windows.Media.Brushes.Green;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class DoubleRoundConverter : IValueConverter
    {
        public static DoubleRoundConverter Instance { get; } = new();
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is double d ? Math.Round(d, 2).ToString("F2") : "0.00";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}
