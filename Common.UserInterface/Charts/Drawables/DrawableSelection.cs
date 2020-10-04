using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    internal class DrawableSelection : Drawable
    {
        private readonly int x;
        private readonly int y;

        public DrawableSelection(int x, int y, string valueLabel, string domainLabel, ChartBase chartBase)
            :base(chartBase)
        {
            this.x = x;
            this.y = y;
            ValueLabel = valueLabel;
            DomainLabel = domainLabel;
        }

        public double Y => chartBase.ScaleY(y) + chartBase.CanvasMargin.Top;
        public double X => chartBase.ScaleX(x) + chartBase.CanvasMargin.Left;
        public string ValueLabel { get; }
        public string DomainLabel { get; }

        protected override void OnXAxisChanged()
        {
            OnPropertyChanged(nameof(x));
        }

        protected override void OnYAxisChanged()
        {
            OnPropertyChanged(nameof(Y));
        }
    }
}
