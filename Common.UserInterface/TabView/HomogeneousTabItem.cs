namespace Common.UserInterface.TabView
{
    public class HomogenousTabItem<T> : TabItem where T : class
    {
        public HomogenousTabItem(string name, T data)
            :base(name, data)
        {
            TypedData = data;
        }

        public T TypedData { get; }
    }
}
