using System.Threading.Tasks;
using System.Windows;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for EditWindow.xaml
    /// </summary>
    public partial class LoadingModalWindow : Window
    {
        public LoadingModalWindow(string header)
        {
            InitializeComponent();

            if (Application.Current.MainWindow != this)
            {
                Owner = Application.Current.MainWindow;
            }

            Header.Content = header;

            Loaded += OnLoaded;
        }

        private Task? task;
        public async Task<T> ShowDialogAsync<T>(Task<T> task)
        {
            this.task = task;
            ShowDialog();

            return await task;
        }

        public async Task ShowDialogAsync(Task task)
        {
            this.task = task;
            ShowDialog();

            await task;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (task is null)
            {
                return;
            }

            try
            {
                await task;
                Close();
            }
            catch
            {
                Close();
            }
        }
    }
}
