namespace Common.UserInterface.Charts.Drawables
{
    class DrawablePoint : Drawable
    {
        private readonly double x;
        private readonly double y;

        public DrawablePoint(double x, double y, ChartBase lineChart)
            : base(lineChart)
        {
            this.x = x;
            this.y = y;
        }

        public double X => lineChart.ScaleX(x);
        public double Y => lineChart.ScaleY(y);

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
