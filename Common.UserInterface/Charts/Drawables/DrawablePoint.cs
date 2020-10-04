using Common.UserInterface.Charts.Base;

namespace Common.UserInterface.Charts.Drawables
{
    // TODO: Maybe make input paramters (x, y) integer and make ScaleX/ScaleY take integers
    class DrawablePoint : Drawable
    {
        public DrawablePoint(int x, int y, ChartBase chartBase)
            : base(chartBase)
        {
            NormalizedX = x;
            NormalizedY = y;
        }

        public double X => chartBase.ScaleX(NormalizedX);
        public double Y => chartBase.ScaleY(NormalizedY);

        public int NormalizedX { get; }
        public int NormalizedY { get; }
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
