using Common.Primitives;
using Common.UserInterface.Windows;
using System;
using System.Windows;

namespace Common.UserInterface.ModalWindows
{
    /// <summary>
    /// Interaction logic for ExecutionResultModalWindow.xaml
    /// </summary>
    public partial class ExecutionResultModalWindow : MyWindow
    {
        public ExecutionResultModalWindow(string title, ExecutionResult result)
        {
            InitializeComponent();

            ShowSymbol(result.Status);
            Text.Text = result.Message;

            Title = title;

            if (Application.Current.MainWindow != this)
            {
                Owner = Application.Current.MainWindow;
            }
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            InvalidateMeasure();
        }

        private void ShowSymbol(Status status)
        {
            switch (status)
            {
                case Status.Success:
                    SuccessSymbol.Visibility = Visibility.Visible;
                    return;
                case Status.Warning:
                    WarningSymbol.Visibility = Visibility.Visible;
                    return;
                case Status.Error:
                    ErrorSymbol.Visibility = Visibility.Visible;
                    return;
                default:
                    throw new InvalidOperationException($"Unexpected {nameof(Status)} value: {status}.");
            }
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
