using System;
using Tools.Enums;

namespace ToolsNugetExtensionSharpDX.XboxController
{
    public enum ControllerKeys
    {
        A,
        B,
        X,
        Y,
        LeftShoulder,
        RightShoulder,
        Back,
        Start,
        LeftThumb,
        RightThumb,
        Up,
        Down,
        Left,
        Right,
        LeftThumbX,
        LeftThumbY,
        RightThumbX,
        RightThumbY,
        LeftTrigger,
        RightTrigger
    }

    public static class ControllerKeysTools
    {
        public static LeftRight GetControllerSide(ControllerKeys keys)
        {
            switch (keys)
            {
                case ControllerKeys.A:
                    return LeftRight.Right;
                case ControllerKeys.B:
                    return LeftRight.Right;
                case ControllerKeys.X:
                    return LeftRight.Right;
                case ControllerKeys.Y:
                    return LeftRight.Right;
                case ControllerKeys.LeftShoulder:
                    return LeftRight.Left;
                case ControllerKeys.RightShoulder:
                    return LeftRight.Right;
                case ControllerKeys.Back:
                    return LeftRight.Left;
                case ControllerKeys.Start:
                    return LeftRight.Right;
                case ControllerKeys.LeftThumb:
                    return LeftRight.Left;
                case ControllerKeys.RightThumb:
                    return LeftRight.Right;
                case ControllerKeys.Up:
                    return LeftRight.Left;
                case ControllerKeys.Down:
                    return LeftRight.Left;
                case ControllerKeys.Left:
                    return LeftRight.Left;
                case ControllerKeys.Right:
                case ControllerKeys.LeftThumbX:
                    return LeftRight.Left;
                case ControllerKeys.LeftThumbY:
                    return LeftRight.Left;
                case ControllerKeys.RightThumbX:
                    return LeftRight.Right;
                case ControllerKeys.RightThumbY:
                    return LeftRight.Right;
                case ControllerKeys.LeftTrigger:
                    return LeftRight.Left;
                case ControllerKeys.RightTrigger:
                    return LeftRight.Right;
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
