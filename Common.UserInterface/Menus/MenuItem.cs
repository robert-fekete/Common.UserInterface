using System;
using System.Collections.Generic;
using System.Text;

namespace Common.UserInterface.Menus
{
    public class MenuItem
    {
        public MenuItem(string displayName, object data)
            : this(displayName, data, false)
        { }

        public MenuItem(string displayName, object data, bool isNestedMenu)
        {
            DisplayName = displayName;
            Data = data;
            IsNestedMenu = isNestedMenu;
        }

        public string DisplayName { get; }
        public object Data { get; }

        public bool IsNestedMenu { get; }
    }
}
