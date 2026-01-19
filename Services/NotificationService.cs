using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Toolkit.Uwp.Notifications;

namespace OnTop.Services
{
    public class NotificationService
    {
        private const string AppId = "AlwaysOnTopApp";

        public void ShowPinnedNotification(string windowTitle)
        {
            ShowNotification($"Window '{windowTitle}' is locked on top!", "🔒 Pinned");
        }

        public void ShowUnpinnedNotification(string windowTitle)
        {
            ShowNotification($"Window '{windowTitle}' is unlocked from top", "🔓 Unpinned");
        }

        public void ShowHotkeyChangedNotification(string newHotkey)
        {
            ShowNotification($"Hotkey changed to: {newHotkey}", "⌨️ Hotkey Updated");
        }

        public void ShowErrorNotification(string message)
        {
            ShowNotification(message, "❌ Error");
        }

        private void ShowNotification(string message, string title)
        {
            try
            {
                new ToastContentBuilder()
                    .AddText(title)
                    .AddText(message)
                    .Show();
            }
            catch (Exception ex)
            {
                // Fallback: If toast notifications fail, we could log or use a simple message box
                System.Diagnostics.Debug.WriteLine($"Notification failed: {ex.Message}");
            }
        }
    }
}
