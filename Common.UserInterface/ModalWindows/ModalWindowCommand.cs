using Common.Primitives;
using System;
using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    public class ModalWindowCommand : Freezable, ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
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

        public ICommand OkCommand
        {
            get { return (ICommand)GetValue(OkCommandProperty); }
            set { SetValue(OkCommandProperty, value); }
        }

        public ICommand CancelCommand
        {
            get { return (ICommand)GetValue(CancelCommandProperty); }
            set { SetValue(CancelCommandProperty, value); }
        }

        public ButtonTypes ButtonType
        {
            get { return (ButtonTypes)GetValue(ButtonTypeProperty); }
            set { SetValue(ButtonTypeProperty, value); }
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            var window = new GenericModalWindow(Title, Content, ContentTemplate, ButtonType);
            window.ShowDialog();

            if (window.DialogResult ?? false)
            {
                if (OkCommand?.CanExecute(Content) ?? false)
                {
                    OkCommand.Execute(Content);
                }
            }
            else
            {
                if (CancelCommand?.CanExecute(Content) ?? false)
                {
                    CancelCommand.Execute(Content);
                }
            }

            if (Content is IResettable resettable)
            {
                resettable.Reset();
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

        public static readonly DependencyProperty OkCommandProperty = DependencyProperty.Register(
            nameof(OkCommand),
            typeof(ICommand),
            typeof(ModalWindowCommand),
            new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(
            nameof(CancelCommand),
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
