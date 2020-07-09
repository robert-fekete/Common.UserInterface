using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace Common.UserInterface.TableView
{
    /// <summary>
    /// Interaction logic for TableView.xaml
    /// </summary>
    [Obsolete("Use DataGrid with TableStyles")]
    public partial class TableView : UserControl
    {
        public TableView()
        {
            InitializeComponent();
        }

        public DataTemplate ItemTemplate
        {
            get { return (DataTemplate)GetValue(ItemTemplateProperty); }
            set { SetValue(ItemTemplateProperty, value); }
        }

        public static readonly DependencyProperty ItemTemplateProperty =
            DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(TableView), new PropertyMetadata(null));

        public IEnumerable ItemSource
        {
            get { return (IEnumerable)GetValue(ItemSourceProperty); }
            set { SetValue(ItemSourceProperty, value); }
        }

        public static readonly DependencyProperty ItemSourceProperty =
            DependencyProperty.Register("ItemSource", typeof(IEnumerable), typeof(TableView), new PropertyMetadata(null));

        public DataTemplate HeaderTemplate
        {
            get { return (DataTemplate)GetValue(HeaderTemplateProperty); }
            set { SetValue(HeaderTemplateProperty, value); }
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(TableView), new PropertyMetadata(null));

        public bool EnableScrolling
        {
            get { return (bool)GetValue(EnableScrollingProperty); }
            set { SetValue(EnableScrollingProperty, value); }
        }

        public static readonly DependencyProperty EnableScrollingProperty =
            DependencyProperty.Register("EnableScrolling", typeof(bool), typeof(TableView), new PropertyMetadata(true));

    }
}
