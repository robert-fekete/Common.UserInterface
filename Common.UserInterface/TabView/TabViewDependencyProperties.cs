using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Common.UserInterface.TabView
{
    public class TabViewDependencyProperties
    {
        [Obsolete("It should work even without the template selector, just load the templates into the same .xaml where the tab view is defined")]
        #region Content Template Selector
        public static readonly DependencyProperty ContentTemplateSelectorProperty =
                    DependencyProperty.RegisterAttached("ContentTemplateSelector", typeof(DataTemplateSelector),
                    typeof(TabViewDependencyProperties), new PropertyMetadata(null));

        public static DataTemplateSelector GetContentTemplateSelector(DependencyObject obj)
        {
            return (DataTemplateSelector)obj.GetValue(ContentTemplateSelectorProperty);
        }

        public static void SetContentTemplateSelector(DependencyObject obj, DataTemplateSelector value)
        {
            obj.SetValue(ContentTemplateSelectorProperty, value);
        }
        #endregion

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
        
        //#region Tab Background Color
        //public static readonly DependencyProperty HeaderBackgroundColorProperty =
        //            DependencyProperty.RegisterAttached("HeaderBackgroundColor", typeof(Brush),
        //            typeof(TabViewDependencyProperties), new PropertyMetadata(null));

        //public static Brush GetHeaderBackgroundColor(DependencyObject obj)
        //{
        //    return (Brush)obj.GetValue(HeaderBackgroundColorProperty);
        //}

        //public static void SetHeaderBackgroundColor(DependencyObject obj, Brush value)
        //{
        //    obj.SetValue(HeaderBackgroundColorProperty, value);
        //}
        //#endregion

        //#region Foreground Color
        //public static readonly DependencyProperty ForegroundColorProperty =
        //            DependencyProperty.RegisterAttached("ForegroundColor", typeof(Brush),
        //            typeof(TabViewDependencyProperties), new PropertyMetadata(null));

        //public static Brush GetForegroundColor(DependencyObject obj)
        //{
        //    return (Brush)obj.GetValue(ForegroundColorProperty);
        //}

        //public static void SetForegroundColor(DependencyObject obj, Brush value)
        //{
        //    obj.SetValue(ForegroundColorProperty, value);
        //}
        //#endregion

        //#region Hover Foreground Color
        //public static readonly DependencyProperty HoverForegroundColorProperty =
        //            DependencyProperty.RegisterAttached("HoverForegroundColor", typeof(Brush),
        //            typeof(TabViewDependencyProperties), new PropertyMetadata(null));

        //public static Brush GetHoverForegroundColor(DependencyObject obj)
        //{
        //    return (Brush)obj.GetValue(HoverForegroundColorProperty);
        //}

        //public static void SetHoverForegroundColor(DependencyObject obj, Brush value)
        //{
        //    obj.SetValue(HoverForegroundColorProperty, value);
        //}
        //#endregion
    }
}
