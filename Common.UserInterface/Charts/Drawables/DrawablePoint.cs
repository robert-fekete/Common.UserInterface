using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    // TODO: Maybe make input paramters (x, y) integer and make ScaleX/ScaleY take integers
    class DrawablePoint : Drawable
    {
        private readonly double x;
        private readonly double y;

        public DrawablePoint(double x, double y, ChartBase chartBase)
            : base(chartBase)
        {
            this.x = x;
            this.y = y;
        }

        public double X => chartBase.ScaleX(x);
        public double Y => chartBase.ScaleY(y);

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
