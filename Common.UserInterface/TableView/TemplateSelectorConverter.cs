using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace Common.UserInterface.TableView
{
    public class TemplateSelectorConverter : IValueConverter
    {
        public ControlTemplate? ScrollingTemplate { get; set; }
        public ControlTemplate? NonScrollingTemplate { get; set; }

        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool scrolling)
            {
                if (scrolling)
                {
                    return ScrollingTemplate;
                }
                else
                {
                    return NonScrollingTemplate;
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
