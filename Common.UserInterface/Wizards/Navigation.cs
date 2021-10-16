using Common.Primitives;
using Common.Primitives.Log;
using Common.UserInterface.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace Common.UserInterface.Wizards
{
    public class Navigation<TState> : IResettable, INotifyPropertyChanged
    {
        private readonly Stack<(string Title, TState State)> history = new Stack<(string, TState)>();
        private readonly Action<TState> navigateCallback;

        public Navigation(string title, Action<TState> navigateCallback, ILogger logger)
        {
            Title = title;
            this.navigateCallback = navigateCallback;

            NavigateCommand = new CustomCommand(NavigateBack, logger);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand NavigateCommand { get; }
        public string Title { get; }

        public IEnumerable<string> History => history.Select(p => p.Title).Reverse();

        private void NavigateBack(object arg)
        {
            if (arg is string title)
            {
                if (history.Peek().Title == title)
                {
                    return;
                }

                while (history.Peek().Title != title)
                {
                    history.Pop();
                }
                navigateCallback.Invoke(history.Peek().State);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(History)));
        }

        public void NextPage(string page, TState state)
        {
            history.Push((page, state));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(History)));
        }

        public void PreviousPage()
        {
            history.Pop();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(History)));
        }

        public void Reset()
        {
            history.Clear();
        }
    }
}
