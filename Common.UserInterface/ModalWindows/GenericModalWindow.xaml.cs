using Common.UserInterface.Windows;
using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for GenericModalWindow.xaml
    /// </summary>
    internal partial class GenericModalWindow
    {
        public GenericModalWindow(string title, object data, DataTemplate dataTemplate)
        {
            InitializeComponent();
            Title = title;
            ContentPresenter.Content = data;
            ContentPresenter.ContentTemplate = dataTemplate;

            Owner = Application.Current.MainWindow;
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Escape)
            {
                Close();
            }
        }
    }
}
