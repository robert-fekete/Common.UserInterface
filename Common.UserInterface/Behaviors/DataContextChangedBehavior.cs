using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.Behaviors
{
    public static class DataContextChangedBehavior
    {
        public static ICommand GetCommand(DependencyObject obj)
        {
            return (ICommand)obj.GetValue(CommandProperty);
        }

        public static void SetCommand(DependencyObject obj, ICommand value)
        {
            obj.SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(DataContextChangedBehavior), new PropertyMetadata(OnCommandChanged));

        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is ICommand command)
            {
                if (command?.CanExecute(e.NewValue) ?? false)
                {
                    command.Execute(e.NewValue);
                }
            }
        }
    }
}
