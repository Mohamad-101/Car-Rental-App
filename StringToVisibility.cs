using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CarRentalApp // Replace with your project's namespace
{
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Show placeholder if the text is empty
            return string.IsNullOrEmpty(value?.ToString()) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

/*public class prog
{
    public static void Main(string[] args)
    {

    }
}*/