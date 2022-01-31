using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace Common.UserInterface.Menus
{
    public class StickyMenu : IEnumerable<MenuItem>, INotifyCollectionChanged, INotifyPropertyChanged
    {
        private readonly LinkedList<MenuItem> menuItems = new LinkedList<MenuItem>();
        private readonly bool sorted;
        private readonly LinkedListNode<MenuItem>? firstSuffix;
        private LinkedListNode<MenuItem>? firstMenu;
        private LinkedListNode<MenuItem>? iterator;

        public StickyMenu(IEnumerable<MenuItem> prefixItems, IEnumerable<MenuItem> suffixItems, bool sorted = false)
        {
            foreach (var item in prefixItems)
            {
                menuItems.AddLast(item);
            }

            iterator = menuItems.Last;

            foreach (var item in suffixItems)
            {
                menuItems.AddLast(item);
            }

            firstMenu = null;
            firstSuffix = prefixItems.Any() ? iterator!.Next : menuItems.First;

            SelectedMenu = menuItems.First();
            this.sorted = sorted;
        }

        public event NotifyCollectionChangedEventHandler? CollectionChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        public MenuItem SelectedMenu { get; set; }

        public void Add(MenuItem item)
        {
            if (sorted)
            {
                if (firstMenu == null)
                {
                    if (firstSuffix != null)
                    {
                        firstMenu = menuItems.AddBefore(firstSuffix, item);
                    }
                    else
                    {
                        firstMenu = menuItems.AddLast(item);
                    }
                }
                else
                {
                    var iter = firstMenu;
                    while (iter != firstSuffix && iter != null && IsItemBiggerThanIter(iter, item))
                    {
                        iter = iter.Next;
                    }

                    if (iter == null)
                    {
                        menuItems.AddLast(item);
                    }
                    else
                    {
                        var newNode = menuItems.AddBefore(iter, item);
                        if (iter == firstMenu)
                        {
                            firstMenu = newNode;
                        }
                    }
                }
            }
            else
            {
                if (iterator != null)
                {
                    iterator = menuItems.AddAfter(iterator, item);
                }
                else
                {
                    iterator = menuItems.AddFirst(item);
                }
            }
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public void Remove(MenuItem item)
        {
            var iter = menuItems.First;
            
            while (iter is not null)
            {
                if (iter.Value.Equals(item))
                {
                    if (iter == firstMenu)
                    {
                        firstMenu = iter.Next;
                    }
                    menuItems.Remove(iter);

                    CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));

                    return;
                }
                iter = iter.Next;
            }
        }

        public void NavigateTo(string menu)
        {
            var menuItem = menuItems.FirstOrDefault(mi => mi.DisplayName == menu);
            if (menuItem is not null)
            {
                SelectedMenu = menuItem;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedMenu)));
            }
        }

        private static bool IsItemBiggerThanIter(LinkedListNode<MenuItem> iter, MenuItem item)
        {
            return iter.Value.DisplayName.CompareTo(item.DisplayName) == -1;
        }

        public IEnumerator<MenuItem> GetEnumerator()
        {
            return menuItems.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return menuItems.GetEnumerator();
        }
    }
}
