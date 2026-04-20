//from https://stackoverflow.com/questions/2450373/set-global-hotkeys-using-c-sharp
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static Tools.NativeMethods;

namespace ToolsForms
{
    public class HotKeyManagerOld : IDisposable
    {
        private readonly List<HotKeyOld> hotKeys;

        /// <summary>
        /// Użycie: przypisać obiekt do zmiennej, która nie zostanie sprzątnięta
        /// </summary>
        public HotKeyManagerOld()
        {
            hotKeys = new List<HotKeyOld>();
        }

        public void Dispose()
        {
            foreach (HotKeyOld hotKey in hotKeys)
                hotKey.Dispose();
        }

        public void RegisterHotKey(ModKeys modifier, Keys key, Action<HotKeyPressEventArgsOld> keyPressAction)
        {
            hotKeys.Add(new HotKeyOld(modifier, key, keyPressAction));
        }
    }

    public class HotKeyOld : IDisposable
    {
        /// <summary>
        /// Represents the window that is used internally to get the messages.
        /// </summary>
        private class HotKeyWindow : NativeWindow, IDisposable
        {
            public HotKeyWindow()
            {
                // create the handle for the window.
                this.CreateHandle(new CreateParams());
            }

            /// <summary>
            /// Overridden to get the notifications.
            /// </summary>
            /// <param name="m"></param>
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == Tools.NativeMethods.WM_HOTKEY)
                {
                    Keys key = (Keys)(((int)m.LParam >> 16) & 0xFFFF);
                    ModKeys modifier = (ModKeys)((int)m.LParam & 0xFFFF);

                    KeyPress?.Invoke(new HotKeyPressEventArgsOld(modifier, key));
                }
            }

            public event Action<HotKeyPressEventArgsOld> KeyPress;

            public void Dispose()
            {
                this.DestroyHandle();
            }
        }

        private readonly HotKeyWindow window = new HotKeyWindow();

        public HotKeyOld(ModKeys modifier, Keys key, Action<HotKeyPressEventArgsOld> keyPressAction)
        {
            window.KeyPress += keyPressAction;

            //TODO return information and allow by button to try again
            //if (!
            RegisterHotKey(window.Handle, 1, (uint)modifier, (uint)key)
            ;
            //)
            //e.g. in case other application has registered
        }

        public void Dispose()
        {
            UnregisterHotKey(window.Handle, 1);

            window.Dispose();
        }
    }

    public class HotKeyPressEventArgsOld : EventArgs
    {
        public ModKeys Modifier { get; }
        public Keys Key { get; }

        internal HotKeyPressEventArgsOld(ModKeys modifier, Keys key)
        {
            Modifier = modifier;
            Key = key;
        }
    }

}
