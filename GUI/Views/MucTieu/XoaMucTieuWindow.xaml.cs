using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class XoaMucTieuWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private MucTieuDTO? _goal;

        public bool IsDeleted { get; private set; }

        public XoaMucTieuWindow()
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
        }

        public XoaMucTieuWindow(MucTieuDTO goal) : this()
        {
            _goal = goal ?? throw new ArgumentNullException(nameof(goal));
            LoadGoalInfo();
        }

        private void LoadGoalInfo()
        {
            if (_goal == null) return;

            txtGoalName.Text = _goal.TenMucTieu;
            txtGoalAmounts.Text = $"Đã tích lũy: {_goal.SoTienHienTaiFormatted} / {_goal.SoTienMucTieuFormatted} ({_goal.PhanTramFormatted})";
            iconGoal.Kind = _goal.LucideIconKind;
            iconGoal.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.MauSac));

            try
            {
                if (!string.IsNullOrEmpty(_goal.MauSac))
                {
                    borderGoalIcon.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.MauSac + "1A"));
                }
            }
            catch
            {
                borderGoalIcon.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED"));
            }

            // Giải thích an toàn nghiệp vụ tài chính
            if (_goal.SoLanNapTien > 0 || _goal.SoTienHienTai > 0)
            {
                borderWarningBox.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFBEB"));
                borderWarningBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDE68A"));
                iconWarning.Kind = "TriangleAlert";
                iconWarning.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706"));
                txtWarningMessage.Text = $"Mục tiêu đã có lịch sử nạp tiền ({_goal.SoTienHienTaiFormatted}). Để bảo toàn số liệu tài chính của bạn, hệ thống sẽ lưu trữ và chuyển mục tiêu sang trạng thái 'Đã hủy' thay vì xóa vĩnh viễn.";
                txtWarningMessage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#92400E"));
            }
            else
            {
                borderWarningBox.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF2F2"));
                borderWarningBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FECACA"));
                iconWarning.Kind = "Info";
                iconWarning.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
                txtWarningMessage.Text = "Mục tiêu chưa phát sinh bất kỳ khoản tiền tích lũy nào. Thao tác này sẽ xóa hoàn toàn mục tiêu khỏi hệ thống.";
                txtWarningMessage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#991B1B"));
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnConfirmDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_goal == null)
            {
                Close();
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0 || userId != _goal.MaNguoiDung)
            {
                ShowError("Bạn không có quyền xóa mục tiêu này hoặc phiên làm việc đã hết hạn.");
                return;
            }

            btnConfirmDelete.IsEnabled = false;

            try
            {
                var result = _mucTieuBUS.Delete(userId, _goal.MaMucTieu);
                if (result.Success)
                {
                    IsDeleted = true;
                    var mainWindow = Owner as MainWindow ?? Window.GetWindow(this) as MainWindow;
                    Controls.CustomMessageBox.ShowSuccess(result.Message, "Xóa mục tiêu", mainWindow);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi khi xóa mục tiêu: " + ex.Message);
            }
            finally
            {
                btnConfirmDelete.IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            if (lblError != null)
            {
                lblError.Text = message;
                lblError.Visibility = Visibility.Visible;
            }
        }
    }
}
