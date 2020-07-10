using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Common.UserInterface.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public Visibility NullVisibility { get; set; }
        public Visibility NotNullVisibility { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var isNull = value is null;
            if (isNull)
            {
                return NullVisibility;
            }
            else
            {
                return NotNullVisibility;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

