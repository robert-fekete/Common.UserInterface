using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Common.UserInterface.Converters
{
    public class IntegerVisibilityConverter : IValueConverter
    {
        public int Threshold { get; set; }
        public bool IsEquals { get; set; }
        public bool IsSmaller { get; set; }
        public bool IsLarger { get; set; }
        public Visibility TrueVisibility { get; set; }
        public Visibility FalseVisibility { get; set; }
        
        public object Convert(object input, Type targetType, object parameter, CultureInfo culture)
        {
            var value = input as int?;
            if (!value.HasValue)
            {
                return FalseVisibility;
            }

            var result = false;
            if (IsEquals)
            {
                result = value == Threshold;
            }
            else if (IsSmaller)
            {
                result |= value < Threshold;
            }
            else if (IsLarger)
            {
                result |= value > Threshold;
            }

            if (result)
            {
                return TrueVisibility;
            }
            else
            {
                return FalseVisibility;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
