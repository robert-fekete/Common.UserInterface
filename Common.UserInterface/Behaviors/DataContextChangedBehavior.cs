using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.Behaviors
{
    public class DataContextChangedBehavior : Behavior<FrameworkElement>
    {
        public ICommand? Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(DataContextChangedBehavior), new PropertyMetadata(OnCommandChanged));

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
