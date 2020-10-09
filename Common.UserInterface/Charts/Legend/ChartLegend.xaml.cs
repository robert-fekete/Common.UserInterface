using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Common.UserInterface.Charts.Legend
{
    [ContentProperty(nameof(LegendItems))]
    public partial class ChartLegend : UserControl
    {
        public ChartLegend()
        {
            InitializeComponent();
        }

        public List<LegendItem> LegendItems { get; } = new List<LegendItem>();
    }
}
