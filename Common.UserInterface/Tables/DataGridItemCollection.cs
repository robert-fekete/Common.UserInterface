using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;

namespace Common.UserInterface.Tables
{
    public class DataGridItemCollection<T>
    {
        private readonly List<IFilter<T>> activeFilters = new();
        private readonly Dictionary<string, SortDescription> sortDescriptions = new();
        private readonly List<Grouping> groupingOptions = new();

        private Grouping selectedGrouping;

        public DataGridItemCollection()
            : this(new ObservableCollection<T>())
        { }

        public DataGridItemCollection(ObservableCollection<T> collection)
        {
            Collection = collection;
            View = CollectionViewSource.GetDefaultView(collection);
            View.Filter = Filter;
            (View.SortDescriptions as INotifyCollectionChanged).CollectionChanged += SortDescriptionChanged;

            groupingOptions = new List<Grouping>() { Grouping.None };

            selectedGrouping = Grouping.None;
        }

        public ObservableCollection<T> Collection { get; }
        public ICollectionView View { get; }
        public IReadOnlyCollection<Grouping> GroupingOptions => groupingOptions;
        public Grouping SelectedGrouping
        {
            get => selectedGrouping;
            set
            {
                if (!selectedGrouping.Equals(value))
                {
                    if (selectedGrouping.SortDescription is not null)
                    {
                        View.SortDescriptions.Remove(selectedGrouping.SortDescription.Value);
                    }

                    selectedGrouping = value;
                    View.GroupDescriptions.Clear();

                    if (selectedGrouping.GroupDescription is not null)
                    {
                        View.GroupDescriptions.Add(selectedGrouping.GroupDescription);
                    }
                    if (selectedGrouping.SortDescription is not null)
                    {
                        View.SortDescriptions.Insert(0, selectedGrouping.SortDescription.Value);
                    }
                    View.Refresh();
                }
            }
        }

        public Grouping AddGroupingOption(string name, string propertyName, ListSortDirection sortDirection = ListSortDirection.Ascending)
        {
            var grouping = new Grouping(name, propertyName, sortDirection);
            groupingOptions.Add(grouping);

            return grouping;
        }

        public Grouping AddGroupingOption(string name, string propertyName, IValueConverter converter, ListSortDirection sortDirection = ListSortDirection.Ascending)
        {
            var grouping = new Grouping(name, propertyName, converter, sortDirection);
            groupingOptions.Add(grouping);

            return grouping;
        }

        public void AddSorting(string name, ListSortDirection sortDescription = ListSortDirection.Ascending)
        {
            if (!sortDescriptions.ContainsKey(name))
            {
                var sorting = new SortDescription(name, sortDescription);
                sortDescriptions[name] = sorting;
                View.SortDescriptions.Add(sorting);
            }
        }

        public void RemoveSorting(string name)
        {
            if (!sortDescriptions.ContainsKey(name))
            {
                var sorting = sortDescriptions[name];
                View.SortDescriptions.Remove(sorting);
            }
        }

        public void AddFilter(IFilter<T> depotFilter)
        {
            activeFilters.Add(depotFilter);
            View.Refresh();
        }

        public void RemoveFilter(IFilter<T> depotFilter)
        {
            activeFilters.Remove(depotFilter);
            View.Refresh();
        }

        private void SortDescriptionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // This is a workaround for a rather stupid behavior.
            // When a DataGrid is unloaded it clears all existing sorting on the collection view
            // See: https://stackoverflow.com/questions/36197717/datagrid-with-icollectionview-sortdescription-got-lost-bug
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                foreach (var sorting in sortDescriptions.Values)
                {
                    View.SortDescriptions.Add(sorting);
                }
            }
        }

        private bool Filter(object obj)
        {
            if (obj is not T data)
            {
                return false;
            }

            foreach (var filter in activeFilters)
            {
                if (!filter.Filter(data))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
