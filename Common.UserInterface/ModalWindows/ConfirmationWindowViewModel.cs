using Common.UserInterface.Utils;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common.UserInterface.ModalWindows
{
    internal class ConfirmationWindowViewModel
    {
        private readonly Action<bool> closeAction;

        public ConfirmationWindowViewModel(string description, Action<bool> closeAction)
        {
            Description = description;
            this.closeAction = closeAction;

            OkCommand = new CustomCommand(OkClicked, null);
            CancelCommand = new CustomCommand(CancelClicked, null);
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public string Description { get; }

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
    }
}
