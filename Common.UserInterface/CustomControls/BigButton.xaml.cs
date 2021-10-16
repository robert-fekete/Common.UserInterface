using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Common.UserInterface.CustomControls
{
    /// <summary>
    /// Interaction logic for BigButton.xaml
    /// </summary>
    public partial class BigButton : Button
    {
        public BigButton()
        {
            InitializeComponent();
        }

        public Geometry IconSymbol
        {
            get { return (Geometry)GetValue(IconSymbolProperty); }
            set { SetValue(IconSymbolProperty, value); }
        }

        public static readonly DependencyProperty IconSymbolProperty =
            DependencyProperty.Register(nameof(IconSymbol), typeof(Geometry), typeof(BigButton), new PropertyMetadata(null));
    }
}
