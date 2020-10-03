using Common.UserInterface.Charts.Drawables;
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
    internal partial class ChartBase : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ChartBase()
        {
            InitializeComponent();

            Root.DataContext = this;
            ChartCanvas.SizeChanged += Redraw;
        }
        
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
        public double MaxY { get; set; } = 400;
        public double MinX { get; } = 0;
        public double MaxX { get; set;  } = 400;
        public double PointRadius { get; } = 13;
               
        public IEnumerable<Drawable> Drawables
        {
            get { return (IEnumerable<Drawable>)GetValue(DrawablesProperty); }
            set { SetValue(DrawablesProperty, value); }
        }

        public static readonly DependencyProperty DrawablesProperty =
            DependencyProperty.Register(nameof(Drawables), typeof(IEnumerable<Drawable>), typeof(ChartBase), new PropertyMetadata(null, OnDrawablesChanged));

        private static void OnDrawablesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(!(d is ChartBase chartBase))
            {
                return;
            }

            chartBase.Redraw(chartBase, null);
        }

        internal double ScaleX(double value)
        {
            var ratio = (value - MinX) / (MaxX - MinX);
            var scaledValue = ratio * (CanvasMaxX - CanvasMinX) + CanvasMinX - PointRadius / 2;

            return scaledValue;
        }

        internal double ScaleY(double value)
        {
            var ratio = (value - MinY) / (MaxY - MinY);
            var scaledValue = CanvasMaxY - PointRadius / 2 - ratio * (CanvasMaxY - CanvasMinY);

            return scaledValue;
        }

        private void Redraw(object sender, SizeChangedEventArgs? e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(YAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisPosition)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanvasMaxX)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Drawables)));
        }
    }
}
