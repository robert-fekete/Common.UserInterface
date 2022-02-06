using System;

namespace Common.UserInterface.Tables.Filters
{
    internal class MatchTextFilter<T> : IFilter<T>
    {
        private readonly Func<T, string> selector;

        public MatchTextFilter(Func<T, string> selector)
        {
            this.selector = selector;
        }

        public string? Value { get; set; }

        public bool Filter(T data)
        {
            var text = selector(data);

            return Value is null || text.ToLower().StartsWith(Value.ToLower());
        }
    }
}
