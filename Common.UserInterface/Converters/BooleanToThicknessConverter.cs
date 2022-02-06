using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Common.UserInterface.Converters
{
    internal class BooleanToThicknessConverter : IValueConverter
    {
        public bool ShowMarginValue { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public double Right { get; set; }
        public double Bottom { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not bool isTrue)
            {
                return DependencyProperty.UnsetValue;
            }

            if (isTrue == ShowMarginValue)
            {
                return new Thickness(Left, Top, Right, Bottom);
            }
            else
            {
                return new Thickness(0);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
