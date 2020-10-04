using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    internal class DrawableGridMarker : Drawable
    {
        private readonly int x;

        public DrawableGridMarker(int x, string label, ChartBase chartBase) 
            : base(chartBase)
        {
            this.x = x;
            Label = label;
        }

        public double Y => chartBase.XAxisPosition;
        public double X => chartBase.ScaleX(x) + chartBase.CanvasMargin.Left;
        public string Label { get; }

        protected override void OnXAxisChanged()
        {
            OnPropertyChanged(nameof(X));
        }

        protected override void OnYAxisChanged()
        {
            OnPropertyChanged(nameof(Y));
        }
    }
}
