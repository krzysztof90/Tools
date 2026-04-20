using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Tools.NativeMethods;

namespace ToolsForms
{
    public static class InputManager
    {
        private static readonly List<char> SendCodesSpecialCharacters = new List<char>()
        {
            '{', '}', '+', '^', '%', '~', '(', ')'
        };

        public static bool InputText(string text, bool native /*, Action unsupportedInputAction*/)
        {
            if (native)
            {
                bool foundAltCodes = true;
                List<List<int>> inputTypes = new List<List<int>>();
                foreach (char c in text)
                {
                    List<int> input = new List<int>();

                    int? altCode = GetAltCode(c);
                    if (altCode == null)
                    {
                        foundAltCodes = false;
                        break;
                    }

                    foreach (char c2 in altCode.ToString())
                        input.Add(Int32.Parse(c2.ToString()));

                    inputTypes.Add(input);
                }

                if (!foundAltCodes)
                    //    unsupportedInputAction?.Invoke();
                    return false;
                else
                {
                    //TODO czy potrzebne?
                    _ = GetForegroundWindow();
                    SendInput(inputTypes);
                }
            }
            else
            {
                //TODO czy potrzebne?
                IntPtr handle = GetForegroundWindow();
                SendKeys(handle, text);
            }

            return true;
        }

        public static void SetActiveWindow(IntPtr windowHandle) => SetForegroundWindow(windowHandle);

        private static (bool shift, bool ctrl, bool lAlt) UnpressKeys()
        {
            //TODO co jeżeli capslock
            //TODO prawy/lewy
            bool pressedShift = (Control.ModifierKeys & Keys.Shift) != 0;
            bool pressedCtrl = (Control.ModifierKeys & Keys.Control) != 0;
            bool pressedLAlt = (Control.ModifierKeys & Keys.Alt) != 0;

            List<INPUT> inputs = new List<INPUT>();
            if (pressedShift)
                inputs.Add(CreateInputScan(SCANCODE_LSHIFT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
            if (pressedCtrl)
                inputs.Add(CreateInputScan(SCANCODE_LCTRL, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
            if (pressedLAlt)
                inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
            Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));

            return (pressedShift, pressedCtrl, pressedLAlt);
        }

        //działa podobnie jak SendInput, czyli tylko jeżeli nie wciśnięty dodatkowo ctrl/shift/alt
        public static void SendKeys(IntPtr windowHandle, string text)
        {
            if (SetForegroundWindow(windowHandle))
            {
                //Thread.Sleep(1000);

                UnpressKeys();

                //TODO co jeżeli wciśnięty shift w czasie wpisywania (pusczony hotkey i jeszcze raz wciśnięty) (wpisują się litery/cyfry z shiftem)
                System.Windows.Forms.SendKeys.Send(ConvertKeysToSendCode(text));

                //TODO nie da się sprawdzić czy jest nadal wciśnięte (przez pierwsze SendInput nie ma nic w Control.ModifierKeys) (SendKeys działa z Sleep?, więc po zakończeniu może być inny stan fizycznego wciśnięcia)

                //if (pressedShift)
                //    inputs.Add(CreateInputScan(SCANCODE_LSHIFT, KEYEVENTF.SCANCODE));
                //if (pressedCtrl)
                //    inputs.Add(CreateInputScan(SCANCODE_LCTRL, KEYEVENTF.SCANCODE));
                //if (pressedLAlt)
                //    inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.SCANCODE));
                //Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));
            }
        }

        private static string ConvertKeysToSendCode(string text)
        {
            string result = String.Empty;
            foreach (char c in text)
                result += ConvertKeyToSendCode(c);
            return result;
        }

        private static string ConvertKeyToSendCode(char character)
        {
            return SendCodesSpecialCharacters.Contains(character) ? $"{{{character}}}" : character.ToString();
        }

        public static int? GetAltCode(char character)
        {
            int characterInt = (int)character;

            if (characterInt <= 127)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.Control)
                    return null;
                return characterInt;
            }

            int ocp;
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Nls\CodePage"))
                ocp = Int32.Parse((string)key.GetValue("OEMCP"));

            Encoding gacEUnic = Encoding.GetEncoding(1200);
            Encoding gacET437 = Encoding.GetEncoding(437);
            Encoding gacETarg = Encoding.GetEncoding(ocp);
            byte[] gacAChar = gacEUnic.GetBytes(new char[] { character });
            byte[] gacPInto = Encoding.Convert(gacEUnic, gacETarg, gacAChar);
            byte[] gacPFrom = Encoding.Convert(gacETarg, gacEUnic, gacPInto);
            byte[] gacPI437 = Encoding.Convert(gacEUnic, gacET437, gacAChar);
            if (gacPInto[0] >= 32 && gacEUnic.GetString(gacPFrom) != character.ToString())
                return null;

            int ooCode = 0;
            for (int i = 0; i < gacPInto.Length; i++)
                ooCode += gacPInto[gacPInto.Length - 1 - i] * (int)Math.Pow(256, i);
            byte ooCode2 = gacPI437[0];

            if (ooCode == ooCode2 || ooCode2 >= 32)
                return ooCode;
            else
                return ooCode2;
        }

