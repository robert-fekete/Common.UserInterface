using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.Utils
{
    /// <summary>
    /// Helps put focus on a UI Element using bindings
    /// </summary>
    public static class FocusBehavior
    {
        public static bool GetIsFocused(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsFocusedProperty);
        }

        public static void SetIsFocused(DependencyObject obj, bool value)
        {
            obj.SetValue(IsFocusedProperty, value);
        }

        public static readonly DependencyProperty IsFocusedProperty =
            DependencyProperty.RegisterAttached("IsFocused", typeof(bool), typeof(FocusBehavior), new UIPropertyMetadata(false, OnIsFocusedPropertyChanged));

        private static void OnIsFocusedPropertyChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if(!(d is UIElement element))
            {
                return;
            }

            if ((bool)e.NewValue)
            {
                element.Focus();
                Keyboard.Focus(element);
            }
        }
    }
}