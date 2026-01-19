using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Interop;
using OnTop.Models;
using OnTop.Win32;

namespace OnTop.Services
{
    public class GlobalHotkeyService : IDisposable
    {
        private const int HOTKEY_ID = 9000;
        private IntPtr _windowHandle;
        private HotkeyInfo _currentHotkey;
        private HwndSource _source;

        public event EventHandler HotkeyPressed;

        public HotkeyInfo CurrentHotkey => _currentHotkey;

        public bool Initialize(IntPtr windowHandle, HotkeyInfo hotkey)
        {
            _windowHandle = windowHandle;
            _currentHotkey = hotkey;

            // Register the hotkey
            if (!RegisterCurrentHotkey())
            {
                return false;
            }

            // Hook into Windows message loop
            _source = HwndSource.FromHwnd(_windowHandle);
            if (_source != null)
            {
                _source.AddHook(WndProc);
            }

            return true;
        }

        public bool ChangeHotkey(HotkeyInfo newHotkey)
        {
            // Unregister old hotkey
            UnregisterCurrentHotkey();

            // Try to register new hotkey
            _currentHotkey = newHotkey;
            bool success = RegisterCurrentHotkey();

            if (!success)
            {
                // If failed, revert to default
                _currentHotkey = new HotkeyInfo(NativeMethods.MOD_WIN, NativeMethods.VK_INSERT);
                RegisterCurrentHotkey();
                return false;
            }

            return true;
        }

        private bool RegisterCurrentHotkey()
        {
            return NativeMethods.RegisterHotKey(_windowHandle, HOTKEY_ID,
                _currentHotkey.Modifiers, _currentHotkey.VirtualKey);
        }

        private void UnregisterCurrentHotkey()
        {
            NativeMethods.UnregisterHotKey(_windowHandle, HOTKEY_ID);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY)
            {
                if (wParam.ToInt32() == HOTKEY_ID)
                {
                    HotkeyPressed?.Invoke(this, EventArgs.Empty);
                    handled = true;
                }
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_source != null)
            {
                _source.RemoveHook(WndProc);
            }

            UnregisterCurrentHotkey();
        }
    }
}
