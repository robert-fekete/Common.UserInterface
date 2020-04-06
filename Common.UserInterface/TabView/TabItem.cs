using System;
using System.Collections.Generic;
using System.Text;

namespace Common.UserInterface.TabView
{
    public class TabItem
    {
        public TabItem(string name, string data)
        {
            Name = name;
            Data = data;
        }

        public string Name { get; }
        public object Data { get; }
    }
}
