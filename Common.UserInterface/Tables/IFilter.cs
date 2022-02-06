namespace Common.UserInterface.Tables
{
    public interface IFilter<T>
    {
        bool Filter(T data);
    }
}
