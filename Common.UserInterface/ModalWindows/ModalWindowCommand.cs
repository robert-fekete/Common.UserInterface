using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    public class ModalWindowCommand : Freezable, ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public DataTemplate DataTemplate
        {
            get { return (DataTemplate)GetValue(DataTemplateProperty); }
            set { SetValue(DataTemplateProperty, value); }
        }

        public IValueConverter Converter
        {
            get { return (IValueConverter)GetValue(ConverterProperty); }
            set { SetValue(ConverterProperty, value); }
        }

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            if (Converter != null)
            {
                parameter = Converter.Convert(parameter, null, null, null);
            }
            var window = new GenericModalWindow(Title, parameter, DataTemplate);
            window.ShowDialog();
        }

        protected override Freezable CreateInstanceCore()
        {
            return new ModalWindowCommand();
        }

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title),
            typeof(string),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(string.Empty)
            );

        public static readonly DependencyProperty ConverterProperty = DependencyProperty.Register(
            nameof(Converter),
            typeof(IValueConverter),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty DataTemplateProperty = DependencyProperty.Register(
            nameof(DataTemplate),
            typeof(DataTemplate),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );
    }
}
