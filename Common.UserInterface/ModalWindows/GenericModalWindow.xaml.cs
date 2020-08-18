using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for GenericModalWindow.xaml
    /// </summary>
    internal partial class GenericModalWindow
    {
        public GenericModalWindow(string title, object content, DataTemplate contentTemplate, ButtonTypes buttonType)
        {
            InitializeComponent();
            Title = title;
            ContentPresenter.Content = content;
            ContentPresenter.ContentTemplate = contentTemplate;

            InitializeButtons(buttonType);
            Owner = Application.Current.MainWindow;
        }

        private void InitializeButtons(ButtonTypes buttonType)
        {
            if (buttonType == ButtonTypes.OkButton)
            {
                OkButton.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Collapsed;
            }
            else if (buttonType == ButtonTypes.OkCancelButtons)
            {
                OkButton.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Visible;
            }
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            SuccessClose();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            CancelClose();
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) 
            {
                SuccessClose();
            }
            else if (e.Key == Key.Escape)
            {
                CancelClose();
            }
        }

        private void SuccessClose()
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
