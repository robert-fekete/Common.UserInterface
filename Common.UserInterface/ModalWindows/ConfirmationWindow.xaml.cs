using System.ComponentModel;
using System.Windows;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for ConfirmationWindow.xaml
    /// </summary>
    public partial class ConfirmationWindow
    {
        public ConfirmationWindow(string header, string description)
        {
            InitializeComponent();
            Title = header;
            DataContext = new ConfirmationWindowViewModel(description, result =>
            {
                DialogResult = result;
                Close();
            });
            Owner = Application.Current.MainWindow;
        }
    }
}
