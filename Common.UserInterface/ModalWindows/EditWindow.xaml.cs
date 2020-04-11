using System.Windows;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        public EditWindow(string header, IEditable data, DataTemplate dataTemplate)
        {
            InitializeComponent();
            DataContext = new EditWindowViewModel(header, data, dataTemplate, result =>
            {
                DialogResult = result;
                Close();
            });
            Owner = Application.Current.MainWindow;
        }
    }
}
