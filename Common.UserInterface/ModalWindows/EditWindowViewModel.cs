using Common.UserInterface.Utils;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    internal class EditWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Action<bool> closeAction;

        public EditWindowViewModel(string header, IEditable data, DataTemplate dataTemplate, Action<bool> closeAction)
        {
            Header = header;
            Data = data;
            DataTemplate = dataTemplate;
            this.closeAction = closeAction;

            Data.PropertyChanged += DataChanged;
            OkCommand = new CustomCommand(OkClicked, _ => Data.IsValid(), null);
            CancelCommand = new CustomCommand(CancelClicked, null);
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public string Header { get; }
        public IEditable Data { get; }
        public DataTemplate DataTemplate { get; }

        private Task OkClicked(object arg)
        {
            closeAction(true);
            return Task.CompletedTask;
        }

        private Task CancelClicked(object arg)
        {
            closeAction(false);
            return Task.CompletedTask;
        }

        private void DataChanged(object sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OkCommand)));
        }
    }
}
