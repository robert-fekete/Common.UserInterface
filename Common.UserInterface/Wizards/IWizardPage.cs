using Common.Primitives;
using System.ComponentModel;

namespace Common.UserInterface.Wizards
{
    public interface IWizardPage<TContext> : IWizardPage where TContext : IWizardContext
    {
        bool IsActive(TContext context);
    }

    public interface IWizardPage : IValidatable, INotifyPropertyChanged
    {
        string Title { get; }
        bool IsNextButtonEnabled { get; }
    }
}