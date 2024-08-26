using Common.Primitives;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace Common.UserInterface.Wizards
{
    public interface IWizard : IAsyncResettable
    {
        ICommand NextPageCommand { get; }
        ICommand PreviousPageCommand { get; }
        ICommand FinishCommand { get; }
        ICommand CancelCommand { get; }
        object CurrentContent { get; }
        double MinHeight { get; }
        double Width { get; }
        string? ErrorText { get; }
        bool IsFirstPage { get; }
        bool IsLastPage { get; }

        event Action? Cancelled;
        event Action? Finished;
        event PropertyChangedEventHandler? PropertyChanged;
    }
}