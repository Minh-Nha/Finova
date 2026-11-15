using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using BUS.Services;
using BUS.Services.AI;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Giao diện Chuyển tiền nội bộ giữa các tài khoản ngân hàng và ví điện tử:
    /// - Quản lý việc chọn tài khoản nguồn và đích (tự động loại trừ nguồn khỏi đích).
    /// - Hiển thị số dư hiện tại và dự kiến sau chuyển tiền.
    /// - Xác thực tính hợp lệ dữ liệu và mở modal xác nhận chuyển tiền.
    /// </summary>
    public partial class ChuyenTienView : UserControl
    {
        private readonly ChuyenTienBUS _bus;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiRequest;
        private List<TaiKhoanDTO> _allAccounts = new();
        private List<TaiKhoanDTO> _destinationAccounts = new();
        private bool _isUpdatingSelection = false;

        public ChuyenTienView()
        {
            InitializeComponent();
            _bus = new ChuyenTienBUS();

            CurrencyInputHelper.Attach(txtSoTien);

            txtSoTien.TextChanged += (s, e) => {
                UpdatePreview();
                ValidateFormAndToggleButton();
            };

            if (dpNgayChuyen != null)
            {
                dpNgayChuyen.SelectedDate = DateTime.Today;
            }

            if (txtNgayChuyenHienThi != null)
            {
                txtNgayChuyenHienThi.Text = $"Hôm nay ({DateTime.Today:dd/MM/yyyy}) • Tức thì";
            }

            this.Loaded += (s, e) => LoadAllData();
        }

        private static int GetCurrentUserId()
        {
            return UserSession.CurrentUser?.MaNguoiDung ?? 0;
        }

        /// <summary>
        /// Nạp toàn bộ dữ liệu tài khoản, lịch sử và khởi tạo lại trạng thái form.
        /// </summary>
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

        /// <summary>
        /// Nạp danh sách tài khoản hợp lệ (đang hoạt động và không phải Tiền mặt).
        /// </summary>
        private void LoadAccounts()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            try
            {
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

        private async void AIQuickEntry_AnalyzeRequested(object sender, RoutedEventArgs e)
        {
            string request = aiQuickEntry.Prompt;
            if (string.IsNullOrWhiteSpace(request))
            {
                aiQuickEntry.Status = "Hãy mô tả số tiền, tài khoản nguồn và tài khoản nhận.";
                aiQuickEntry.FocusPrompt();
                return;
            }
            if (_allAccounts.Count < 2)
            {
                aiQuickEntry.Status = "Cần ít nhất hai tài khoản đang hoạt động để chuyển tiền nội bộ.";
                return;
            }

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            aiQuickEntry.SetBusy(true);
            aiQuickEntry.Status = "Finova AI đang soạn bản nháp chuyển tiền...";

            try
            {
                string systemPrompt = AITransferDraftParser.BuildSystemPrompt(_allAccounts);
                string provider = aiQuickEntry.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(systemPrompt, request, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", request) }, systemPrompt, _aiRequest.Token);

                if (!result.Success)
                {
                    aiQuickEntry.Status = result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
                    return;
                }
                if (!AITransferDraftParser.TryParse(result.Content, _allAccounts, out var draft, out string error))
                {
                    aiQuickEntry.Status = error;
                    return;
                }

                TaiKhoanDTO source = _allAccounts.First(x => x.MaTaiKhoan == draft.TaiKhoanNguonId);
                cboTaiKhoanNguon.SelectedItem = source;
                TaiKhoanDTO? destination = _destinationAccounts.FirstOrDefault(
                    x => x.MaTaiKhoan == draft.TaiKhoanDichId);
                if (destination == null)
                {
                    aiQuickEntry.Status = "Tài khoản nhận AI chọn không còn khả dụng.";
                    return;
                }

                cboTaiKhoanDich.SelectedItem = destination;
                CurrencyInputHelper.SetAmount(txtSoTien, draft.SoTien);
                txtNoiDung.Text = draft.NoiDung;
                UpdateAccountCards();
                UpdatePreview();
                ValidateFormAndToggleButton();
                aiQuickEntry.Status = $"Đã điền bản nháp bằng {(provider == "OLLAMA" ? "Ollama" : "GPT")}. Hãy kiểm tra rồi xác nhận.";
            }
            catch (OperationCanceledException)
            {
                aiQuickEntry.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiQuickEntry.Status = "Không thể tạo bản nháp chuyển tiền: " + ex.Message;
            }
            finally
            {
                aiQuickEntry.SetBusy(false);
            }
        }

        /// <summary>
        /// Tự động cập nhật danh sách tài khoản đích dựa trên tài khoản nguồn đang chọn.
        /// Loại bỏ tài khoản nguồn để tránh chuyển tiền cho chính nó.
        /// </summary>
        private void RefreshDestinationAccountsInternal()
        {
            var selectedSrc = cboTaiKhoanNguon.SelectedItem as TaiKhoanDTO;
            int prevDestId = (cboTaiKhoanDich.SelectedItem as TaiKhoanDTO)?.MaTaiKhoan ?? 0;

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
                cboTaiKhoanDich.SelectedIndex = 0;
            }
            else
            {
                cboTaiKhoanDich.SelectedItem = null;
            }
        }

        /// <summary>
        /// Nạp danh sách các giao dịch chuyển tiền gần nhất để người dùng cuộn xem.
        /// </summary>
        private void LoadHistory()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            try
            {
                var history = _bus.GetHistory(userId, 50);
                icHistory.ItemsSource = null;
                icHistory.ItemsSource = history;
                txtEmptyHistory.Visibility = history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                if (txtHistoryCount != null)
                {
                    txtHistoryCount.Text = history.Count > 0 ? $"({history.Count})" : string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowError("Không thể tải lịch sử chuyển tiền: " + ex.Message);
            }
        }

        /// <summary>
        /// Xử lý lăn chuột cuộn mượt mà danh sách lịch sử chuyển tiền.
        /// </summary>
        private void SvHistory_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (sender is ScrollViewer scv)
            {
                scv.ScrollToVerticalOffset(scv.VerticalOffset - (e.Delta / 3.0));
                e.Handled = true;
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
            return CurrencyInputHelper.TryParse(txtSoTien.Text, out decimal val) ? val : 0;
        }

        private void CboTaiKhoanNguon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingSelection) return;

            _isUpdatingSelection = true;
            RefreshDestinationAccountsInternal();
            _isUpdatingSelection = false;

            UpdateAccountCards();
            UpdatePreview();
            ValidateFormAndToggleButton();
        }

        private void CboTaiKhoanDich_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingSelection) return;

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

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string tag = btn.Tag.ToString() ?? "";
                if (tag == "ALL")
                {
                    var src = GetSelectedSourceAccount();
                    CurrencyInputHelper.SetAmount(txtSoTien, src?.SoDu ?? 0);
                }
                else if (long.TryParse(tag, out long val))
                {
                    CurrencyInputHelper.SetAmount(txtSoTien, val);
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

        /// <summary>
        /// Xử lý bấm nút Tiếp tục xác nhận: mở modal xác nhận giao dịch XacNhanChuyenTienWindow.
        /// </summary>
        private void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();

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
                NgayChuyen = DateTime.Now,
                NoiDung = noiDung,
                TenTaiKhoanNguon = src.TenTaiKhoan,
                LoaiTaiKhoanNguon = src.LoaiTaiKhoan,
                TenTaiKhoanDich = dst.TenTaiKhoan,
                LoaiTaiKhoanDich = dst.LoaiTaiKhoan
            };

            OpenTransferConfirmDialog(src, dst, amount, noiDung, transferDto);
        }

        /// <summary>
        /// Mở dialog xác nhận chuyển tiền và hiển thị màn hình chúc mừng khi thành công.
        /// </summary>
        private void OpenTransferConfirmDialog(TaiKhoanDTO src, TaiKhoanDTO dst, decimal amount, string noiDung, ChuyenTienDTO transferDto)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow?.ShowOverlay();

            try
            {
                var confirmWindow = new XacNhanChuyenTienWindow { Owner = mainWindow };

                string formattedAmount = amount.ToString("N0", new CultureInfo("vi-VN"));
                string transDate = DateTime.Today.ToString("dd/MM/yyyy") + " (Tức thì)";
                bool isRecurring = false; // Tắt hoàn toàn định kỳ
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

                    var successWindow = new ThanhCongWindow { Owner = mainWindow };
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
