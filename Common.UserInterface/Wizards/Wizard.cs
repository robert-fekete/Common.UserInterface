using Common.Primitives;
using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common.UserInterface.Wizards
{
    public abstract class Wizard<TContext> : INotifyPropertyChanged, IWizard where TContext : IWizardContext
    {
        private readonly ILogger logger;
        protected readonly TContext context;
        private readonly IWizardPage<TContext>[] pages;
        private int currentIndex = 0;

        public Wizard(TContext context, ILogger logger)
        {
            this.context = context;
            this.logger = logger;
            pages = CreatePages();
            Navigation = new Navigation<int>(Title, NavigateToPage, logger);

            ErrorText = string.Empty;
            NextPageCommand = new CustomCommand(NextPage, logger);
            PreviousPageCommand = new CustomCommand(PreviousPage, logger);
            FinishCommand = new CustomCommand(Finish, logger);
            CancelCommand = new CustomCommand(Cancel, logger);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action? Cancelled;
        public event Action? Finished;

        public ICommand NextPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand FinishCommand { get; }
        public ICommand CancelCommand { get; }
        public Navigation<int> Navigation { get; }
        public double MinHeight { get; set; } = 200;
        public double Width { get; set; } = 600;
        protected abstract string Title { get; }

        public bool IsLastPage => currentIndex >= pages.Length;
        public bool IsFirstPage => currentIndex == 0;
        public string? ErrorText { get; private set; }
        public object CurrentContent => IsLastPage ? context : CurrentPage;
        private IWizardPage<TContext> CurrentPage => pages[currentIndex];

        protected abstract IWizardPage<TContext>[] CreatePages();
        private void NextPage(object arg)
        {
            var isValid = CurrentPage.IsValid(out var errorMessage);
            if (!isValid)
            {
                ErrorText = errorMessage;
                FirePropertyChanged(nameof(ErrorText));
                return;
            }
            else
            {
                ErrorText = null;
                FirePropertyChanged(nameof(ErrorText));
            }

            currentIndex++;
            while (currentIndex < pages.Length && !CurrentPage.IsActive(context))
            {
                currentIndex++;
            }

            if (!IsLastPage)
            {
                Navigation.NextPage(CurrentPage.Title, currentIndex);
            }
            else
            {
                Navigation.NextPage("Summary", currentIndex);
            }
            FirePropertyChanged(nameof(CurrentContent));
            FirePropertyChanged(nameof(IsFirstPage));
            FirePropertyChanged(nameof(IsLastPage));
        }

        private void PreviousPage(object arg)
        {
            currentIndex--;
            while (currentIndex > 0 && !CurrentPage.IsActive(context))
            {
                currentIndex--;
            }

            Navigation.PreviousPage();
            FirePropertyChanged(nameof(IsFirstPage));
            FirePropertyChanged(nameof(IsLastPage));
            FirePropertyChanged(nameof(CurrentContent));
        }

        private void NavigateToPage(int state)
        {
            currentIndex = state;
            ErrorText = null;

            FirePropertyChanged(nameof(ErrorText));
            FirePropertyChanged(nameof(IsFirstPage));
            FirePropertyChanged(nameof(IsLastPage));
            FirePropertyChanged(nameof(CurrentContent));
        }

        private async Task Finish(object arg)
        {
            var loadingDialog = new LoadingModalWindow("Executing wizard action");
            var task = ExecuteFinish(context);
            var result = await loadingDialog.ShowDialogAsync(task);
            await logger.LogInfoAsync($"New project wizard finished with result: {result.Status}", CancellationToken.None);

            if (result.Status != Status.Success)
            {
                var dialog = new ExecutionResultModalWindow(Title, result);
                dialog.ShowDialog();
            }

            Finished?.Invoke();
        }

        protected abstract Task<ExecutionResult> ExecuteFinish(TContext context);

        private async Task Cancel(object arg)
        {
            await logger.LogWarningAsync("New project wizard was cancelled", CancellationToken.None);

            Cancelled?.Invoke();
        }

        private void FirePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task ResetAsync(CancellationToken cancellation)
        {
            ErrorText = null;
            currentIndex = 0;

            FirePropertyChanged(nameof(ErrorText));
            FirePropertyChanged(nameof(IsLastPage));
            FirePropertyChanged(nameof(IsFirstPage));
            FirePropertyChanged(nameof(CurrentContent));
            await context.ResetAsync(cancellation);
            Navigation.Reset();
            Navigation.NextPage(CurrentPage.Title, currentIndex);
        }
    }
}