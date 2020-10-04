namespace Common.UserInterface.Charts.DataTransformers
{
    public interface IDataTransformer
    {
        string GetLabel(int normalizedValue);
        int GetNormalizedValue(object dataValue);
        int NormalizedMaxValue { get; }
    }
}
