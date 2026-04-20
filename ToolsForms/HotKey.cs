//from https://stackoverflow.com/questions/2450373/set-global-hotkeys-using-c-sharp
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static Tools.NativeMethods;

namespace ToolsForms
{
    public class HotKeyManager : IDisposable
    {
        public Action<HotKeyPressEventArgs> KeyPressAction { get; private set; }

        private (IntPtr hwnd, int id) hotKeyId;

        public HotKeyManager(Action<HotKeyPressEventArgs> keyPressAction)
        {
            KeyPressAction = keyPressAction;
        }

        public void Dispose()
        {
            UnregisterHotKey();
        }

        public void RegisterHotKey(ModKeys modifier, Keys key)
        {
            UnregisterHotKey();

            HotKey hotKey = new HotKey(modifier, key, KeyPressAction);
            hotKey.Register();
            hotKeyId = (hotKey.Hwnd, hotKey.Id);

            //w HotKeyManagerOld bez tego hot key "przepadał", czyli został przejęty + nie wywoływał się. Dobrze działa, jeżeli na Form1, ale na VPNControl nie (jeżeli obiekt HotKeyManager nie kończył się w scope tylko był np. polem). Teraz działa normalnie?
            //TODO teraz problem, bo po użyciu tego gdziekolwiek (albo po jakimś czasie) wyrejestrowuje się
            //GC.Collect();
        }

        public void UnregisterHotKey()
        {
            if (hotKeyId != default)
                HotKey.Unregister(hotKeyId.hwnd, hotKeyId.id);
            hotKeyId = default;
        }

        public static (ModKeys modifier, Keys key) ConvertKeysToModKeysAndKeys(Keys key)
        {
            ModKeys modifier = 0;
            Keys keyCode = key;

            Dictionary<Keys, ModKeys> modKeysMap = new Dictionary<Keys, ModKeys>()
            {
                [Keys.Alt] = ModKeys.Alt,
                [Keys.Control] = ModKeys.Control,
                [Keys.Shift] = ModKeys.Shift,
                [Keys.LWin] = ModKeys.Win,
                [Keys.RWin] = ModKeys.Win
            };

            foreach (KeyValuePair<Keys, ModKeys> m in modKeysMap)
            {
                if ((key & m.Key) == m.Key)
                {
                    modifier |= m.Value;
                    keyCode &= ~m.Key;
                }
            }

            //var l = Enum.GetValues(typeof(Keys))
            // .Cast<Keys>()
            // .Where(e => key.HasFlag(e))
            // .ToList();

            ////ulong flag = 1;
            //List<Keys> result = new List<Keys>();
            //foreach (Keys r in Enum.GetValues(typeof(Keys)))
            //{
            //    if ((key & r) == r)
            //    {
            //        //ulong bits = Convert.ToUInt64(r);
            //        //while (flag < bits)
            //        //{
            //        //    flag <<= 1;
            //        //}

            //        //if (flag == bits && key.HasFlag(r as Enum))

            //        result.Add(r);
            //    }
            //}

            return (modifier, keyCode);
        }
    }

    public class HotKey : IDisposable
    {
        public static int id;

        /// <summary>
        /// Represents the window that is used internally to get the messages.
        /// </summary>
        private class HotKeyWindow : NativeWindow, IDisposable
        {
            public HotKeyWindow()
            {
                // create the handle for the window.
                CreateParams createParams = new CreateParams();
                this.CreateHandle(createParams);
                //GC.KeepAlive(c);
                //GC.KeepAlive(this);
            }

            //private HwndSourceHook _hook;

            //public void a()
            //{
            //    HwndSource source = HwndSource.FromHwnd(this.Handle);
            //    _hook = WndProc;
            //    source.AddHook(_hook);
            //}

            /// <summary>
            /// Overridden to get the notifications.
            /// </summary>
            /// <param name="m"></param>
            //private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == Tools.NativeMethods.WM_HOTKEY)
                {
                    Keys key = (Keys)(((int)m.LParam >> 16) & 0xFFFF);
                    ModKeys modifier = (ModKeys)((int)m.LParam & 0xFFFF);

                    KeyPress?.Invoke(new HotKeyPressEventArgs(modifier, key));
                }
            }

            public event Action<HotKeyPressEventArgs> KeyPress;

            public void Dispose()
            {
                this.DestroyHandle();
            }
        }

        private HotKeyWindow window;

        public ModKeys Modifier { get; private set; }
        public Keys Key { get; private set; }
        public Action<HotKeyPressEventArgs> KeyPressAction { get; private set; }

        public int Id { get; private set; }
        public IntPtr Hwnd => window.Handle;

        public HotKey(ModKeys modifier, Keys key, Action<HotKeyPressEventArgs> keyPressAction)
        {
            Modifier = modifier;
            Key = key;
            KeyPressAction = keyPressAction;
        }

        public void Dispose()
        {
            Unregister(Hwnd, Id);

            window?.Dispose();
        }

        public void Register()
        {
            window = new HotKeyWindow();
            window.KeyPress += KeyPressAction;
            //window.a();

            id++;
            Id = id;
            //Id = 1;

            //TODO return information and allow by button to try again
            //if (!
            RegisterHotKey(Hwnd, Id, (uint)Modifier, (uint)Key);
            //)
            //e.g. in case other application has registered

            //GC.Collect();

            //GC.KeepAlive(window);
            //GC.KeepAlive(this);
        }

        public static void Unregister(IntPtr hwnd, int id)
        {
            UnregisterHotKey(hwnd, id);
        }
    }

    public class HotKeyPressEventArgs : EventArgs
    {
        public ModKeys Modifier { get; }
        public Keys Key { get; }

        public HotKeyPressEventArgs(ModKeys modifier, Keys key)
        {
            Modifier = modifier;
            Key = key;
        }
    }

}
