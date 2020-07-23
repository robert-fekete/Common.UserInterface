namespace Common.UserInterface.TabView
{
    public class HomogenTabItem<T> : TabItem where T : class
    {
        public HomogenTabItem(string name, T data)
            :base(name, data)
        {
            TypedData = data;
        }

        public T TypedData { get; }
    }
}
