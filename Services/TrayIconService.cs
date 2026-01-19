using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Hardcodet.Wpf.TaskbarNotification;

namespace OnTop.Services
{
    public class TrayIconService : IDisposable
    {
        private TaskbarIcon _trayIcon;

        public event EventHandler UnpinRequested;
        public event EventHandler ChangeHotkeyRequested;
        public event EventHandler ExitRequested;

        public void Initialize()
        {
            _trayIcon = new TaskbarIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                ToolTipText = "Always On Top - Win+Insert to pin/unpin windows"
            };

            // Create context menu
            var contextMenu = new ContextMenu();

            var unpinItem = new MenuItem { Header = "Unpin Current Window" };
            unpinItem.Click += (s, e) => UnpinRequested?.Invoke(this, EventArgs.Empty);

            var changeHotkeyItem = new MenuItem { Header = "Change Hotkey..." };
            changeHotkeyItem.Click += (s, e) => ChangeHotkeyRequested?.Invoke(this, EventArgs.Empty);

            var separator = new Separator();

            var exitItem = new MenuItem { Header = "Exit" };
            exitItem.Click += (s, e) => ExitRequested?.Invoke(this, EventArgs.Empty);

            contextMenu.Items.Add(unpinItem);
            contextMenu.Items.Add(changeHotkeyItem);
            contextMenu.Items.Add(separator);
            contextMenu.Items.Add(exitItem);

            _trayIcon.ContextMenu = contextMenu;
            _trayIcon.Visibility = Visibility.Visible;
        }

        public void UpdateTooltip(string text)
        {
            if (_trayIcon != null)
            {
                _trayIcon.ToolTipText = text;
            }
        }

        public void Dispose()
        {
            _trayIcon?.Dispose();
        }
    }
}
