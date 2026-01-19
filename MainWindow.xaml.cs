using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OnTop.Models;
using OnTop.Services;
using OnTop.Win32;

namespace OnTop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GlobalHotkeyService _hotkeyService;
        private WindowPinService _pinService;
        private NotificationService _notificationService;
        private TrayIconService _trayService;

        public MainWindow()
        {
            InitializeComponent();

            // Hide the main window - we only use the system tray
            this.ShowInTaskbar = false;
            this.WindowState = WindowState.Minimized;
            this.Visibility = Visibility.Hidden;

            // Initialize services
            _pinService = new WindowPinService();
            _notificationService = new NotificationService();
            _trayService = new TrayIconService();
            _hotkeyService = new GlobalHotkeyService();

            // Setup tray icon
            _trayService.Initialize();
            _trayService.UnpinRequested += OnUnpinRequested;
            _trayService.ChangeHotkeyRequested += OnChangeHotkeyRequested;
            _trayService.ExitRequested += OnExitRequested;

            // Wait for window to be loaded to get the handle
            this.Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Get window handle
            var helper = new WindowInteropHelper(this);
            IntPtr handle = helper.Handle;

            // Initialize hotkey service with default hotkey (Win+Insert)
            var defaultHotkey = new HotkeyInfo(NativeMethods.MOD_WIN, NativeMethods.VK_INSERT);

            if (!_hotkeyService.Initialize(handle, defaultHotkey))
            {
                MessageBox.Show(
                    "Failed to register hotkey Win+Insert. It may be in use by another application.",
                    "Hotkey Registration Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            else
            {
                _hotkeyService.HotkeyPressed += OnHotkeyPressed;
            }
        }

        private void OnHotkeyPressed(object sender, EventArgs e)
        {
            // Get the currently focused window
            IntPtr foregroundWindow = NativeMethods.GetForegroundWindow();

            if (foregroundWindow == IntPtr.Zero)
            {
                _notificationService.ShowErrorNotification("No window is currently focused");
                return;
            }

            // Toggle pin state
            bool isPinned = _pinService.ToggleWindowPin(foregroundWindow, out string windowTitle);

            // Show notification
            if (isPinned)
            {
                _notificationService.ShowPinnedNotification(windowTitle);
            }
            else
            {
                _notificationService.ShowUnpinnedNotification(windowTitle);
            }

            // Update tray tooltip
            UpdateTrayTooltip();
        }

        private void OnUnpinRequested(object sender, EventArgs e)
        {
            IntPtr foregroundWindow = NativeMethods.GetForegroundWindow();

            if (foregroundWindow == IntPtr.Zero)
            {
                _notificationService.ShowErrorNotification("No window is currently focused");
                return;
            }

            if (_pinService.IsWindowPinned(foregroundWindow))
            {
                string windowTitle = _pinService.GetWindowTitle(foregroundWindow);
                _pinService.UnpinWindow(foregroundWindow);
                _notificationService.ShowUnpinnedNotification(windowTitle);
                UpdateTrayTooltip();
            }
            else
            {
                _notificationService.ShowErrorNotification("Current window is not pinned");
            }
        }

        private void OnChangeHotkeyRequested(object sender, EventArgs e)
        {
            // TODO: Implement hotkey change dialog
            // For now, just show a message
            MessageBox.Show(
                $"Current hotkey: {_hotkeyService.CurrentHotkey.GetDisplayName()}\n\n" +
                "Hotkey customization dialog coming soon!",
                "Change Hotkey",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OnExitRequested(object sender, EventArgs e)
        {
            // Unpin all windows before exiting
            _pinService.UnpinAllWindows();

            // Cleanup
            _hotkeyService?.Dispose();
            _trayService?.Dispose();

            Application.Current.Shutdown();
        }

        private void UpdateTrayTooltip()
        {
            int pinnedCount = _pinService.GetPinnedWindowCount();
            string tooltip = pinnedCount > 0
                ? $"Always On Top - {pinnedCount} window(s) pinned"
                : "Always On Top - No windows pinned";

            _trayService.UpdateTooltip(tooltip);
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Cleanup
            _hotkeyService?.Dispose();
            _trayService?.Dispose();
        }
    }
}