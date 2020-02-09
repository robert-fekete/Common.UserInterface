using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Common.UserInterface.Menus
{
    public class MenuDependencyProperties
    {
        #region Content Template Selector
        public static readonly DependencyProperty ContentTemplateSelectorProperty =
                    DependencyProperty.RegisterAttached("ContentTemplateSelector", typeof(DataTemplateSelector),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static DataTemplateSelector GetContentTemplateSelector(DependencyObject obj)
        {
            return (DataTemplateSelector)obj.GetValue(ContentTemplateSelectorProperty);
        }

        public static void SetContentTemplateSelector(DependencyObject obj, DataTemplateSelector value)
        {
            obj.SetValue(ContentTemplateSelectorProperty, value);
        }
        #endregion

        #region Is Menu Nested
        public static readonly DependencyProperty IsMenuNestedProperty =
                    DependencyProperty.RegisterAttached("IsMenuNested", typeof(bool),
                    typeof(MenuDependencyProperties), new PropertyMetadata(false));

        public static bool GetIsMenuNested(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsMenuNestedProperty);
        }

        public static void SetIsMenuNested(DependencyObject obj, bool value)
        {
            obj.SetValue(IsMenuNestedProperty, value);
        }
        #endregion

        #region Content Background Color
        public static readonly DependencyProperty ContentBackgroundColorProperty =
                    DependencyProperty.RegisterAttached("ContentBackgroundColor", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetContentBackgroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(ContentBackgroundColorProperty);
        }

        public static void SetContentBackgroundColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(ContentBackgroundColorProperty, value);
        }
        #endregion
        
        #region Selected Item Highlight Color
        public static readonly DependencyProperty SelectedItemHighlightColorProperty =
                    DependencyProperty.RegisterAttached("SelectedItemHighlightColor", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetSelectedItemHighlightColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(SelectedItemHighlightColorProperty);
        }

        public static void SetSelectedItemHighlightColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(SelectedItemHighlightColorProperty, value);
        }
        #endregion

        #region Foreground Color
        public static readonly DependencyProperty ForegroundColorProperty =
                    DependencyProperty.RegisterAttached("ForegroundColor", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetForegroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(ForegroundColorProperty);
        }

        public static void SetForegroundColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(ForegroundColorProperty, value);
        }
        #endregion

        #region Hover Foreground Color
        public static readonly DependencyProperty HoverForegroundColorProperty =
                    DependencyProperty.RegisterAttached("HoverForegroundColor", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetHoverForegroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(HoverForegroundColorProperty);
        }

        public static void SetHoverForegroundColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(HoverForegroundColorProperty, value);
        }
        #endregion
    }
}
