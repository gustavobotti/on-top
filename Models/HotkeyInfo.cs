using System;
using System.Collections.Generic;
using System.Text;

namespace OnTop.Models
{
    public class HotkeyInfo
    {
        public uint Modifiers { get; set; }
        public uint VirtualKey { get; set; }

        public HotkeyInfo(uint modifiers, uint virtualKey)
        {
            Modifiers = modifiers;
            VirtualKey = virtualKey;
        }

        public string GetDisplayName()
        {
            var parts = new System.Collections.Generic.List<string>();

            if ((Modifiers & Win32.NativeMethods.MOD_WIN) != 0)
                parts.Add("Win");
            if ((Modifiers & Win32.NativeMethods.MOD_CONTROL) != 0)
                parts.Add("Ctrl");
            if ((Modifiers & Win32.NativeMethods.MOD_ALT) != 0)
                parts.Add("Alt");
            if ((Modifiers & Win32.NativeMethods.MOD_SHIFT) != 0)
                parts.Add("Shift");

            parts.Add(GetKeyName(VirtualKey));

            return string.Join(" + ", parts);
        }

        private string GetKeyName(uint vk)
        {
            return vk switch
            {
                Win32.NativeMethods.VK_INSERT => "Insert",
                Win32.NativeMethods.VK_DELETE => "Delete",
                Win32.NativeMethods.VK_HOME => "Home",
                Win32.NativeMethods.VK_END => "End",
                Win32.NativeMethods.VK_PAGEUP => "PageUp",
                Win32.NativeMethods.VK_PAGEDOWN => "PageDown",
                _ => $"Key{vk}"
            };
        }
    }
}
