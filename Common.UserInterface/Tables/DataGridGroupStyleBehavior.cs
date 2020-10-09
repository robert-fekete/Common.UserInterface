using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Common.UserInterface.Tables
{
    public static class DataGridAttachedBehaviors
    {
        public static GroupStyle GetGroupStyle(DependencyObject obj)
        {
            return (GroupStyle)obj.GetValue(GroupStyleProperty);
        }

        public static void SetGroupStyle(DependencyObject obj, GroupStyle value)
        {
            obj.SetValue(GroupStyleProperty, value);
        }

        public static readonly DependencyProperty GroupStyleProperty =
            DependencyProperty.RegisterAttached(nameof(GroupStyle), typeof(GroupStyle), typeof(DataGridAttachedBehaviors), new UIPropertyMetadata(null, GroupStyleChanged));


        public static void GroupStyleChanged(object sender, DependencyPropertyChangedEventArgs args)
        {
            var datagrid = sender as DataGrid;

            if (datagrid == null) return;

            var groupStyle = args.OldValue as GroupStyle;
            if (groupStyle != null)
                datagrid.GroupStyle.Remove(groupStyle);

            groupStyle = args.NewValue as GroupStyle;
            if (groupStyle != null)
                datagrid.GroupStyle.Add(groupStyle);
        }

        public static DataTemplate GetHeaderTemplate(DependencyObject obj)
        {
            return (DataTemplate)obj.GetValue(HeaderTemplateProperty);
        }

        public static void SetHeaderTemplate(DependencyObject obj, DataTemplate value)
        {
            obj.SetValue(HeaderTemplateProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.RegisterAttached("HeaderTemplate", typeof(DataTemplate), typeof(DataGridAttachedBehaviors), new UIPropertyMetadata(null));

        public static bool GetDisableScrolling(DependencyObject obj)
        {
            return (bool)obj.GetValue(DisableScrollingProperty);
        }

        public static void SetDisableScrolling(DependencyObject obj, bool value)
        {
            obj.SetValue(DisableScrollingProperty, value);
        }

        public static readonly DependencyProperty DisableScrollingProperty =
            DependencyProperty.RegisterAttached("DisableScrolling", typeof(bool), typeof(DataGridAttachedBehaviors), new UIPropertyMetadata(false, OnDisableScrolling));

        private static void OnDisableScrolling(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is FrameworkElement element))
            {
                return;
            }

            if (!(e.NewValue is bool disableScrolling))
            {
                return;
            }

            if (disableScrolling)
            {
                element.PreviewMouseWheel += OnMouseWheel;
                element.Unloaded += UnsubscribeListeners;
            }
            else
            {
                element.PreviewMouseWheel -= OnMouseWheel;
            }
        }

        private static void UnsubscribeListeners(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                element.Unloaded -= UnsubscribeListeners;
                element.PreviewMouseWheel -= OnMouseWheel;
            }
        }

        private static void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;
            var scrollViewer = FindAncestor<ScrollViewer>((DependencyObject)sender);
            if (scrollViewer is null)
            {
                return;
            }

            var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = UIElement.MouseWheelEvent,
                Source = e.Source
            };

            scrollViewer.RaiseEvent(eventArg);
        }

        public static T? FindAncestor<T>(DependencyObject dependencyObject)
            where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(dependencyObject);
            if (parent is null)
            {
                return null;
            }

            return parent is T result ? result : FindAncestor<T>(parent);
        }
    }
}
