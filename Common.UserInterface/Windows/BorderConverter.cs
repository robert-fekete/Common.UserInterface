using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Common.UserInterface.Windows
{
    internal class BorderConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Thickness thickness)
            {
                return new Thickness(thickness.Left, 0.0, thickness.Right, thickness.Bottom);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
