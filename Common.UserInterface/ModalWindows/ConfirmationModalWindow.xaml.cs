using Common.UserInterface.Windows;
using System;
using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for ConfirmationModalWindow.xaml
    /// </summary>
    public partial class ConfirmationModalWindow : MyWindow
    {
        public ConfirmationModalWindow(string title, string message, ButtonTypes buttonType = ButtonTypes.OkCancelButtons, string confirmButtonContent = "Ok", string cancelButtonContent = "Cancel")
        {
            InitializeComponent();

            Title = title;
            Message.Content = message;
            ConfirmationButton.Content = confirmButtonContent;
            CancelButton.Content = cancelButtonContent;
            ApplyButtonType(buttonType);

            Owner = Application.Current.MainWindow;
        }

        private void ApplyButtonType(ButtonTypes buttonType)
        {
            if (buttonType.HasFlag(ButtonTypes.OkButton))
            {
                ConfirmationButton.Visibility = Visibility.Visible;
            }
            if (buttonType.HasFlag(ButtonTypes.CancelButton))
            {
                CancelButton.Visibility = Visibility.Visible;
            }

            if (buttonType != ButtonTypes.None)
            {
                ButtonContainer.Visibility = Visibility.Visible;
            }
        }

        private void OnConfirmationClick(object sender, RoutedEventArgs e)
        {
            ConfirmClose();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            CancelClose();
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConfirmClose();
            }
            else if (e.Key == Key.Escape)
            {
                CancelClose();
            }
        }

        private void ConfirmClose()
        {
            DialogResult = true;
            Close();
        }

        private void CancelClose()
        {
            Close();
        }
    }
}
