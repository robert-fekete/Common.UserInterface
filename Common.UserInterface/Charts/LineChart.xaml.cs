using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Common.UserInterface.Charts
{
    /// <summary>
    /// Interaction logic for LineChart.xaml
    /// </summary>
    public partial class LineChart : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public LineChart()
        {
            InitializeComponent();

            Root.DataContext = this;
            ChartCanvas.SizeChanged += Redraw;

            Points = new[]
            {
                new Point(0, 0, this),
                new Point(100, 100, this),
                new Point(200, 200, this),
                new Point(300, 300, this),
                new Point(400, 400, this),
            };
        }

        private void Redraw(object sender, SizeChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(YAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisPosition)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanvasMaxX)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Points)));
        }

        public IEnumerable<Point> Points { get; }

        public double AxisMargin => 50;
        public double SmallMargin => 25;
        public double ControlWidth => ActualWidth;
        public double ControlHeight => ActualHeight;
        public double XAxisEnd => ControlWidth;
        public double XAxisPosition => ControlHeight - AxisMargin;
        public double YAxisEnd => ControlHeight - SmallMargin;
        public Thickness CanvasMargin => new Thickness(AxisMargin, SmallMargin, SmallMargin, AxisMargin);
        public double CanvasMaxY => ChartCanvas.ActualHeight;
        public double CanvasMinY => 0;
        public double CanvasMinX => 0;
        public double CanvasMaxX => ChartCanvas.ActualWidth;
        public double MinY { get; } = 0;
        public double MaxY { get; } = 400;
        public double MinX { get; } = 0;
        public double MaxX { get; } = 400;
        public double PointRadius { get; } = 13;

        private double ScaleX(double value)
        {
            var ratio = (value - MinX) / (MaxX - MinX);
            var scaledValue = ratio * (CanvasMaxX - CanvasMinX) + CanvasMinX - PointRadius / 2;

            return scaledValue;
        }

        private double ScaleY(double value)
        {
            var ratio = (value - MinY) / (MaxY - MinY);
            var scaledValue = CanvasMaxY - PointRadius / 2 - ratio * (CanvasMaxY - CanvasMinY);

            return scaledValue;
        }

        public class Point : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler? PropertyChanged;

            private readonly double x;
            private readonly double y;
            private LineChart lineChart;

            public Point(double x, double y, LineChart lineChart)
            {
                this.x = x;
                this.y = y;
                this.lineChart = lineChart;

                lineChart.PropertyChanged += SizeChanged;
            }

            private void SizeChanged(object sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName == nameof(LineChart.XAxisPosition))
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Y)));
                }
                if (e.PropertyName == nameof(LineChart.CanvasMaxX))
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(X)));
                }
            }

            public double X => lineChart.ScaleX(x);
            public double Y => lineChart.ScaleY(y);
        }
    }
}
