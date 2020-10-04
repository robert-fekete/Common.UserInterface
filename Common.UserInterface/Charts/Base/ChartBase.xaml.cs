using Common.UserInterface.Charts.DataTransformers;
using Common.UserInterface.Charts.Drawables;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Common.UserInterface.Charts.Base
{
    /// <summary>
    /// There are 3 value ranges here:
    /// 1. Data value range: the range of the data to be displayed. Can be specified the the client code
    ///                      and the range can be wider than the range of the values to be displayed. 
    ///                      Doesn't have to be integer (e.g. DateTime or decimal)
    /// 2. Normalized value range: a zero based integer range that represents the data to be displayed
    /// 3. Viewport value range: This range is the normalized value range scaled up or down based on the 
    ///                          available space. This is the real coordinate of the controls to be displayed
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
        public Thickness CanvasMargin => new Thickness(AxisMargin + SmallMargin, SmallMargin, SmallMargin, AxisMargin + SmallMargin);
        public double PointRadius { get; } = 13;
        public double ViewportMaxY => ChartCanvas.ActualHeight;
        public double ViewportMinY => 0;
        public double ViewportMaxX => ChartCanvas.ActualWidth;
        public double ViewportMinX => 0;
        public double NormalizedMaxY => ValueDataTransformer?.NormalizedMaxValue ?? 0;
        public double NormalizedMinY { get; } = 0;
        public double NormalizedMaxX => DomainDataTransformer?.NormalizedMaxValue ?? 0;
        public double NormalizedMinX { get; } = 0;
               
        public IEnumerable<Drawable> Drawables
        {
            get { return (IEnumerable<Drawable>)GetValue(DrawablesProperty); }
            set { SetValue(DrawablesProperty, value); }
        }

        public static readonly DependencyProperty DrawablesProperty =
            DependencyProperty.Register(nameof(Drawables), typeof(IEnumerable<Drawable>), typeof(ChartBase), new PropertyMetadata(null, OnDrawablesChanged));

        public IDataTransformer DomainDataTransformer
        {
            get { return (IDataTransformer)GetValue(DomainDataTransformerProperty); }
            set { SetValue(DomainDataTransformerProperty, value); }
        }

        public static readonly DependencyProperty DomainDataTransformerProperty =
            DependencyProperty.Register(nameof(DomainDataTransformer), typeof(IDataTransformer), typeof(ChartBase), new PropertyMetadata(null, OnDrawablesChanged));
                
        public IDataTransformer ValueDataTransformer
        {
            get { return (IDataTransformer)GetValue(ValueDataTransformerProperty); }
            set { SetValue(ValueDataTransformerProperty, value); }
        }

        public static readonly DependencyProperty ValueDataTransformerProperty =
            DependencyProperty.Register(nameof(ValueDataTransformer), typeof(IDataTransformer), typeof(ChartBase), new PropertyMetadata(null, OnDrawablesChanged));


        private static void OnDrawablesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(!(d is ChartBase chartBase))
            {
                return;
            }

            if (chartBase.Drawables is null || chartBase.DomainDataTransformer is null || chartBase.ValueDataTransformer is null)
            {
                return;
            }

            chartBase.OnPropertyChanged(nameof(DomainDataTransformer));
            chartBase.OnPropertyChanged(nameof(ValueDataTransformer));
            chartBase.Redraw(chartBase, null);
        }

        internal double ScaleX(double value)
        {
            var ratio = (value - NormalizedMinX) / (NormalizedMaxX - NormalizedMinX);
            var scaledValue = ratio * (ViewportMaxX - ViewportMinX) + ViewportMinX;

            return scaledValue;
        }

        internal double ScaleY(double value)
        {
            var ratio = (value - NormalizedMinY) / (NormalizedMaxY - NormalizedMinY);
            var scaledValue = ViewportMaxY - ratio * (ViewportMaxY - ViewportMinY);

            return scaledValue;
        }

        private void Redraw(object sender, SizeChangedEventArgs? e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(YAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisPosition)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ViewportMaxX)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Drawables)));
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
