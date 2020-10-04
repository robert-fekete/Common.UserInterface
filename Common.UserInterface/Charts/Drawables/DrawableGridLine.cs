using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    class DrawableGridLine : Drawable
    {
        private readonly double y;

        public DrawableGridLine(int y, string label, ChartBase chartBase)
            :base(chartBase)
        {
            this.y = y;
            Label = label;
        }

        public double Y => chartBase.ScaleY(y);

        public string Label { get; }

        protected override void OnYAxisChanged()
        {
            OnPropertyChanged(nameof(Y));
        }
    }
}
