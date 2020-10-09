using Common.UserInterface.Charts.Base;
using System.ComponentModel;

namespace Common.UserInterface.Charts.Drawables
{
    internal abstract class Drawable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected ChartBase chartBase;

        public Drawable(ChartBase chartBase)
        {
            this.chartBase = chartBase;

            chartBase.PropertyChanged += SizeChanged;
        }

        protected virtual void OnXAxisChanged() { }
        protected virtual void OnYAxisChanged() { }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void SizeChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ChartBase.Drawables))
            {
                OnXAxisChanged();
                OnYAxisChanged();
                return;
            }

            if (e.PropertyName == nameof(ChartBase.XAxisPosition))
            {
                OnYAxisChanged();
            }
            if (e.PropertyName == nameof(ChartBase.ViewportMaxX))
            {
                OnXAxisChanged();
            }
        }
    }
}
