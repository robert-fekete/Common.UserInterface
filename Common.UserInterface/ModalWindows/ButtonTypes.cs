using System;

namespace Common.UserInterface.ModalWindows
{
    [Flags]
    public enum ButtonTypes
    {
        None = 0,
        OkButton = 1,
        CancelButton = 2,
        OkCancelButtons = OkButton | CancelButton,
    }
}
