using System;

namespace Common.UserInterface.Charts.DataTransformers
{
    public class DateDataTransformer : IDataTransformer
    {
        private readonly DateTime minDate;
        private readonly DateTime maxDate;

        public DateDataTransformer(DateTime minDate, DateTime maxDate)
        {
            this.minDate = minDate;
            this.maxDate = maxDate;
        }

        public int NormalizedMaxValue => GetNormalizedValue(maxDate);

        public string GetLabel(int normalizedValue)
        {
            var totalDays = TimeSpan.FromDays(normalizedValue);
            var date = minDate + totalDays;

            return date.ToString("MM/dd/yy");
        }

        public int GetNormalizedValue(object dataValue)
        {
            return (int)((DateTime)dataValue - minDate).TotalDays;
        }
    }
}