        private static int ConvertNumPad2ScanCode(int numpad)
        {
            switch (numpad)
            {
                case 0: return 82;
                case 1: return 79;
                case 2: return 80;
                case 3: return 81;
                case 4: return 75;
                case 5: return 76;
                case 6: return 77;
                case 7: return 71;
                case 8: return 72;
                case 9: return 73;
                default: throw new ArgumentException();
            }
        }

        private static INPUT CreateInputVk(int key, KEYEVENTF keyEvent)
        {
            INPUT input = new INPUT();
            input.Type = 1;
            input.Data.Keyboard = new KEYBDINPUT()
            {
                Vk = (ushort)key,
                Scan = 0,
                Flags = (uint)keyEvent,
                Time = 0,
                ExtraInfo = IntPtr.Zero,
            };

            return input;
        }

        private static INPUT CreateInputScan(int key, KEYEVENTF keyEvent)
        {
            INPUT input = new INPUT();
            input.Type = 1;
            input.Data.Keyboard = new KEYBDINPUT()
            {
                Vk = 0,
                Scan = (ushort)key,
                Flags = (uint)keyEvent,
                Time = 0,
                ExtraInfo = IntPtr.Zero,
            };

            return input;
        }

        //private static void SendInput(List<List<int>> inputTypes)
        //{
        //TODO co jeżeli capslock
        //    //TODO prawy/lewy
        //    bool pressedShift = (Control.ModifierKeys & Keys.Shift) != 0;
        //    bool pressedCtrl = (Control.ModifierKeys & Keys.Control) != 0;
        //    bool pressedLAlt = (Control.ModifierKeys & Keys.Alt) != 0;

        //    List<INPUT> inputs = new List<INPUT>();

        //    if (pressedShift)
        //        inputs.Add(CreateInputScan(SCANCODE_LSHIFT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
        //    if (pressedCtrl)
        //        inputs.Add(CreateInputScan(SCANCODE_LCTRL, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
        //    if (pressedLAlt)
        //        inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));

        //    foreach (List<int> inputType in inputTypes)
        //    {
        //        inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.SCANCODE));

        //        foreach (int input in inputType)
        //        {
        //            inputs.Add(CreateInputScan(ConvertNumPad2ScanCode(input), KEYEVENTF.SCANCODE));
        //            inputs.Add(CreateInputScan(ConvertNumPad2ScanCode(input), KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
        //        }

        //        inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
        //    }

        //    if (pressedShift)
        //        inputs.Add(CreateInputScan(SCANCODE_LSHIFT, KEYEVENTF.SCANCODE));
        //    if (pressedCtrl)
        //        inputs.Add(CreateInputScan(SCANCODE_LCTRL, KEYEVENTF.SCANCODE));
        //    if (pressedLAlt)
        //        inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.SCANCODE));

        //    //stary keepass z githuba tego używa
        //    Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));
        //}
        //private static void SendInput(List<List<int>> inputTypes)
        //{
        //    Thread.Sleep(1000);

        //    //for(int i= 0; i<3; i++)
        //    foreach (List<int> inputType in inputTypes)
        //    {
        //        Thread.Sleep(10);

        //        List<INPUT> inputs = new List<INPUT>();
        //        //inputs.Add(CreateInputVk(79, 0));
        //        inputs.Add(CreateInputVk((int)Keys.O, 0));
        //        inputs.Add(CreateInputVk((int)Keys.O, KEYEVENTF.KEYUP));

        //        //inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
        //        Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));
        //    }
        //}
        private static void SendInput(List<List<int>> inputTypes)
        {
            UnpressKeys();

            //var a = Control.ModifierKeys;

            foreach (List<int> inputType in inputTypes)
            {
                //TODO dlaczego to jest potrzebne? Bez tego po około dwóch znakach czeka na ruszenie myszką/wciśnięcie czegoś na klawiaturze
                //TODO jaki czas dobry? 1 milisekunda czasem nie działa; 10 raczej działa
                //TODO co jeżeli wciśnięty shift w czasie wpisywania (pusczony hotkey i jeszcze raz wciśnięty) (przerywa się wpisywanie, wciska się alt+shift)
                Thread.Sleep(10);

                List<INPUT> inputs = new List<INPUT>();

                inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.SCANCODE));

                foreach (int input in inputType)
                {
                    inputs.Add(CreateInputScan(ConvertNumPad2ScanCode(input), KEYEVENTF.SCANCODE));
                    inputs.Add(CreateInputScan(ConvertNumPad2ScanCode(input), KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));
                }

                inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.KEYUP | KEYEVENTF.SCANCODE));

                Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));
            }

            //TODO nie da się sprawdzić czy jest nadal wciśnięte (przez pierwsze SendInput nie ma nic w Control.ModifierKeys) (pozbycie się problemu z Sleep by pomogło)

            //inputs = new List<INPUT>();
            ////if (pressedShift)
            //if ((Control.ModifierKeys & Keys.Shift) != 0)
            //    inputs.Add(CreateInputScan(SCANCODE_LSHIFT, KEYEVENTF.SCANCODE));
            ////if (pressedCtrl)
            //if ((Control.ModifierKeys & Keys.Control) != 0)
            //    inputs.Add(CreateInputScan(SCANCODE_LCTRL, KEYEVENTF.SCANCODE));
            ////if (pressedLAlt)
            //if ((Control.ModifierKeys & Keys.Alt) != 0)
            //    inputs.Add(CreateInputScan(SCANCODE_ALT, KEYEVENTF.SCANCODE));
            //Tools.NativeMethods.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(INPUT)));
        }

        //działa ale nie wiadomo jak rozróżnić aktywną kontrolkę
        public static List<IntPtr> GetAllChildHandles(IntPtr _MainHandle)
        {
            List<IntPtr> childHandles = new List<IntPtr>();

            GCHandle gcChildhandlesList = GCHandle.Alloc(childHandles);
            IntPtr pointerChildHandlesList = GCHandle.ToIntPtr(gcChildhandlesList);

            try
            {
                EnumWindowProc childProc = new EnumWindowProc(EnumWindow);
                //TODO zagnieżdżone
                Tools.NativeMethods.EnumChildWindows(_MainHandle, childProc, pointerChildHandlesList);
            }
            finally
            {
                gcChildhandlesList.Free();
            }

            return childHandles;
        }

        private static bool EnumWindow(IntPtr hWnd, IntPtr lParam)
        {
            GCHandle gcChildhandlesList = GCHandle.FromIntPtr(lParam);

            if (gcChildhandlesList == null || gcChildhandlesList.Target == null)
            {
                return false;
            }

            List<IntPtr> childHandles = gcChildhandlesList.Target as List<IntPtr>;
            childHandles.Add(hWnd);

            return true;
        }

        //działa ale nie wiadomo jak rozróżnić aktywną kontrolkę
        public static void SetText(IntPtr hWnd, string text)
        {
            SendMessage(hWnd, WM_SETTEXT, 0, text);
        }

        //public static string GetControlText(IntPtr hWnd)
        //{
        //    // Get the size of the string required to hold the window title (including trailing null.) 
        //    Int32 titleSize = SendMessage((int)hWnd, WM_GETTEXTLENGTH, 0, 0).ToInt32();

        //    // If titleSize is 0, there is no title so return an empty string (or null)
        //    if (titleSize == 0)
        //        return String.Empty;

        //    StringBuilder title = new StringBuilder(titleSize + 1);

        //    SendMessage(hWnd, (int)WM_GETTEXT, title.Capacity, title);

        //    return title.ToString();
        //}

        //public static Option<ActiveWindowModel> GetActiveWindowTitle()
        //{
        //    const int nChars = 256;
        //    StringBuilder Buff = new StringBuilder(nChars);
        //    IntPtr handle = GetForegroundWindow();

        //    if (GetWindowText(handle, Buff, nChars) > 0)
        //        return Option<ActiveWindowModel>.Some(ActiveWindowModel.Create(handle, Buff.ToString()));

        //    return Option<ActiveWindowModel>.None();
        //}

        //public static void SetText(IntPtr handle)
        //{
        //    List<IntPtr> s = GetAllChildHandles(handle);
        //    foreach (IntPtr test in s)
        //    {
        //        SetText(test, "text");

        //        const int nChars = 256;
        //        StringBuilder Buff = new StringBuilder(nChars);

        //        if (GetWindowText(handle, Buff, nChars) > 0)
        //        {
        //            var a = Buff.ToString();
        //        }
        //        if (GetWindowText(test, Buff, nChars) > 0)
        //        {
        //            var a = Buff.ToString();
        //        }
        //    }
        //}

        //public static void SetText(IntPtr handle, int keyCode)
        //{
        //    //PostMessage(handle, WM_KEYDOWN, keyCode, 0);
        //    PostMessage(handle, WM_SYSKEYDOWN, keyCode, 0);
        //}

        //public static void SetText(IntPtr handle, int keyCode)
        //{
        //    //PostMessage(handle, WM_KEYDOWN, keyCode, 0);
        //    //PostMessage(handle, WM_CHAR, keyCode, 0);
        //    SendMessage(handle, WM_CHAR, (uint)keyCode, 0);
        //SendMessage(handle, WM_CHAR, (uint)keyCode, 1);
        //SendMessage(handle, (int)WM_KEYDOWN, (uint)keyCode, (uint)0);
        //}

        //public static void SetText(IntPtr handle, char c)
        //{
        //    IntPtr val = new IntPtr((Int32)c);

        //    //PostMessage(handle, WM_KEYDOWN, val, new IntPtr(0));
        //    PostMessage(handle, WM_CHAR, val, new IntPtr(0));
        //    //PostMessage(handle, WM_KEYUP, val, new IntPtr(0));

        //    //PostMessage(handle, WM_KEYDOWN, new IntPtr(VK_RETURN), new IntPtr(0));
        //    //PostMessage(handle, WM_KEYUP, new IntPtr(VK_RETURN), new IntPtr(0));
        //}
    }

    public enum InputKeyModifier
    {
        Upper,
        Alt
    }
}
