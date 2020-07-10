using System.Windows.Input;

namespace Common.UserInterface.Utils
{
    public class ExtendedMouseGesture : MouseGesture
    {
        public string? Gesture { get; set; }
        public override bool Matches(object targetElement, InputEventArgs inputEventArgs)
        {
            if (!(inputEventArgs.Device is MouseDevice device) || Gesture is null)
            {
                return false;
            }

            switch(Gesture)
            {
                case nameof(device.LeftButton):
                    return device.LeftButton == MouseButtonState.Pressed;
                case nameof(device.RightButton):
                    return device.RightButton == MouseButtonState.Pressed;
                case nameof(device.MiddleButton):
                    return device.MiddleButton == MouseButtonState.Pressed;
                case nameof(device.XButton1):
                    return device.XButton1 == MouseButtonState.Pressed;
                case nameof(device.XButton2):
                    return device.XButton2 == MouseButtonState.Pressed;
                default:
                    return false;
            }
        }
    }
}
