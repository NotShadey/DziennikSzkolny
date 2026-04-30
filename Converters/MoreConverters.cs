using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace DziennikSzkolny.Converters
{
    /// <summary>Converts a string value to Visibility by comparing to the Expected property.</summary>
    public class StringEqualsToVisibilityConverter : IValueConverter
    {
        public string Expected { get; set; } = string.Empty;

        public object Convert(object value, Type t, object p, CultureInfo c)
            => value?.ToString() == Expected ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>Same as above but named differently for XAML key disambiguation on Students.</summary>
    public class StudentVisConverter : IValueConverter
    {
        public string Expected { get; set; } = string.Empty;

        public object Convert(object value, Type t, object p, CultureInfo c)
            => value?.ToString() == Expected ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>Returns true when value is null (for IsEnabled bindings).</summary>
    public class NullToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c) => value == null;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}
