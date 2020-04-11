using System.ComponentModel;

namespace Common.UserInterface.ModalWindows
{
    public interface IEditable : INotifyPropertyChanged
    {
        bool IsValid();
    }
}
