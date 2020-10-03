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

        public LineChart()
        {
            InitializeComponent();
            Root.DataContext = this;
        }


        // This is IEnumerable<Drawable>, but there was no better way to make Drawable internal
        public IEnumerable<object> Drawables { get; set; }

        public IEnumerable<(int X, int Y)> ItemSource
        {
            get { return (IEnumerable<(int X, int Y)>)GetValue(ItemSourceProperty); }
            set { SetValue(ItemSourceProperty, value); }
        }

        public static readonly DependencyProperty ItemSourceProperty =
            DependencyProperty.Register(nameof(ItemSource), typeof(IEnumerable<(int X, int Y)>), typeof(LineChart), new PropertyMetadata(null, OnItemSourceChanged));

        private static void OnItemSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(!(d is LineChart chart) || chart is null)
            {
                return;
            }

            if (chart.ItemSource != null)
            {
                chart.Drawables = chart.ItemSource.Select<(int X, int Y), Drawable>(p => new DrawablePoint(p.X, p.Y, chart.chartBase)).ToArray();
                chart.chartBase.MaxY = chart.ItemSource.Max(p => p.Y);
                chart.chartBase.MaxX = chart.ItemSource.Max(p => p.X);
            }
            chart.OnPropertyChanged(nameof(Drawables));
        }

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int MaxY
        {
            get { return (int)GetValue(MaxYProperty); }
            set { SetValue(MaxYProperty, value); }
        }

        public static readonly DependencyProperty MaxYProperty =
            DependencyProperty.Register(nameof(MaxY), typeof(int), typeof(LineChart), new PropertyMetadata(-1, OnMaxYChanged));

        private static void OnMaxYChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is LineChart chart) || chart is null)
            {
                return;
            }

            chart.chartBase.MaxY = chart.MaxY;
        }
    }
}
