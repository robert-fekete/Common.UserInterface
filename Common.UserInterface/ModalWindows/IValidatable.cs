namespace Common.UserInterface.ModalWindows
{
    public interface IValidatable
    {
        bool IsValid(out string message);
    }
}
