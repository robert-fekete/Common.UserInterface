using Common.UserInterface.Charts.DataTransformers;
using Common.UserInterface.Charts.Drawables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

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

            ChartCanvas.SizeChanged += Redraw;
        }

        public bool IsDataPresent => Drawables != null && DomainDataTransformer != null && ValueDataTransformer != null;
        public List<DrawableGridLine> HorizontalGridLines { get; set; } = new List<DrawableGridLine>();
        public List<DrawableGridMarker> VerticalGridLines { get; set; } = new List<DrawableGridMarker>();
        public DrawableSelection? SelectedDataPoint { get; set; }
        public int GridLineGap => 100;
        public double AxisMargin => 50;
        public double SmallMargin => 25;
        public double ControlWidth => ActualWidth;
        public double ControlHeight => ActualHeight;
        public double XAxisEnd => ControlWidth;
        public double XAxisPosition => ControlHeight - AxisMargin;
        public double YAxisEnd => ControlHeight - SmallMargin;
        public Thickness CanvasMargin => new Thickness(AxisMargin + SmallMargin, SmallMargin, SmallMargin, AxisMargin + SmallMargin);
        public double ViewportMaxY => ChartCanvas.ActualHeight;
        public double ViewportMinY => 0;
        public double ViewportMaxX => ChartCanvas.ActualWidth;
        public double ViewportMinX => 0;
        public int NormalizedMaxY => ValueDataTransformer?.NormalizedMaxValue ?? 0;
        public int NormalizedMinY { get; } = 0;
        public int NormalizedMaxX => DomainDataTransformer?.NormalizedMaxValue ?? 0;
        public int NormalizedMinX { get; } = 0;
               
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

        public Brush ChartBrush
        {
            get { return (Brush)GetValue(ChartBrushProperty); }
            set { SetValue(ChartBrushProperty, value); }
        }

        public static readonly DependencyProperty ChartBrushProperty =
            DependencyProperty.Register(nameof(ChartBrush), typeof(Brush), typeof(ChartBase), new PropertyMetadata(Brushes.Black));
               
        private static void OnDrawablesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(!(d is ChartBase chartBase))
            {
                return;
            }

            if (!chartBase.IsDataPresent)
            {
                return;
            }

            chartBase.OnPropertyChanged(nameof(DomainDataTransformer));
            chartBase.OnPropertyChanged(nameof(ValueDataTransformer));

            // Clear the grid lines so they get re-calculated when redrawn
            chartBase.HorizontalGridLines.Clear();
            chartBase.VerticalGridLines.Clear();

            chartBase.Redraw(chartBase, null);
        }

        internal double ScaleX(double value)
        {
            var ratio = (value - NormalizedMinX) / (double)(NormalizedMaxX - NormalizedMinX);
            var scaledValue = ratio * (ViewportMaxX - ViewportMinX) + ViewportMinX;

            return scaledValue;
        }

        internal double ScaleY(double value)
        {
            var ratio = (value - NormalizedMinY) / (double)(NormalizedMaxY - NormalizedMinY);
            var scaledValue = ViewportMaxY - ratio * (ViewportMaxY - ViewportMinY);

            return scaledValue;
        }

        private void Redraw(object sender, SizeChangedEventArgs? e)
        {
            if (!IsDataPresent)
            {
                return;
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(YAxisEnd)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(XAxisPosition)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ViewportMaxX)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Drawables)));

            if (e is null || e.HeightChanged)
            {
                RedrawHorizontalGrid();
            }
            if (e is null || e.WidthChanged)
            {
                RedrawVerticalGrid();
            }
        }

        private void RedrawHorizontalGrid()
        {
            var gridLines = CreateGrid(ViewportMinY,
                                       ViewportMaxY,
                                       NormalizedMinY,
                                       NormalizedMaxY,
                                       HorizontalGridLines,
                                       y => new DrawableGridLine(y, ValueDataTransformer.GetLabel(y), this),
                                       y => ScaleY(y) > ViewportMinY - SmallMargin);
            if (gridLines is null)
            {
                return;
            }

            HorizontalGridLines = gridLines;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HorizontalGridLines)));
        }

        private void RedrawVerticalGrid()
        {
            var gridLines = CreateGrid(ViewportMinX,
                                       ViewportMaxX,
                                       NormalizedMinX,
                                       NormalizedMaxX,
                                       VerticalGridLines,
                                       x => new DrawableGridMarker(x, DomainDataTransformer.GetLabel(x), this),
                                       x => ScaleX(x) < ViewportMaxX + SmallMargin);
            if (gridLines is null)
            {
                return;
            }

            VerticalGridLines = gridLines;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VerticalGridLines)));
        }

        private List<T>? CreateGrid<T>(double viewportMin,
                                       double viewportMax,
                                       int normalizedMin,
                                       int normalizedMax,
                                       List<T> currentGridLines,
                                       Func<int, T> factory,
                                       Func<int, bool> inRange)
        {
            var viewportRange = (int)(viewportMax + SmallMargin - viewportMin);
            var numberOfLines =  viewportRange / GridLineGap + 2;
            if (currentGridLines.Count == numberOfLines)
            {
                // Avoid redrawing if same size
                return null;
            }

            var newGridLines = new List<T>();
            if (numberOfLines > 0)
            {
                var normalizedGapSize = (normalizedMax - normalizedMin) / numberOfLines;
                if (normalizedGapSize <= 0)
                {
                    normalizedGapSize = 1;
                }

                for (int value = normalizedMin; value < normalizedMax + normalizedGapSize && inRange(value); value += normalizedGapSize)
                {
                    var gridLine = factory(value);
                    newGridLines.Add(gridLine);
                }
            }

            if (newGridLines.Count == currentGridLines.Count)
            {
                // Avoid redrawing if same size
                return null;
            }

            return newGridLines;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void DataPointMouseEnter(object sender, MouseEventArgs e)
        {
            if(!(sender is Grid grid) || !(grid.DataContext is DrawablePoint point))
            {
                return;
            }

            if (Keyboard.Modifiers != ModifierKeys.Control)
            {
                //return;
            }

            var valueLabel = ValueDataTransformer.GetLabel(point.NormalizedY);
            var domainLabel = DomainDataTransformer.GetLabel(point.NormalizedX);
            SelectedDataPoint = new DrawableSelection(point.NormalizedX, point.NormalizedY, valueLabel, domainLabel, this);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDataPoint)));
        }

        private void DataPointMouseLeave(object sender, MouseEventArgs e)
        {
            SelectedDataPoint = null;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDataPoint)));
        }
    }
}
