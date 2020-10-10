using Common.Primitives.Initializable;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Common.UserInterface.SplashScreen
{
    /// <summary>
    /// Interaction logic for SplashWindow.xaml
    /// </summary>
    public partial class SplashWindow : Window
    {
        private readonly Window mainWindow;
        private readonly IEnumerable<IInitializable> initializables;

        public SplashWindow(Window mainWindow, IEnumerable<IInitializable> initializables)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.initializables = initializables;

            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
                {
                    await InitAsync(tokenSource.Token);
                }

                mainWindow.Show();
                Close();
                return;
            }
            catch (TaskCanceledException)
            {
                ErrorMessageContent.Content = "One or more components timed out";
            }
            catch (Exception ex)
            {
                ErrorMessageContent.Content = ex.Message;
            }

            ShowErrorMessage();
        }

        private void ShowErrorMessage()
        {
            LoadingMessage.Visibility = Visibility.Collapsed;
            Height = 200;
            Width = 350;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private async Task InitAsync(CancellationToken cancellationToken)
        {
            foreach(var initializable in initializables)
            {
                await initializable.InitAsync(cancellationToken);
            }
        }

        private void OnClose(object sender, RoutedEventArgs e)
        {
            Environment.Exit(1);
        }
    }
}
