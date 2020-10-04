using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    class DrawableLine : Drawable
    {
        private readonly double x1;
        private readonly double y1;
        private readonly double x2;
        private readonly double y2;

        public DrawableLine(double x1, double y1, double x2, double y2, ChartBase chartBase)
            :base(chartBase)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }

        public double X1 => chartBase.ScaleX(x1);
        public double X2 => chartBase.ScaleX(x2);
        public double Y1 => chartBase.ScaleY(y1);
        public double Y2 => chartBase.ScaleY(y2);

        protected override void OnXAxisChanged()
        {
            OnPropertyChanged(nameof(X1));
            OnPropertyChanged(nameof(X2));
        }

        protected override void OnYAxisChanged()
        {
            OnPropertyChanged(nameof(Y1));
            OnPropertyChanged(nameof(Y2));
        }
    }
}
