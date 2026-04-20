using SharpDX.XInput;
using System;
using System.Drawing;
using Tools.Enums;

namespace ToolsNugetExtensionSharpDX.XboxController
{
    public class ControllerHelper
    {
        public UserIndex UserIndex { get; private set; }

        readonly Controller controller;
        Gamepad gamepad;

        public bool IsConnected => controller.IsConnected;

        public event ControllerKeyEventHandler KeyDownMain;
        public event ControllerKeyEventHandler KeyUpMain;

        private bool buttonAPressed;
        public bool ButtonAPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.A);
        private bool buttonBPressed;
        public bool ButtonBPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.B);
        private bool buttonXPressed;
        public bool ButtonXPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.X);
        private bool buttonYPressed;
        public bool ButtonYPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.Y);
        private bool buttonLeftShoulderPressed;
        public bool ButtonLeftShoulderPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.LeftShoulder);
        private bool buttonRightShoulderPressed;
        public bool ButtonRightShoulderPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.RightShoulder);
        private bool buttonBackPressed;
        public bool ButtonBackPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.Back);
        private bool buttonStartPressed;
        public bool ButtonStartPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.Start);
        private bool buttonLeftThumbPressed;
        public bool ButtonLeftThumbPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.LeftThumb);
        private bool buttonRightThumbPressed;
        public bool ButtonRightThumbPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.RightThumb);
        private bool buttonUpPressed;
        public bool ButtonUpPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadUp);
        private bool buttonDownPressed;
        public bool ButtonDownPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadDown);
        private bool buttonLeftPressed;
        public bool ButtonLeftPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadLeft);
        private bool buttonRightPressed;
        public bool ButtonRightPressed => gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadRight);
        private bool leftThumbXPressed;
        private bool leftThumbYPressed;
        public Point LeftThumb => new Point(
            (Math.Abs((int)gamepad.LeftThumbX) < Gamepad.LeftThumbDeadZone) ? 0 : (int)((double)gamepad.LeftThumbX / short.MinValue * -100),
            (Math.Abs((int)gamepad.LeftThumbY) < Gamepad.LeftThumbDeadZone) ? 0 : (int)((double)gamepad.LeftThumbY / short.MaxValue * 100));
        private bool rightThumbXPressed;
        private bool rightThumbYPressed;
        public Point RightThumb => new Point(
            (Math.Abs((int)gamepad.RightThumbX) < Gamepad.RightThumbDeadZone) ? 0 : (int)((double)gamepad.RightThumbX / short.MinValue * -100),
            (Math.Abs((int)gamepad.RightThumbY) < Gamepad.RightThumbDeadZone) ? 0 : (int)((double)gamepad.RightThumbY / short.MaxValue * 100));
        private bool leftTriggerPressed;
        public int LeftTrigger => (int)((double)gamepad.LeftTrigger / 255 * 100);
        private bool rightTriggerPressed;
        public int RightTrigger => (int)((double)gamepad.RightTrigger / 255 * 100);

        public ControllerHelper(UserIndex userIndex)
        {
            UserIndex = userIndex;
            controller = new Controller(UserIndex);
        }

        public void RefreshGamepadState()
        {
            gamepad = controller.GetState().Gamepad;
            CheckPressedButton(ref buttonAPressed, ButtonAPressed, ControllerKeys.A);
            CheckPressedButton(ref buttonBPressed, ButtonBPressed, ControllerKeys.B);
            CheckPressedButton(ref buttonXPressed, ButtonXPressed, ControllerKeys.X);
            CheckPressedButton(ref buttonYPressed, ButtonYPressed, ControllerKeys.Y);
            CheckPressedButton(ref buttonLeftShoulderPressed, ButtonLeftShoulderPressed, ControllerKeys.LeftShoulder);
            CheckPressedButton(ref buttonRightShoulderPressed, ButtonRightShoulderPressed, ControllerKeys.RightShoulder);
            CheckPressedButton(ref buttonBackPressed, ButtonBackPressed, ControllerKeys.Back);
            CheckPressedButton(ref buttonStartPressed, ButtonStartPressed, ControllerKeys.Start);
            CheckPressedButton(ref buttonLeftThumbPressed, ButtonLeftThumbPressed, ControllerKeys.LeftThumb);
            CheckPressedButton(ref buttonRightThumbPressed, ButtonRightThumbPressed, ControllerKeys.RightThumb);
            CheckPressedButton(ref buttonUpPressed, ButtonUpPressed, ControllerKeys.Up);
            CheckPressedButton(ref buttonDownPressed, ButtonDownPressed, ControllerKeys.Down);
            CheckPressedButton(ref buttonLeftPressed, ButtonLeftPressed, ControllerKeys.Left);
            CheckPressedButton(ref buttonRightPressed, ButtonRightPressed, ControllerKeys.Right);
            CheckPressedButton(ref leftThumbXPressed, LeftThumb.X != 0, ControllerKeys.LeftThumbX);
            CheckPressedButton(ref leftThumbYPressed, LeftThumb.Y != 0, ControllerKeys.LeftThumbY);
            CheckPressedButton(ref rightThumbXPressed, RightThumb.X != 0, ControllerKeys.RightThumbX);
            CheckPressedButton(ref rightThumbYPressed, RightThumb.Y != 0, ControllerKeys.RightThumbY);
            CheckPressedButton(ref leftTriggerPressed, LeftTrigger != 0, ControllerKeys.LeftTrigger);
            CheckPressedButton(ref rightTriggerPressed, RightTrigger != 0, ControllerKeys.RightTrigger);
        }

        private void CheckPressedButton(ref bool value, bool newValue, ControllerKeys input)
        {
            if (value != newValue)
            {
                value = newValue;
                if (!value)
                    KeyUpMain?.Invoke(new ControllerInput(UserIndex, input));
            }
            if (value)
                KeyDownMain?.Invoke(new ControllerInput(UserIndex, input));
        }

        public void Vibrate(LeftRight side, int power)
        {
            if (IsConnected)
                controller.SetVibration(new Vibration() { LeftMotorSpeed = ((ushort)(side == LeftRight.Left ? ushort.MaxValue * power / 100 : 0)), RightMotorSpeed = ((ushort)(side == LeftRight.Right ? ushort.MaxValue * power / 100 : 0)) });
        }
    }
}
