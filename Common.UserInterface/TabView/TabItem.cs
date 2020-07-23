namespace Common.UserInterface.TabView
{
    public class TabItem
    {
        public TabItem(string name, object data)
        {
            Name = name;
            Data = data;
        }

        public string Name { get; }
        public object Data { get; }
    }
}
