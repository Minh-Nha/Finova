using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class ChuyenTienView : UserControl
    {
        private readonly ChuyenTienBUS _bus;
        private List<TaiKhoanDTO> _allAccounts = new();
        private List<TaiKhoanDTO> _destinationAccounts = new();
        private bool _isUpdatingSelection = false;

        public ChuyenTienView()
        {
            InitializeComponent();
            _bus = new ChuyenTienBUS();

            Helpers.CurrencyInputHelper.Attach(txtSoTien);

            txtSoTien.TextChanged += (s, e) => {
                UpdatePreview();
                ValidateFormAndToggleButton();
            };

            if (dpNgayChuyen != null)
            {
                dpNgayChuyen.SelectedDate = DateTime.Today;
            }

            this.Loaded += (s, e) => LoadAllData();
        }

        private int GetCurrentUserId()
        {
            return UserSession.CurrentUser?.MaNguoiDung ?? 0;
        }

        public void LoadAllData()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0)
            {
                _allAccounts = new List<TaiKhoanDTO>();
                _destinationAccounts = new List<TaiKhoanDTO>();
                cboTaiKhoanNguon.ItemsSource = null;
                cboTaiKhoanDich.ItemsSource = null;
                icBalances.ItemsSource = null;
                txtEmptyBalances.Visibility = Visibility.Visible;
                icHistory.ItemsSource = null;
                txtEmptyHistory.Visibility = Visibility.Visible;
                return;
            }

            LoadAccounts();
            LoadHistory();
            UpdateAccountCards();
            UpdatePreview();
            ValidateFormAndToggleButton();
        }

        private void LoadAccounts()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;
            try
            {
                // Quy tắc I.1: Lọc bỏ hoàn toàn tài khoản Tiền mặt và chỉ lấy tài khoản đang hoạt động
                var accountsFromDb = _bus.GetAccounts(userId);
                _allAccounts = accountsFromDb.Where(a => a.TrangThai && !a.IsCash).ToList();

                _isUpdatingSelection = true;

                cboTaiKhoanNguon.ItemsSource = null;
                cboTaiKhoanNguon.ItemsSource = _allAccounts;

                if (_allAccounts.Count > 0)
                {
                    cboTaiKhoanNguon.SelectedIndex = 0;
                }
                else
                {
                    cboTaiKhoanNguon.SelectedItem = null;
                }

                RefreshDestinationAccountsInternal();

                _isUpdatingSelection = false;

                // Cập nhật danh sách số dư cột bên phải
                icBalances.ItemsSource = null;
                icBalances.ItemsSource = _allAccounts;
                txtEmptyBalances.Visibility = _allAccounts.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ShowError("Không thể tải danh sách tài khoản: " + ex.Message);
            }
        }

        private void RefreshDestinationAccountsInternal()
        {
            var selectedSrc = cboTaiKhoanNguon.SelectedItem as TaiKhoanDTO;
            int prevDestId = (cboTaiKhoanDich.SelectedItem as TaiKhoanDTO)?.MaTaiKhoan ?? 0;

            // Quy tắc I.2 & I.3: Tự động loại tài khoản nguồn khỏi danh sách tài khoản đích
            _destinationAccounts = _allAccounts
                .Where(a => selectedSrc == null || a.MaTaiKhoan != selectedSrc.MaTaiKhoan)
                .ToList();

            cboTaiKhoanDich.ItemsSource = null;
            cboTaiKhoanDich.ItemsSource = _destinationAccounts;

            // Nếu tài khoản đích trước đó vẫn còn trong danh sách đích hợp lệ thì giữ nguyên
            if (prevDestId > 0 && _destinationAccounts.Any(a => a.MaTaiKhoan == prevDestId))
            {
                cboTaiKhoanDich.SelectedItem = _destinationAccounts.First(a => a.MaTaiKhoan == prevDestId);
            }
            else if (_destinationAccounts.Count > 0)
            {
                // Ngược lại nếu trùng với nguồn hoặc chưa chọn, tự động reset chọn mục đầu tiên hợp lệ
                cboTaiKhoanDich.SelectedIndex = 0;
            }
            else
            {
                cboTaiKhoanDich.SelectedItem = null;
            }
        }

        private void LoadHistory()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;
            try
            {
                var history = _bus.GetHistory(userId, 5);
                icHistory.ItemsSource = null;
                icHistory.ItemsSource = history;
                txtEmptyHistory.Visibility = history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ShowError("Không thể tải lịch sử chuyển tiền: " + ex.Message);
            }
        }

        private TaiKhoanDTO? GetSelectedSourceAccount()
        {
            return cboTaiKhoanNguon.SelectedItem as TaiKhoanDTO;
        }

        private TaiKhoanDTO? GetSelectedDestinationAccount()
        {
            return cboTaiKhoanDich.SelectedItem as TaiKhoanDTO;
        }

        private decimal GetEnteredAmount()
        {
            if (string.IsNullOrWhiteSpace(txtSoTien.Text)) return 0;
            return Helpers.CurrencyInputHelper.TryParse(txtSoTien.Text, out decimal val) ? val : 0;
        }

        private void CboTaiKhoanNguon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingSelection) return;

            _isUpdatingSelection = true;
            // Quy tắc I.4: Khi đổi nguồn, danh sách đích phải tự động cập nhật
            RefreshDestinationAccountsInternal();
            _isUpdatingSelection = false;

            UpdateAccountCards();
            UpdatePreview();
            ValidateFormAndToggleButton();
        }

        private void CboTaiKhoanDich_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingSelection) return;

            // Quy tắc I.5: Kiểm tra nếu bằng cách nào đó nguồn == đích thì reset lựa chọn
            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            if (src != null && dst != null && src.MaTaiKhoan == dst.MaTaiKhoan)
            {
                _isUpdatingSelection = true;
                RefreshDestinationAccountsInternal();
                _isUpdatingSelection = false;
            }

            UpdateAccountCards();
            UpdatePreview();
            ValidateFormAndToggleButton();
        }

        private void TxtNoiDung_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateFormAndToggleButton();
        }

        private void DpNgayChuyen_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateFormAndToggleButton();
        }

        private void UpdateAccountCards()
        {
            var src = GetSelectedSourceAccount();
            if (src != null && !src.IsCash)
            {
                if (iconCardFrom != null) iconCardFrom.Kind = src.LucideIconKind;
                txtCardFromName.Text = src.TenTaiKhoan;
                txtCardFromType.Text = $"{src.LoaiTaiKhoanFormatted} • Nguồn trích xuất";
                txtCardFromBalance.Text = src.SoDuFormatted;
            }
            else
            {
                if (iconCardFrom != null) iconCardFrom.Kind = "Landmark";
                txtCardFromName.Text = "Chưa chọn tài khoản nguồn";
                txtCardFromType.Text = "Nguồn tiền trích xuất";
                txtCardFromBalance.Text = "0 ₫";
            }

            var dst = GetSelectedDestinationAccount();
            if (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan))
            {
                if (iconCardTo != null) iconCardTo.Kind = dst.LucideIconKind;
                txtCardToName.Text = dst.TenTaiKhoan;
                txtCardToType.Text = $"{dst.LoaiTaiKhoanFormatted} • Đích thụ hưởng";
                txtCardToBalance.Text = dst.SoDuFormatted;
            }
            else
            {
                if (iconCardTo != null) iconCardTo.Kind = "Wallet";
                txtCardToName.Text = "Chưa chọn tài khoản đích";
                txtCardToType.Text = "Tài khoản thụ hưởng";
                txtCardToBalance.Text = "0 ₫";
            }
        }

        private void UpdatePreview()
        {
            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();

            // Quy tắc VII: Không hiển thị preview hợp lệ nếu nguồn và đích trùng nhau hoặc là Tiền mặt
            if (src == null || dst == null || src.MaTaiKhoan == dst.MaTaiKhoan || src.IsCash || dst.IsCash)
            {
                if (lblPreviewFromName != null)
                {
                    if (iconPreviewFrom != null) iconPreviewFrom.Kind = src?.LucideIconKind ?? "Landmark";
                    lblPreviewFromName.Text = (src != null && !src.IsCash) ? src.TenTaiKhoan : "Chưa chọn";
                    lblPreviewFromBal.Text = (src != null && !src.IsCash) ? src.SoDuFormatted : "0 ₫";
                }
                if (lblPreviewToName != null)
                {
                    if (iconPreviewTo != null) iconPreviewTo.Kind = dst?.LucideIconKind ?? "Wallet";
                    lblPreviewToName.Text = (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan)) ? dst.TenTaiKhoan : "Chưa chọn";
                    lblPreviewToBal.Text = (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan)) ? dst.SoDuFormatted : "0 ₫";
                }
                if (lblPreviewAmount != null)
                {
                    lblPreviewAmount.Text = "0 ₫";
                }
                return;
            }

            if (lblPreviewAmount != null)
            {
                lblPreviewAmount.Text = amount > 0 ? amount.ToString("N0") + " ₫" : "0 ₫";
            }

            if (lblPreviewFromName != null)
            {
                if (iconPreviewFrom != null) iconPreviewFrom.Kind = src.LucideIconKind;
                lblPreviewFromName.Text = src.TenTaiKhoan;
                decimal remain = src.SoDu - amount;
                lblPreviewFromBal.Text = (remain >= 0 ? remain.ToString("N0") : "0") + " ₫";
            }

            if (lblPreviewToName != null)
            {
                if (iconPreviewTo != null) iconPreviewTo.Kind = dst.LucideIconKind;
                lblPreviewToName.Text = dst.TenTaiKhoan;
                decimal after = dst.SoDu + amount;
                lblPreviewToBal.Text = after.ToString("N0") + " ₫";
            }
        }

        private void ValidateFormAndToggleButton()
        {
            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();
            string noiDung = (txtNoiDung?.Text ?? "").Trim();
            bool hasDate = dpNgayChuyen?.SelectedDate != null;

            bool isValid = true;
            string? errorMessage = null;

            // Quy tắc III & V: Kiểm tra tất cả điều kiện để bật/tắt nút Tiếp tục xác nhận
            if (src == null)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn tài khoản nguồn.";
            }
            else if (src.IsCash)
            {
                isValid = false;
                errorMessage = "Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.";
            }
            else if (dst == null)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn tài khoản đích.";
            }
            else if (dst.IsCash)
            {
                isValid = false;
                errorMessage = "Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.";
            }
            else if (src.MaTaiKhoan == dst.MaTaiKhoan)
            {
                isValid = false;
                errorMessage = "Tài khoản nguồn và tài khoản đích không được trùng nhau.";
            }
            else if (amount <= 0)
            {
                isValid = false;
                // Nếu chưa nhập số tiền thì không hiển thị lỗi đỏ dồn dập
            }
            else if (amount > src.SoDu)
            {
                isValid = false;
                errorMessage = $"Số dư khả dụng của {src.TenTaiKhoan} không đủ ({src.SoDu:N0} ₫) để chuyển {amount:N0} ₫.";
            }
            else if (!hasDate)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn ngày chuyển.";
            }

            if (btnXacNhan != null)
            {
                btnXacNhan.IsEnabled = isValid;
            }

            if (lblError != null)
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    lblError.Text = errorMessage;
                    lblError.Visibility = Visibility.Visible;
                }
                else
                {
                    lblError.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string tag = btn.Tag.ToString() ?? "";
                if (tag == "ALL")
                {
                    var src = GetSelectedSourceAccount();
                    if (src != null)
                    {
                        Helpers.CurrencyInputHelper.SetAmount(txtSoTien, src.SoDu);
                    }
                    else
                    {
                        Helpers.CurrencyInputHelper.SetAmount(txtSoTien, 0);
                    }
                }
                else if (long.TryParse(tag, out long val))
                {
                    Helpers.CurrencyInputHelper.SetAmount(txtSoTien, val);
                }
            }
        }

        private void BtnContentTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                txtNoiDung.Text = btn.Tag?.ToString() ?? btn.Content?.ToString() ?? "";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAllData();
        }

        private void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();

            // Bảo vệ đa tầng (IV): Kiểm tra lại trước khi thực hiện
            if (src == null || dst == null)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn đầy đủ tài khoản nguồn và tài khoản đích.", "Chưa chọn tài khoản", Window.GetWindow(this));
                return;
            }

            if (src.IsCash || dst.IsCash)
            {
                Controls.CustomMessageBox.ShowError("Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.", "Không hỗ trợ", Window.GetWindow(this));
                return;
            }

            if (src.MaTaiKhoan == dst.MaTaiKhoan)
            {
                Controls.CustomMessageBox.ShowError("Tài khoản nguồn và tài khoản đích không được trùng nhau.", "Lỗi chọn tài khoản", Window.GetWindow(this));
                return;
            }

            if (amount <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Số tiền chuyển phải lớn hơn 0.", "Số tiền không hợp lệ", Window.GetWindow(this));
                txtSoTien.Focus();
                return;
            }

            if (amount > src.SoDu)
            {
                Controls.CustomMessageBox.ShowWarning($"Số dư khả dụng của {src.TenTaiKhoan} không đủ ({src.SoDu:N0} ₫).", "Số dư không đủ", Window.GetWindow(this));
                txtSoTien.Focus();
                return;
            }

            string noiDung = (txtNoiDung.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                noiDung = $"Chuyển tiền từ {src.TenTaiKhoan} sang {dst.TenTaiKhoan}";
            }

            int userId = GetCurrentUserId();
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại.", "Chưa đăng nhập", Window.GetWindow(this));
                return;
            }

            var transferDto = new ChuyenTienDTO
            {
                MaNguoiDung = userId,
                TaiKhoanNguon = src.MaTaiKhoan,
                TaiKhoanDich = dst.MaTaiKhoan,
                SoTien = amount,
                NgayChuyen = dpNgayChuyen.SelectedDate ?? DateTime.Today,
                NoiDung = noiDung,
                TenTaiKhoanNguon = src.TenTaiKhoan,
                LoaiTaiKhoanNguon = src.LoaiTaiKhoan,
                TenTaiKhoanDich = dst.TenTaiKhoan,
                LoaiTaiKhoanDich = dst.LoaiTaiKhoan
            };

            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow?.ShowOverlay();

            try
            {
                var confirmWindow = new XacNhanChuyenTienWindow();
                confirmWindow.Owner = mainWindow;

                string formattedAmount = amount.ToString("N0", new CultureInfo("vi-VN"));
                string transDate = (dpNgayChuyen.SelectedDate ?? DateTime.Today).ToString("dd/MM/yyyy");
                bool isRecurring = tglDinhKy.IsChecked == true;
                decimal sourceRemaining = src.SoDu - amount;
                decimal destAfter = dst.SoDu + amount;

                confirmWindow.SetTransferDetails(
                    formattedAmount,
                    src.TenTaiKhoan,
                    src.LucideIconKind,
                    $"Số dư sau: {sourceRemaining:N0} ₫",
                    dst.TenTaiKhoan,
                    dst.LucideIconKind,
                    $"Sau: {destAfter:N0} ₫",
                    noiDung,
                    transDate,
                    isRecurring,
                    transferDto
                );

                if (confirmWindow.ShowDialog() == true)
                {
                    long transId = confirmWindow.CreatedTransferId;
                    string transCode = "TX" + (transId > 0 ? transId.ToString("D8") : DateTime.Now.ToString("yyMMddHHmmss"));

                    var successWindow = new ThanhCongWindow();
                    successWindow.Owner = mainWindow;
                    successWindow.SetSuccessDetails(
                        formattedAmount,
                        src.TenTaiKhoan,
                        src.LucideIconKind,
                        dst.TenTaiKhoan,
                        dst.LucideIconKind,
                        transCode
                    );
                    successWindow.ShowDialog();

                    txtSoTien.Text = "0";
                    txtNoiDung.Text = "";

                    LoadAllData();
                }
            }
            finally
            {
                mainWindow?.HideOverlay();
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
