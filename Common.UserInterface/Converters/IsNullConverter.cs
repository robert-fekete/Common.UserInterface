using System;
using System.Globalization;
using System.Windows.Data;

namespace Common.UserInterface.Converters
{
    public class IsNullConverter : IValueConverter
    {
        public bool Inverted { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is null)
            {
                if (Inverted)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                if (Inverted)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
