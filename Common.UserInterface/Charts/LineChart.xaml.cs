using Common.UserInterface.Charts.DataTransformers;
using Common.UserInterface.Charts.Drawables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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
        }
        
        // This is IEnumerable<Drawable>, but there was no better way to make Drawable internal
        public IEnumerable<object>? Drawables { get; set; }

        #region Dependency Properties
        public IEnumerable<(object X, object Y)> ItemSource
        {
            get { return (IEnumerable<(object X, object Y)>)GetValue(ItemSourceProperty); }
            set { SetValue(ItemSourceProperty, value); }
        }

        public static readonly DependencyProperty ItemSourceProperty =
            DependencyProperty.Register(nameof(ItemSource), typeof(IEnumerable<(object X, object Y)>), typeof(LineChart), new PropertyMetadata(null, OnDataChanged));
        
        public IDataTransformer DomainDataTransformer
        {
            get { return (IDataTransformer)GetValue(DomainDataTransformerProperty); }
            set { SetValue(DomainDataTransformerProperty, value); }
        }

        public static readonly DependencyProperty DomainDataTransformerProperty =
            DependencyProperty.Register(nameof(DomainDataTransformer), typeof(IDataTransformer), typeof(LineChart), new PropertyMetadata(null, OnDataChanged));
               
        public IDataTransformer ValueDataTransformer
        {
            get { return (IDataTransformer)GetValue(ValueDataTransformerProperty); }
            set { SetValue(ValueDataTransformerProperty, value); }
        }

        public static readonly DependencyProperty ValueDataTransformerProperty =
            DependencyProperty.Register(nameof(ValueDataTransformer), typeof(IDataTransformer), typeof(LineChart), new PropertyMetadata(null, OnDataChanged));

        public Brush ChartBrush
        {
            get { return (Brush)GetValue(ChartBrushProperty); }
            set { SetValue(ChartBrushProperty, value); }
        }

        public static readonly DependencyProperty ChartBrushProperty =
            DependencyProperty.Register(nameof(ChartBrush), typeof(Brush), typeof(LineChart), new PropertyMetadata(Brushes.Black));

        #endregion

        #region Property changed callbacks
        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is LineChart chart) || chart is null)
            {
                return;
            }

            chart.InitializeData();
        }

        #endregion

        private void InitializeData()
        {
            if (ItemSource is null || !ItemSource.Any() || DomainDataTransformer is null || ValueDataTransformer is null)
            {
                return;
            }

            var drawables = new List<Drawable>();

            var first = ItemSource.First();
            drawables.Add(new DrawablePoint(DomainDataTransformer.GetNormalizedValue(first.X),
                                            ValueDataTransformer.GetNormalizedValue(first.Y),
                                            chartBase));
            var prev = first;
            foreach (var dataPoint in ItemSource.Skip(1))
            {
                drawables.Add(new DrawablePoint(DomainDataTransformer.GetNormalizedValue(dataPoint.X),
                                                ValueDataTransformer.GetNormalizedValue(dataPoint.Y),
                                                chartBase));
                drawables.Add(new DrawableLine(DomainDataTransformer.GetNormalizedValue(prev.X),
                                               ValueDataTransformer.GetNormalizedValue(prev.Y),
                                               DomainDataTransformer.GetNormalizedValue(dataPoint.X),
                                               ValueDataTransformer.GetNormalizedValue(dataPoint.Y),
                                               chartBase));

                prev = dataPoint;
            }

            Drawables = drawables;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Drawables)));
        }
    }
}
