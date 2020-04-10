using System.ComponentModel;
using System.Windows;

namespace Common.UserInterface.ModelWindows
{
    /// <summary>
    /// Interaction logic for ConfirmationWindow.xaml
    /// </summary>
    public partial class ConfirmationWindow : Window
    {
        public ConfirmationWindow(string header, string description)
        {
            InitializeComponent();
            DataContext = new ConfirmationWindowViewModel(header, description, result =>
            {
                DialogResult = result;
                Close();
            });
            Owner = Application.Current.MainWindow;
        }
    }
}
