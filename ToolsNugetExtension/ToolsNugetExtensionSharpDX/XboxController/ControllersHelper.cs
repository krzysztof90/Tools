using SharpDX.XInput;
using System;
using System.Collections.Generic;
using System.Linq;
using Tools.Enums;

namespace ToolsNugetExtensionSharpDX.XboxController
{
    public class ControllersHelper
    {
        readonly List<ControllerHelper> controllers;

        private readonly System.Windows.Forms.Timer controllersTimer;

        public int ControllersTimerInterval
        {
            get => controllersTimer.Interval;
            set => controllersTimer.Interval = value;
        }

        public event ControllerKeyEventHandler ControllerKeyDownMain
        {
            add
            {
                foreach (ControllerHelper controller in controllers)
                    controller.KeyDownMain += value;
            }
            remove
            {
                foreach (ControllerHelper controller in controllers)
                    controller.KeyDownMain -= value;
            }
        }
        public event ControllerKeyEventHandler ControllerKeyUpMain
        {
            add
            {
                foreach (ControllerHelper controller in controllers)
                    controller.KeyUpMain += value;
            }
            remove
            {
                foreach (ControllerHelper controller in controllers)
                    controller.KeyUpMain -= value;
            }
        }

        public ControllersHelper()
        {
            controllers = new List<ControllerHelper>()
            {
                new ControllerHelper(UserIndex.One),
                new ControllerHelper(UserIndex.Two)
            };

            controllersTimer = new System.Windows.Forms.Timer();
            ControllersTimerInterval = 10;
            controllersTimer.Tick += (object sender, EventArgs e) =>
             {
                 foreach (ControllerHelper controller in controllers)
                 {
                     if (controller.IsConnected)
                     {
                         controller.RefreshGamepadState();
                     }
                 }
             };

            RestoreKeyEvents();
        }

        public void SuppressKeyEvents()
        {
            controllersTimer.Stop();
        }

        public void RestoreKeyEvents()
        {
            controllersTimer.Start();
        }

        public void Vibrate(UserIndex index, LeftRight side)
        {
            controllers.First(c => c.UserIndex == index).Vibrate(side, 50);
        }

    }
}
