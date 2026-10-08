using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace GUI.Controls
{
    public enum CustomMessageBoxType
    {
        Success,
        Warning,
        Error,
        Info,
        Confirm
    }

    public partial class CustomMessageBox : Window
    {
        public bool Result { get; private set; } = false;

        public CustomMessageBox()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Result = false;
            this.Close();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Result = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Result = false;
            this.Close();
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            this.Result = true;
            this.Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.Result = false;
                this.Close();
            }
        }

        // =========================================================================
        // STATIC API METHODS
        // =========================================================================

        public static void ShowSuccess(string message, string title = "Thành công", Window? owner = null)
        {
            ShowDialogInternal(message, title, CustomMessageBoxType.Success, "Đồng ý", null, owner);
        }

        public static void ShowWarning(string message, string title = "Cảnh báo", Window? owner = null)
        {
            ShowDialogInternal(message, title, CustomMessageBoxType.Warning, "Đã hiểu", null, owner);
        }

        public static void ShowError(string message, string title = "Lỗi", Window? owner = null)
        {
            ShowDialogInternal(message, title, CustomMessageBoxType.Error, "Đóng", null, owner);
        }

        public static void ShowInfo(string message, string title = "Thông báo", Window? owner = null)
        {
            ShowDialogInternal(message, title, CustomMessageBoxType.Info, "Đồng ý", null, owner);
        }

        public static bool ShowConfirm(string message, string title = "Xác nhận", string confirmButtonText = "Xác nhận", Window? owner = null, bool isDanger = true)
        {
            return ShowDialogInternal(message, title, CustomMessageBoxType.Confirm, confirmButtonText, "Hủy", owner, isDanger);
        }

        /// <summary>
        /// Phương thức tương thích để thay thế MessageBox.Show mặc định
        /// </summary>
        public static MessageBoxResult Show(string message, string caption = "Thông báo", MessageBoxButton button = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None, Window? owner = null)
        {
            if (button == MessageBoxButton.YesNo || button == MessageBoxButton.OKCancel)
            {
                bool confirmed = ShowConfirm(message, caption, button == MessageBoxButton.YesNo ? "Xác nhận" : "Đồng ý", owner, isDanger: icon == MessageBoxImage.Warning || icon == MessageBoxImage.Error);
                return confirmed ? (button == MessageBoxButton.YesNo ? MessageBoxResult.Yes : MessageBoxResult.OK) : (button == MessageBoxButton.YesNo ? MessageBoxResult.No : MessageBoxResult.Cancel);
            }

            switch (icon)
            {
                case MessageBoxImage.Information:
                    ShowInfo(message, caption, owner);
                    break;
                case MessageBoxImage.Warning:
                    ShowWarning(message, caption, owner);
                    break;
                case MessageBoxImage.Error:
                    ShowError(message, caption, owner);
                    break;
                default:
                    ShowInfo(message, caption, owner);
                    break;
            }

            return MessageBoxResult.OK;
        }

        // =========================================================================
        // INTERNAL DIALOG CREATION & STYLING
        // =========================================================================

        private static bool ShowDialogInternal(
            string message,
            string title,
            CustomMessageBoxType type,
            string primaryText,
            string? secondaryText,
            Window? owner,
            bool isDanger = false)
        {
            var box = new CustomMessageBox();
            box.txtTitle.Text = title;
            box.txtMessage.Text = message;
            box.txtHeaderTitle.Text = title;

            // Configure based on type
            switch (type)
            {
                case CustomMessageBoxType.Success:
                    box.txtIcon.Text = "✔";
                    box.txtIcon.FontSize = 24;
                    box.txtIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00BA76"));
                    box.borderIconBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E6FBF2"));
                    box.borderIconBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A5F3D1"));
                    box.btnOk.Content = primaryText;
                    box.btnOk.Visibility = Visibility.Visible;
                    box.gridConfirmActions.Visibility = Visibility.Collapsed;
                    break;

                case CustomMessageBoxType.Warning:
                    box.txtIcon.Text = "⚠️";
                    box.txtIcon.FontSize = 24;
                    box.borderIconBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8E5"));
                    box.borderIconBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDE68A"));
                    box.btnOk.Content = primaryText;
                    box.btnOk.Visibility = Visibility.Visible;
                    box.gridConfirmActions.Visibility = Visibility.Collapsed;
                    break;

                case CustomMessageBoxType.Error:
                    box.txtIcon.Text = "✕";
                    box.txtIcon.FontSize = 24;
                    box.txtIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                    box.borderIconBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEECEC"));
                    box.borderIconBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FCA5A5"));
                    box.btnOk.Content = primaryText;
                    box.btnOk.Visibility = Visibility.Visible;
                    box.gridConfirmActions.Visibility = Visibility.Collapsed;
                    break;

                case CustomMessageBoxType.Info:
                    box.txtIcon.Text = "ℹ️";
                    box.txtIcon.FontSize = 24;
                    box.borderIconBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EFF6FF"));
                    box.borderIconBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BFDBFE"));
                    box.btnOk.Content = primaryText;
                    box.btnOk.Visibility = Visibility.Visible;
                    box.gridConfirmActions.Visibility = Visibility.Collapsed;
                    break;

                case CustomMessageBoxType.Confirm:
                    box.txtIcon.Text = isDanger ? "🗑️" : "❓";
                    box.txtIcon.FontSize = 24;
                    box.borderIconBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0F0"));
                    box.borderIconBadge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FECACA"));
                    box.btnOk.Visibility = Visibility.Collapsed;
                    box.gridConfirmActions.Visibility = Visibility.Visible;
                    box.btnCancel.Content = secondaryText ?? "Hủy";
                    box.btnConfirm.Content = primaryText;

                    if (isDanger)
                    {
                        box.btnConfirm.Style = (Style)box.FindResource("MsgBoxDangerBtn");
                    }
                    break;
            }

            // Assign Owner properly
            Window targetOwner = ResolveOwner(owner);
            if (targetOwner != null)
            {
                box.Owner = targetOwner;
                box.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                box.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            // Tự động kích hoạt Overlay trên MainWindow nếu có
            MainWindow? mainWindow = targetOwner as MainWindow ?? Application.Current?.MainWindow as MainWindow;
            bool overlayShown = false;
            if (mainWindow != null)
            {
                mainWindow.ShowOverlay();
                overlayShown = true;
            }

            try
            {
                box.ShowDialog();
            }
            finally
            {
                if (overlayShown && mainWindow != null)
                {
                    mainWindow.HideOverlay();
                }
            }

            return box.Result;
        }

        private static Window ResolveOwner(Window? requestedOwner)
        {
            if (requestedOwner != null && requestedOwner.IsLoaded)
            {
                return requestedOwner;
            }

            if (Application.Current != null)
            {
                foreach (Window w in Application.Current.Windows)
                {
                    if (w.IsActive && w is not CustomMessageBox)
                    {
                        return w;
                    }
                }

                if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsLoaded)
                {
                    return Application.Current.MainWindow;
                }
            }

            return null!;
        }
    }
}
