using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Data;

namespace Common.UserInterface.Tables
{
    public class Grouping : IEquatable<Grouping>
    {
        internal Grouping(string name)
        {
            Name = name;
        }

        public Grouping(string name, string propertyName, ListSortDirection sortDirection)
            : this(name, propertyName, new PropertyGroupDescription(propertyName), sortDirection)
        { }

        public Grouping(string name, string propertyName, IValueConverter converter, ListSortDirection sortDirection)
            : this(name, propertyName, new PropertyGroupDescription(propertyName, converter), sortDirection)
        { }

        private Grouping(string name, string propertyName, PropertyGroupDescription groupDescription, ListSortDirection sortDirection)
        {
            Name = name;

            GroupDescription = groupDescription;
            SortDescription = new SortDescription(propertyName, sortDirection);
        }

        public string Name { get; }
        public PropertyGroupDescription? GroupDescription { get; }
        public SortDescription? SortDescription { get; }
        public static Grouping None { get; } = new Grouping("None");

        public bool Equals([AllowNull] Grouping? other)
        {
            return other is null || other.Name == Name;
        }
    }
}
