using System.Windows;
using System.Windows.Controls;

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
    }
}
