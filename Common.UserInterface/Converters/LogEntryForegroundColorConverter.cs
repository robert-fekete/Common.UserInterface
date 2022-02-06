using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Common.UserInterface.Converters
{
    internal class LogEntryForegroundColorConverter : IValueConverter
    {
        public Brush? DebugBrush { get; set; }
        public Brush? InfoBrush { get; set; }
        public Brush? WarningBrush { get; set; }
        public Brush? ErrorBrush { get; set; }

        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string entry)
            {
                return DependencyProperty.UnsetValue;
            }

            if (entry.Contains("Debug"))
            {
                return DebugBrush;
            }
            else if (entry.Contains("Warning"))
            {
                return WarningBrush;
            }
            else if (entry.Contains("Error"))
            {
                return ErrorBrush;
            }
            else
            {
                return InfoBrush;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
