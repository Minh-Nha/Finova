using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class ChiTietDinhKyWindow : Window
    {
        private DinhKyDTO _dinhKy;
        private readonly DinhKyBUS _dinhKyBUS;
        public bool HasChanges { get; private set; } = false;

        public ChiTietDinhKyWindow(DinhKyDTO dinhKy)
        {
            InitializeComponent();
            _dinhKy = dinhKy ?? throw new ArgumentNullException(nameof(dinhKy));
            _dinhKyBUS = new DinhKyBUS();

            Loaded += ChiTietDinhKyWindow_Loaded;
        }

        private void ChiTietDinhKyWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            // Lấy lại thông tin mới nhất từ database
            var latest = _dinhKyBUS.GetById(userId, _dinhKy.MaDinhKy);
            if (latest != null)
            {
                _dinhKy = latest;
            }

            // Bind Header
            txtTitle.Text = _dinhKy.TenGiaoDich;
            iconCategory.Kind = _dinhKy.LucideIconKind;
            iconCategory.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.SoTienColor));
            txtType.Text = _dinhKy.LoaiText;
            txtStatus.Text = _dinhKy.TrangThaiDisplay;
            badgeStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.TrangThaiBg));
            txtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.TrangThaiColor));

            txtDue.Text = _dinhKy.DueBadgeText;
            badgeDue.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.DueBadgeBg));
            txtDue.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.DueBadgeColor));

            // Highlight Card
            txtAmount.Text = _dinhKy.SoTienFormatted;
            txtAmount.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_dinhKy.SoTienColor));
            txtFrequency.Text = $"Tần suất: {_dinhKy.TanSuatText}";
            txtNextRun.Text = _dinhKy.NgayTiepTheoFormatted;
            txtProgressCount.Text = $"Tiến độ: {_dinhKy.TienDoLapText}";

            // Details
            txtSourceAccount.Text = $"{_dinhKy.TenTaiKhoanNguon} (Số dư: {_dinhKy.SoDuNguon:N0} đ)";
            if (_dinhKy.Loai == "CHUYEN_TIEN")
            {
                rowDestAccount.Visibility = Visibility.Visible;
                rowCategory.Visibility = Visibility.Collapsed;
                txtDestAccount.Text = _dinhKy.TenTaiKhoanDich;
            }
            else
            {
                rowDestAccount.Visibility = Visibility.Collapsed;
                rowCategory.Visibility = Visibility.Visible;
                txtCategory.Text = string.IsNullOrWhiteSpace(_dinhKy.TenDanhMuc) ? "Chung" : _dinhKy.TenDanhMuc;
            }

            string endDate = _dinhKy.NgayKetThuc.HasValue ? _dinhKy.NgayKetThuc.Value.ToString("dd/MM/yyyy") : "Vô thời hạn";
            txtTimeRange.Text = $"{_dinhKy.NgayBatDau:dd/MM/yyyy} ➔ {endDate}";
            txtNotes.Text = string.IsNullOrWhiteSpace(_dinhKy.GhiChu) ? "Không có ghi chú" : _dinhKy.GhiChu;

            // Toggle Pause/Resume button
            if (_dinhKy.IsActive)
            {
                iconToggleStatus.Kind = "Pause";
                txtToggleStatus.Text = "Tạm dừng";
                btnToggleStatus.Visibility = Visibility.Visible;
                btnExecuteNow.IsEnabled = true;
            }
            else if (_dinhKy.IsPaused)
            {
                iconToggleStatus.Kind = "Play";
                txtToggleStatus.Text = "Tiếp tục";
                btnToggleStatus.Visibility = Visibility.Visible;
                btnExecuteNow.IsEnabled = false;
            }
            else
            {
                btnToggleStatus.Visibility = Visibility.Collapsed;
                btnExecuteNow.IsEnabled = false;
            }

            // Load History
            var history = _dinhKyBUS.GetLichSuThucHien(userId, _dinhKy.MaDinhKy, 50);
            icHistory.ItemsSource = history;
            txtHistoryCount.Text = $"({history.Count} lần)";
            txtEmptyHistory.Visibility = history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = HasChanges;
            this.Close();
        }

        private void BtnExecuteNow_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            var result = _dinhKyBUS.ThucThiLichThuCong(userId, _dinhKy.MaDinhKy);
            HasChanges = true;

            var parent = Window.GetWindow(this);
            if (result.IsSuccess)
            {
                Controls.CustomMessageBox.ShowSuccess(
                    result.ThongBao,
                    "Thực thi thành công",
                    parent);
            }
            else
            {
                Controls.CustomMessageBox.ShowError(
                    result.ThongBao,
                    "Kết quả thực thi",
                    parent);
            }

            RefreshData();
        }

        private void BtnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            bool success;
            string error;

            if (_dinhKy.IsActive)
            {
                success = _dinhKyBUS.TamDungDinhKy(userId, _dinhKy.MaDinhKy, out error);
            }
            else
            {
                success = _dinhKyBUS.TiepTucDinhKy(userId, _dinhKy.MaDinhKy, out error);
            }

            if (success)
            {
                HasChanges = true;
                RefreshData();
            }
            else
            {
                string msg = string.IsNullOrWhiteSpace(error) ? "Không thể cập nhật trạng thái lịch định kỳ. Vui lòng thử lại." : error;
                Controls.CustomMessageBox.ShowError(msg, "Lỗi cập nhật", Window.GetWindow(this));
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new SuaDinhKyWindow(_dinhKy);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true)
            {
                HasChanges = true;
                RefreshData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var deleteWin = new XoaDinhKyWindow(_dinhKy);
            deleteWin.Owner = this;
            if (deleteWin.ShowDialog() == true)
            {
                HasChanges = true;
                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
