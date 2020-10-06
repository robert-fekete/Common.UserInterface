namespace Common.UserInterface.Charts.DataTransformers
{
    /// <summary>
    /// There is no scaling in the values, only translation
    /// </summary>
    public class IntegerDataTransformer : IDataTransformer
    {
        private readonly int offset;
        private readonly int maxDataValue;

        public IntegerDataTransformer(int minDataValue, int maxDataValue)
        {
            offset = minDataValue;
            this.maxDataValue = maxDataValue;
        }

        public int NormalizedMaxValue => GetNormalizedValue(maxDataValue);

        public string GetLabel(int normalizedValue) => GetDataValue(normalizedValue).ToString("#,##0");

        public int GetNormalizedValue(object dataValue) => (int)dataValue - offset;

        private int GetDataValue(int normalizedValue) => normalizedValue + offset;
    }
}
