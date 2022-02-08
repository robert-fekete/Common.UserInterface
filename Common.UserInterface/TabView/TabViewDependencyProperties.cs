using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Common.UserInterface.TabView
{
    public class TabViewDependencyProperties
    {
        #region Selected Tab Highlight Color
        public static readonly DependencyProperty SelectedHeaderBackgroundColorProperty =
                    DependencyProperty.RegisterAttached("SelectedHeaderBackgroundColor", typeof(Brush),
                    typeof(TabViewDependencyProperties), new PropertyMetadata(null));

        public static Brush GetSelectedHeaderBackgroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(SelectedHeaderBackgroundColorProperty);
        }

        public static void SetSelectedHeaderBackgroundColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(SelectedHeaderBackgroundColorProperty, value);
        }
        #endregion
    }
}
