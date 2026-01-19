using System;
using System.Collections.Generic;
using System.Text;
using OnTop.Win32;

namespace OnTop.Services
{
    public class WindowPinService
    {
        private readonly HashSet<IntPtr> _pinnedWindows = new HashSet<IntPtr>();

        public bool IsWindowPinned(IntPtr hwnd)
        {
            return _pinnedWindows.Contains(hwnd);
        }

        public bool ToggleWindowPin(IntPtr hwnd, out string windowTitle)
        {
            windowTitle = GetWindowTitle(hwnd);

            if (_pinnedWindows.Contains(hwnd))
            {
                // Unpin
                UnpinWindow(hwnd);
                return false;
            }
            else
            {
                // Pin
                PinWindow(hwnd);
                return true;
            }
        }

        public void PinWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;

            NativeMethods.SetWindowPos(hwnd, NativeMethods.HWND_TOPMOST,
                0, 0, 0, 0, NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE);

            _pinnedWindows.Add(hwnd);
        }

        public void UnpinWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;

            NativeMethods.SetWindowPos(hwnd, NativeMethods.HWND_NOTOPMOST,
                0, 0, 0, 0, NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE);

            _pinnedWindows.Remove(hwnd);
        }

        public void UnpinCurrentWindow()
        {
            IntPtr hwnd = NativeMethods.GetForegroundWindow();
            if (hwnd != IntPtr.Zero && _pinnedWindows.Contains(hwnd))
            {
                UnpinWindow(hwnd);
            }
        }

        public void UnpinAllWindows()
        {
            var windows = new List<IntPtr>(_pinnedWindows);
            foreach (var hwnd in windows)
            {
                UnpinWindow(hwnd);
            }
        }

        public string GetWindowTitle(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
                return "Unknown Window";

            int length = NativeMethods.GetWindowTextLength(hwnd);
            if (length == 0)
                return "Untitled Window";

            var builder = new StringBuilder(length + 1);
            NativeMethods.GetWindowText(hwnd, builder, builder.Capacity);

            string title = builder.ToString();
            return string.IsNullOrWhiteSpace(title) ? "Untitled Window" : title;
        }

        public int GetPinnedWindowCount()
        {
            return _pinnedWindows.Count;
        }
    }
}
