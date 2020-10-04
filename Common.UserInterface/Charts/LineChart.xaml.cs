using Common.UserInterface.Charts.Drawables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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

        private const int MaxValueDefault = -1;

        public LineChart()
        {
            InitializeComponent();
            Root.DataContext = this;
        }
        
        // This is IEnumerable<Drawable>, but there was no better way to make Drawable internal
        public IEnumerable<object>? Drawables { get; set; }

        #region Dependency Properties
        public IEnumerable<(int X, int Y)> ItemSource
        {
            get { return (IEnumerable<(int X, int Y)>)GetValue(ItemSourceProperty); }
            set { SetValue(ItemSourceProperty, value); }
        }

        public static readonly DependencyProperty ItemSourceProperty =
            DependencyProperty.Register(nameof(ItemSource), typeof(IEnumerable<(int X, int Y)>), typeof(LineChart), new PropertyMetadata(null, OnItemSourceChanged));

        public int MaxY
        {
            get { return (int)GetValue(MaxYProperty); }
            set { SetValue(MaxYProperty, value); }
        }

        public static readonly DependencyProperty MaxYProperty =
            DependencyProperty.Register(nameof(MaxY), typeof(int), typeof(LineChart), new PropertyMetadata(MaxValueDefault, OnMaxYChanged));
        
        public int MaxX
        {
            get { return (int)GetValue(MaxXProperty); }
            set { SetValue(MaxXProperty, value); }
        }

        public static readonly DependencyProperty MaxXProperty =
            DependencyProperty.Register(nameof(MaxX), typeof(int), typeof(LineChart), new PropertyMetadata(MaxValueDefault, OnMaxXChanged));

        #endregion

        #region Property changed callbacks
        private static void OnItemSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is LineChart chart) || chart is null)
            {
                return;
            }

            chart.InitializeData();
        }

        private static void OnMaxYChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is LineChart chart) || chart is null)
            {
                return;
            }

            chart.chartBase.MaxY = chart.MaxY;
        }

        private static void OnMaxXChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is LineChart chart) || chart is null)
            {
                return;
            }

            chart.chartBase.MaxX = chart.MaxX;
        }
        #endregion

        private void InitializeData()
        {
            var drawables = new List<Drawable>();
            if (ItemSource?.Any() ?? false)
            {
                if (MaxY == MaxValueDefault)
                {
                    chartBase.MaxY = ItemSource.Max(p => p.Y);
                }
                if (MaxX == MaxValueDefault)
                {
                    chartBase.MaxX = ItemSource.Max(p => p.X);
                }

                var first = ItemSource.First();
                drawables.Add(new DrawablePoint(first.X, first.Y, chartBase));
                var prev = first;
                foreach (var dataPoint in ItemSource.Skip(1))
                {
                    drawables.Add(new DrawablePoint(dataPoint.X, dataPoint.Y, chartBase));
                    drawables.Add(new DrawableLine(prev.X, prev.Y, dataPoint.X, dataPoint.Y, chartBase));

                    prev = dataPoint;
                }
            }

            Drawables = drawables;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Drawables)));
        }
    }
}
