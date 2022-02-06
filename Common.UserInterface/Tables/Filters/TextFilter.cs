using System;

namespace Common.UserInterface.Tables.Filters
{
    internal class TextFilter<T> : IFilter<T>
    {
        private readonly Func<T, string> selector;

        public TextFilter(Func<T, string> selector)
        {
            this.selector = selector;
        }

        public string? Value { get; set; }

        public bool Filter(T data)
        {
            var text = selector(data);

            return text == Value;
        }
    }
}
