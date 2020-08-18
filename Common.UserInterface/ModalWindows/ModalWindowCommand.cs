using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    public class ModalWindowCommand : Freezable, ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public IValueConverter Converter
        {
            get { return (IValueConverter)GetValue(ConverterProperty); }
            set { SetValue(ConverterProperty, value); }
        }

        public object Content
        {
            get { return GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }

        public DataTemplate ContentTemplate
        {
            get { return (DataTemplate)GetValue(ContentTemplateProperty); }
            set { SetValue(ContentTemplateProperty, value); }
        }

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public ButtonTypes ButtonType
        {
            get { return (ButtonTypes)GetValue(ButtonTypeProperty); }
            set { SetValue(ButtonTypeProperty, value); }
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            object content = Content;
            if (Converter != null)
            {
                content = Converter.Convert(content, null, null, null);
            }
            var window = new GenericModalWindow(Title, content, ContentTemplate, ButtonType);
            window.ShowDialog();

            if ((window.DialogResult ?? false) && (Command?.CanExecute(content) ?? false))
            {
                Command.Execute(content);
            }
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

        public static readonly DependencyProperty ContentTemplateProperty = DependencyProperty.Register(
            nameof(ContentTemplate),
            typeof(DataTemplate),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
            nameof(Content),
            typeof(object),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
            nameof(Command),
            typeof(ICommand),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty ButtonTypeProperty = DependencyProperty.Register(
            nameof(ButtonType),
            typeof(ButtonTypes),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(ButtonTypes.OkButton)
            );
    }

    public enum ButtonTypes
    {
        OkButton,
        OkCancelButtons
    }
}
