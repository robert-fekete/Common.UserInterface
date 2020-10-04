using Common.UserInterface.Charts.Drawables;
using System.Windows;
using System.Windows.Controls;

namespace Common.UserInterface.Charts.Base
{
    internal class DrawableTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? PointTemplate { get; set; }
        public DataTemplate? LineTemplate { get; set; }
        
        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is DrawablePoint)
            {
                return PointTemplate;
            }
            else if (item is DrawableLine)
            {
                return LineTemplate;
            }
            else
            {
                return base.SelectTemplate(item, container);
            }
        }
    }
}
