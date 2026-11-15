using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using BUS.Services;
using BUS.Services.AI;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ thêm mới hoặc chỉnh sửa giao dịch thu chi cá nhân:
    /// - Cho phép chuyển đổi linh hoạt giữa Thu nhập (màu xanh lá) và Chi tiêu (màu cam đỏ).
    /// - Hỗ trợ nhập số tiền nhanh qua các chip (50K, 100K, 200K, 500K) và định dạng tiền tệ realtime.
    /// - Lựa chọn tài khoản nguồn/đích và danh mục tương ứng.
    /// - Tự động cập nhật số dư sau khi lưu thành công.
    /// </summary>
    public partial class ThemGiaoDichWindow : Window
    {
        private readonly GiaoDichDTO? _editingItem;
        private string _currentLoai = "CHI"; // 'THU' hoặc 'CHI'
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private readonly GiaoDichBUS _giaoDichBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiRequest;

        public ThemGiaoDichWindow(GiaoDichDTO? item = null)
        {
            InitializeComponent();
            _editingItem = item;

            _taiKhoanBUS = new TaiKhoanBUS();
            _danhMucBUS = new DanhMucBUS();
            _giaoDichBUS = new GiaoDichBUS();

            // Định dạng ngày theo chuẩn Việt Nam: dd/MM/yyyy
            try
            {
                dpNgayGiaoDich.Language = System.Windows.Markup.XmlLanguage.GetLanguage("vi-VN");
            }
            catch
            {
                // Dự phòng nếu hệ điều hành không hỗ trợ locale
            }

            // Gắn realtime validation & paste handling cho ô số tiền và nội dung
            CurrencyInputHelper.Attach(txtSoTien);
            txtNoiDung.MaxLength = 255;
            txtGhiChu.MaxLength = 255;

            InitFormData();
        }

        public ThemGiaoDichWindow(AITransactionDraftDTO draft) : this((GiaoDichDTO?)null)
        {
            var accounts = cboTaiKhoan.ItemsSource?.Cast<TaiKhoanDTO>().ToList() ?? new();
            ApplyAIDraft(draft, accounts);
            aiQuickEntry.Status = "Bản nháp đang chờ bạn kiểm tra và xác nhận lưu.";
        }

        /// <summary>
        /// Khởi tạo dữ liệu ban đầu cho form: nạp danh sách tài khoản, danh mục và điền thông tin nếu là chế độ Sửa.
        /// </summary>
        private void InitFormData()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                this.Close();
                return;
            }

            // Nạp danh sách tài khoản đang hoạt động
            LoadAccounts(currentUserId);

            if (_editingItem != null)
            {
                // Chế độ SỬA GIAO DỊCH
                txtHeader.Text = "Sửa giao dịch";
                txtSubHeader.Text = "Cập nhật chi tiết giao dịch (số tiền và danh mục được cố định)";
                txtSubmit.Text = "Cập nhật";
                iconSubmit.Kind = "Check";
                aiQuickEntry.Visibility = Visibility.Collapsed;
                categorySuggestionPanel.Visibility = Visibility.Collapsed;

                _currentLoai = _editingItem.LoaiGiaoDich == "THU" ? "THU" : "CHI";
                UpdateTabUi(_currentLoai);
                LoadCategories(currentUserId);

                // Khóa chuyển đổi Thu / Chi khi sửa giao dịch
                btnTabThu.IsEnabled = false;
                btnTabChi.IsEnabled = false;
                btnTabThu.Cursor = Cursors.No;
                btnTabChi.Cursor = Cursors.No;
                if (_currentLoai == "THU")
                {
                    btnTabThu.Opacity = 1.0;
                    btnTabChi.Opacity = 0.35;
                }
                else
                {
                    btnTabChi.Opacity = 1.0;
                    btnTabThu.Opacity = 0.35;
                }

                // Tách nội dung và ghi chú nếu có dạng "NoiDung (GhiChu)"
                string rawNoiDung = _editingItem.NoiDung ?? string.Empty;
                if (rawNoiDung.EndsWith(")") && rawNoiDung.Contains(" ("))
                {
                    int lastOpen = rawNoiDung.LastIndexOf(" (");
                    txtNoiDung.Text = rawNoiDung.Substring(0, lastOpen).Trim();
                    txtGhiChu.Text = rawNoiDung.Substring(lastOpen + 2, rawNoiDung.Length - lastOpen - 3).Trim();
                }
                else
                {
                    txtNoiDung.Text = rawNoiDung;
                    txtGhiChu.Text = string.Empty;
                }

                CurrencyInputHelper.SetAmount(txtSoTien, _editingItem.SoTien);
                dpNgayGiaoDich.SelectedDate = _editingItem.NgayGiaoDich;

                cboTaiKhoan.SelectedValue = _editingItem.MaTaiKhoan;
                cboDanhMuc.SelectedValue = _editingItem.MaDanhMuc;

                // KHÓA SỐ TIỀN: Không cho phép chỉnh sửa số tiền khi sửa giao dịch
                txtSoTien.IsReadOnly = true;
                txtSoTien.Focusable = false;
                txtSoTien.IsHitTestVisible = false;
                txtSoTien.Cursor = Cursors.No;
                txtSoTien.Opacity = 0.75;
                txtSoTien.ToolTip = "Số tiền được giữ cố định, không thể chỉnh sửa khi sửa giao dịch.";
                lblSoTien.Text = "Số tiền (đ) — Cố định (không cho phép sửa)";
                lblSoTien.Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
                gridQuickAmounts.Visibility = Visibility.Collapsed;

                // KHÓA DANH MỤC: Cố định danh mục ban đầu, không cho phép sửa sang danh mục khác
                cboDanhMuc.IsEnabled = false;
                cboDanhMuc.Focusable = false;
                cboDanhMuc.IsHitTestVisible = false;
                cboDanhMuc.Cursor = Cursors.No;
                cboDanhMuc.Opacity = 0.75;
                cboDanhMuc.ToolTip = "Danh mục được giữ cố định, không thể thay đổi khi sửa giao dịch.";
                lblDanhMuc.Text = "Danh mục — Cố định (không cho phép sửa)";
                lblDanhMuc.Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));

                UpdateAccountBalanceHint();
            }
            else
            {
                // Chế độ THÊM GIAO DỊCH MỚI
                txtHeader.Text = "Thêm giao dịch mới";
                txtSubHeader.Text = "Ghi nhận thu chi cá nhân chính xác và nhanh chóng";
                txtSubmit.Text = "Lưu giao dịch";
                iconSubmit.Kind = "Plus";

                _currentLoai = "CHI";
                UpdateTabUi(_currentLoai);
                LoadCategories(currentUserId);

                dpNgayGiaoDich.SelectedDate = DateTime.Today;
                txtGhiChu.Text = string.Empty;

                // Mở ô số tiền và chip nạp nhanh
                txtSoTien.IsReadOnly = false;
                txtSoTien.Focusable = true;
                txtSoTien.IsHitTestVisible = true;
                txtSoTien.Cursor = Cursors.IBeam;
                txtSoTien.Opacity = 1.0;
                txtSoTien.ToolTip = null;
                lblSoTien.Text = "Số tiền (đ)";
                lblSoTien.Foreground = (Brush)FindResource("TextPrimaryBrush");
                gridQuickAmounts.Visibility = Visibility.Visible;

                // Mở ComboBox Danh mục
                cboDanhMuc.IsEnabled = true;
                cboDanhMuc.Focusable = true;
                cboDanhMuc.IsHitTestVisible = true;
                cboDanhMuc.Cursor = Cursors.Hand;
                cboDanhMuc.Opacity = 1.0;
                cboDanhMuc.ToolTip = null;
                lblDanhMuc.Text = "Danh mục";
                lblDanhMuc.Foreground = (Brush)FindResource("TextPrimaryBrush");

                btnTabThu.IsEnabled = true;
                btnTabChi.IsEnabled = true;
                btnTabThu.Cursor = Cursors.Hand;
                btnTabChi.Cursor = Cursors.Hand;
                btnTabThu.Opacity = 1.0;
                btnTabChi.Opacity = 1.0;

                UpdateAccountBalanceHint();
            }
        }

        private void LoadAccounts(int userId)
        {
            try
            {
                var allAccounts = _taiKhoanBUS.GetByUser(userId);
                var accounts = allAccounts.Where(a => a.TrangThai).ToList();
                if (_editingItem != null && !accounts.Any(a => a.MaTaiKhoan == _editingItem.MaTaiKhoan))
                {
                    var currentAccount = allAccounts.FirstOrDefault(a => a.MaTaiKhoan == _editingItem.MaTaiKhoan);
                    if (currentAccount != null)
                        accounts.Insert(0, currentAccount);
                }
                cboTaiKhoan.DisplayMemberPath = "TenTaiKhoan";
                cboTaiKhoan.SelectedValuePath = "MaTaiKhoan";
                cboTaiKhoan.ItemsSource = accounts;

                if (accounts.Count > 0)
                {
                    cboTaiKhoan.SelectedIndex = 0;
                }
                UpdateAccountBalanceHint();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải danh sách tài khoản: " + ex.Message, "Lỗi", this);
            }
        }

        private void CboTaiKhoan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAccountBalanceHint();
        }

        private void UpdateAccountBalanceHint()
        {
            if (txtSoDuTaiKhoanHint == null) return;

            if (cboTaiKhoan.SelectedItem is TaiKhoanDTO acc)
            {
                txtSoDuTaiKhoanHint.Text = $"Số dư hiện tại: {acc.SoDu:N0} đ";
                txtSoDuTaiKhoanHint.Foreground = acc.SoDu > 0
                    ? (Brush)FindResource("TextSecondaryBrush")
                    : new SolidColorBrush(Color.FromRgb(220, 38, 38));
            }
            else
            {
                txtSoDuTaiKhoanHint.Text = string.Empty;
            }
        }

        private void LoadCategories(int userId)
        {
            try
            {
                var allCategories = _danhMucBUS.GetByUser(userId);
                var categories = allCategories.Where(d => d.TrangThai).ToList();

                // Nếu đang ở chế độ sửa và danh mục của giao dịch hiện tại không nằm trong danh sách hoạt động,
                // bổ sung danh mục đó vào danh sách hiển thị để giữ đúng tên danh mục ban đầu
                if (_editingItem != null && !categories.Any(d => d.MaDanhMuc == _editingItem.MaDanhMuc))
                {
                    var currentCat = allCategories.FirstOrDefault(d => d.MaDanhMuc == _editingItem.MaDanhMuc);
                    if (currentCat != null)
                    {
                        categories.Insert(0, currentCat);
                    }
                }

                cboDanhMuc.SelectedValuePath = "MaDanhMuc";
                cboDanhMuc.ItemsSource = categories;

                if (_editingItem != null)
                {
                    cboDanhMuc.SelectedValue = _editingItem.MaDanhMuc;
                }
                else if (categories.Count > 0 && cboDanhMuc.SelectedIndex < 0)
                {
                    cboDanhMuc.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải danh mục: " + ex.Message, "Lỗi", this);
            }
        }

        private void BtnTabThu_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "THU";
            UpdateTabUi(_currentLoai);
        }

        private void BtnTabChi_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "CHI";
            UpdateTabUi(_currentLoai);
        }

        /// <summary>
        /// Cập nhật màu sắc giao diện tương ứng với loại giao dịch:
        /// - Thu nhập: Màu xanh lá hiện đại (#16A34A).
        /// - Chi tiêu: Màu cam đỏ Finova (#E8472A).
        /// </summary>
        private void UpdateTabUi(string loai)
        {
            if (loai == "THU")
            {
                // THU NHẬP: Theme Xanh Lá
                btnTabThu.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                btnTabThu.Foreground = Brushes.White;
                btnTabThu.FontWeight = FontWeights.Bold;

                btnTabChi.Background = Brushes.Transparent;
                btnTabChi.Foreground = new SolidColorBrush(Color.FromRgb(220, 38, 38));
                btnTabChi.FontWeight = FontWeights.SemiBold;

                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(235, 248, 240));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                iconHeader.Kind = "TrendingUp";
                borderAccentBar.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
            }
            else
            {
                // CHI TIÊU: Theme Cam Đỏ Finova
                btnTabChi.Background = new SolidColorBrush(Color.FromRgb(232, 71, 42));
                btnTabChi.Foreground = Brushes.White;
                btnTabChi.FontWeight = FontWeights.Bold;

                btnTabThu.Background = Brushes.Transparent;
                btnTabThu.Foreground = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                btnTabThu.FontWeight = FontWeights.SemiBold;

                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(255, 240, 237));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(232, 71, 42));
                iconHeader.Kind = "TrendingDown";
                borderAccentBar.Background = new SolidColorBrush(Color.FromRgb(232, 71, 42));
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (_editingItem != null) return;

            if (sender is Button btn && btn.Tag != null)
            {
                if (decimal.TryParse(btn.Tag.ToString(), out decimal val))
                {
                    CurrencyInputHelper.SetAmount(txtSoTien, val);
                    txtSoTien.Focus();
                    txtSoTien.SelectAll();
                }
            }
        }

        private async void BtnAIAnalyze_Click(object sender, RoutedEventArgs e)
        {
            await AnalyzeAIInputAsync();
        }

        private async void BtnSuggestCategory_Click(object sender, RoutedEventArgs e)
        {
            string content = txtNoiDung.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(content))
            {
                txtCategorySuggestion.Text = "Nhập nội dung giao dịch trước.";
                txtNoiDung.Focus();
                return;
            }

            var categories = cboDanhMuc.ItemsSource?.Cast<DanhMucDTO>().ToList() ?? new();
            if (categories.Count == 0)
            {
                txtCategorySuggestion.Text = "Chưa có danh mục phù hợp để gợi ý.";
                return;
            }

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(35));
            txtCategorySuggestion.Text = "AI đang phân loại...";
            try
            {
                string categoryNames = string.Join(" | ", categories.Select(x => x.TenHienThi));
                string systemPrompt = $$"""
                    Bạn là bộ phân loại giao dịch Finova. Chọn đúng một danh mục gần nhất từ danh sách sau:
                    {{categoryNames}}.
                    Loại giao dịch hiện tại: {{_currentLoai}}. Không được tạo tên mới.
                    Chỉ trả về JSON {"tenDanhMuc":"tên trong danh sách","lyDo":"một câu ngắn"}.
                    """;
                string provider = aiQuickEntry.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(systemPrompt, content, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", content) }, systemPrompt, _aiRequest.Token);
                if (!result.Success)
                {
                    txtCategorySuggestion.Text = result.ErrorMessage ?? "Không thể kết nối AI.";
                    return;
                }

                int start = result.Content.IndexOf('{');
                int end = result.Content.LastIndexOf('}');
                if (start < 0 || end <= start) throw new JsonException();
                using JsonDocument document = JsonDocument.Parse(result.Content[start..(end + 1)]);
                string suggested = document.RootElement.TryGetProperty("tenDanhMuc", out JsonElement name)
                    ? name.GetString() ?? string.Empty : string.Empty;
                string reason = document.RootElement.TryGetProperty("lyDo", out JsonElement reasonElement)
                    ? reasonElement.GetString() ?? string.Empty : string.Empty;
                DanhMucDTO? category = FindBestMatch(categories, suggested, x => x.TenHienThi);
                if (category == null)
                {
                    txtCategorySuggestion.Text = "AI chưa tìm được danh mục phù hợp.";
                    return;
                }
                cboDanhMuc.SelectedValue = category.MaDanhMuc;
                txtCategorySuggestion.Text = $"Đã chọn {category.TenHienThi}{(string.IsNullOrWhiteSpace(reason) ? "" : " · " + reason)}";
            }
            catch (OperationCanceledException)
            {
                txtCategorySuggestion.Text = "Yêu cầu gợi ý đã hết thời gian chờ.";
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException)
            {
                txtCategorySuggestion.Text = "AI trả về gợi ý chưa hợp lệ. Hãy thử lại.";
            }
        }

        private async Task AnalyzeAIInputAsync()
        {
            string input = aiQuickEntry.Prompt;
            if (input.Length < 3)
            {
                aiQuickEntry.Status = "Hãy mô tả giao dịch, ví dụ: Mua cà phê 35k sáng nay.";
                aiQuickEntry.FocusPrompt();
                return;
            }

            var accounts = cboTaiKhoan.ItemsSource?.Cast<TaiKhoanDTO>().ToList() ?? new();
            var categories = cboDanhMuc.ItemsSource?.Cast<DanhMucDTO>().ToList() ?? new();
            if (accounts.Count == 0 || categories.Count == 0)
            {
                aiQuickEntry.Status = "Cần có ít nhất một tài khoản và một danh mục để tạo bản nháp.";
                return;
            }

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(65));
            aiQuickEntry.SetBusy(true);
            aiQuickEntry.Status = "AI đang đọc mô tả giao dịch...";

            try
            {
                string prompt = AITransactionDraftParser.BuildSystemPrompt(
                    accounts.Select(x => x.TenTaiKhoan), categories.Select(x => x.TenHienThi));
                string provider = aiQuickEntry.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(prompt, input, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", input) }, prompt, _aiRequest.Token);

                if (!result.Success)
                {
                    aiQuickEntry.Status = result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
                    return;
                }

                if (!AITransactionDraftParser.TryParse(result.Content, out var draft, out string error))
                {
                    aiQuickEntry.Status = error;
                    return;
                }

                ApplyAIDraft(draft, accounts);
                AIReviewDraftStore.Add(UserSession.CurrentUser?.MaNguoiDung ?? 0, "GIAO_DICH",
                    draft.NoiDung, $"{draft.LoaiGiaoDich} · {draft.SoTien:N0} đ · {draft.TenDanhMuc}",
                    provider, draft);
                aiQuickEntry.Status = $"Đã điền bản nháp bằng {(provider == "OLLAMA" ? "Ollama" : "GPT")}. Hãy kiểm tra trước khi lưu.";
            }
            catch (OperationCanceledException)
            {
                aiQuickEntry.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiQuickEntry.Status = "Không thể tạo bản nháp: " + ex.Message;
            }
            finally
            {
                aiQuickEntry.SetBusy(false);
            }
        }

        private void ApplyAIDraft(AITransactionDraftDTO draft, IReadOnlyCollection<TaiKhoanDTO> accounts)
        {
            _currentLoai = draft.LoaiGiaoDich;
            UpdateTabUi(_currentLoai);
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            LoadCategories(userId);

            txtNoiDung.Text = draft.NoiDung;
            CurrencyInputHelper.SetAmount(txtSoTien, draft.SoTien);
            txtGhiChu.Text = draft.GhiChu;
            dpNgayGiaoDich.SelectedDate = draft.NgayGiaoDich > DateTime.Today
                ? DateTime.Today : draft.NgayGiaoDich;

            TaiKhoanDTO? account = FindBestMatch(accounts, draft.TenTaiKhoan, x => x.TenTaiKhoan);
            if (account != null) cboTaiKhoan.SelectedValue = account.MaTaiKhoan;

            var categories = cboDanhMuc.ItemsSource?.Cast<DanhMucDTO>().ToList() ?? new();
            DanhMucDTO? category = FindBestMatch(categories, draft.TenDanhMuc, x => x.TenHienThi);
            if (category != null) cboDanhMuc.SelectedValue = category.MaDanhMuc;
        }

        private static T? FindBestMatch<T>(IEnumerable<T> items, string suggested, Func<T, string> getName)
            where T : class
        {
            string value = suggested.Trim();
            return items.FirstOrDefault(x => string.Equals(getName(x), value, StringComparison.CurrentCultureIgnoreCase))
                ?? items.FirstOrDefault(x => getName(x).Contains(value, StringComparison.CurrentCultureIgnoreCase)
                    || value.Contains(getName(x), StringComparison.CurrentCultureIgnoreCase))
                ?? items.FirstOrDefault();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            _aiRequest?.Cancel();
            this.DialogResult = false;
            this.Close();
        }

        /// <summary>
        /// Xử lý lưu giao dịch: kiểm tra hợp lệ dữ liệu form và thực thi lưu dữ liệu vào cơ sở dữ liệu.
        /// Nút lưu được vô hiệu hóa tạm thời để ngăn ngừa tạo giao dịch trùng lặp khi nhấn liên tục.
        /// </summary>
        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // 1. Kiểm tra toàn bộ dữ liệu nhập trên form (bao gồm số dư tài khoản khả dụng)
            if (!ValidateFormData(out int maTaiKhoan, out int maDanhMuc, out decimal soTien, out DateTime ngayGiaoDich, out string noiDungCombined))
            {
                return;
            }

            // 2. Thực thi lưu giao dịch (với khóa nút chống double-submit)
            btnSubmit.IsEnabled = false;
            try
            {
                ExecuteSaveTransaction(currentUserId, maTaiKhoan, maDanhMuc, soTien, ngayGiaoDich, noiDungCombined);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                string msg = ex.Message ?? string.Empty;
                if (msg.Contains("50016") ||
                    msg.IndexOf("số dư", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("không đủ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("balance", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var selectedAcc = cboTaiKhoan.SelectedItem as TaiKhoanDTO;
                    string tenTk = selectedAcc?.TenTaiKhoan ?? "được chọn";
                    decimal soDuHienCo = selectedAcc?.SoDu ?? 0;
                    decimal thieu = soTien > soDuHienCo ? (soTien - soDuHienCo) : 0;

                    string chiTiet =
                        $"Số dư tài khoản không đủ để hoàn tất giao dịch!\n\n" +
                        $"• Tài khoản nguồn: {tenTk}\n" +
                        $"• Số dư hiện tại: {soDuHienCo:N0} đ\n" +
                        $"• Số tiền giao dịch: {soTien:N0} đ" +
                        (thieu > 0 ? $"\n• Còn thiếu: {thieu:N0} đ" : "") + "\n\n" +
                        $"Vui lòng kiểm tra lại số dư hoặc chọn tài khoản khác có đủ số dư.";

                    Controls.CustomMessageBox.ShowWarning(chiTiet, "Số dư tài khoản không đủ", this);
                }
                else
                {
                    Controls.CustomMessageBox.ShowError(ex.Message ?? "Đã xảy ra lỗi không xác định trong quá trình thực hiện.", "Lỗi thực hiện", this);
                }
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của các trường trên form: nội dung, số tiền, tài khoản, danh mục và ngày giao dịch.
        /// Đồng thời kiểm tra kỹ số dư khả dụng khi là giao dịch Chi tiêu.
        /// </summary>
        private bool ValidateFormData(out int maTaiKhoan, out int maDanhMuc, out decimal soTien, out DateTime ngayGiaoDich, out string noiDungCombined)
        {
            maTaiKhoan = 0;
            maDanhMuc = 0;
            soTien = 0;
            ngayGiaoDich = DateTime.Today;
            noiDungCombined = string.Empty;

            // Nội dung được truyền bằng SqlParameter nên có thể cho phép dấu câu thông dụng.
            var contentValidation = InputValidationHelper.ValidateRequiredText(txtNoiDung.Text, "Nội dung giao dịch", minLength: 1, maxLength: 255);
            if (!contentValidation.IsValid)
            {
                Controls.CustomMessageBox.ShowWarning(contentValidation.ErrorMessage, "Cảnh báo", this);
                txtNoiDung.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtGhiChu.Text) && txtGhiChu.Text.Trim().Length > 255)
            {
                Controls.CustomMessageBox.ShowWarning("Ghi chú không được vượt quá 255 ký tự.", "Cảnh báo", this);
                txtGhiChu.Focus();
                return false;
            }

            // Kiểm tra số tiền phải lớn hơn 0
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền", out decimal parsedSoTien, out string errSoTien))
            {
                Controls.CustomMessageBox.ShowWarning(errSoTien, "Cảnh báo", this);
                txtSoTien.Focus();
                return false;
            }
            soTien = parsedSoTien;

            // Kiểm tra tài khoản
            if (cboTaiKhoan.SelectedValue == null || !int.TryParse(cboTaiKhoan.SelectedValue.ToString(), out int parsedTk) || parsedTk <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn tài khoản giao dịch hợp lệ.", "Cảnh báo", this);
                cboTaiKhoan.Focus();
                return false;
            }
            maTaiKhoan = parsedTk;

            // Kiểm tra số dư tài khoản chi tiết nếu là giao dịch CHI TIÊU
            if (_currentLoai == "CHI")
            {
                var selectedAcc = cboTaiKhoan.SelectedItem as TaiKhoanDTO;
                if (selectedAcc == null && maTaiKhoan > 0)
                {
                    int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                    selectedAcc = _taiKhoanBUS.GetById(currentUserId, maTaiKhoan);
                }

                if (selectedAcc != null)
                {
                    decimal soDuHienTai = selectedAcc.SoDu;
                    decimal soDuKhaDung = soDuHienTai;

                    // Nếu đang sửa giao dịch CHI trên cùng tài khoản nguồn,
                    // số dư khả dụng thực tế trước giao dịch là số dư hiện tại cộng lại số tiền của giao dịch đang sửa
                    if (_editingItem != null && _editingItem.LoaiGiaoDich == "CHI" && _editingItem.MaTaiKhoan == maTaiKhoan)
                    {
                        soDuKhaDung += _editingItem.SoTien;
                    }

                    if (soTien > soDuKhaDung)
                    {
                        decimal soTienThieu = soTien - soDuKhaDung;
                        string chiTietLoi =
                            $"Số dư tài khoản không đủ để thực hiện giao dịch chi tiêu này!\n\n" +
                            $"• Tài khoản nguồn: {selectedAcc.TenTaiKhoan}\n" +
                            $"• Số dư khả dụng: {soDuKhaDung:N0} đ\n" +
                            $"• Số tiền cần chi: {soTien:N0} đ\n" +
                            $"• Số tiền còn thiếu: {soTienThieu:N0} đ\n\n" +
                            $"Vui lòng kiểm tra lại số tiền, nạp thêm tiền hoặc chọn tài khoản khác có đủ số dư.";

                        Controls.CustomMessageBox.ShowWarning(chiTietLoi, "Số dư tài khoản không đủ", this);
                        if (_editingItem == null)
                        {
                            txtSoTien.Focus();
                            txtSoTien.SelectAll();
                        }
                        else
                        {
                            cboTaiKhoan.Focus();
                        }
                        return false;
                    }
                }
            }

            // Kiểm tra danh mục
            if (cboDanhMuc.SelectedValue == null || !int.TryParse(cboDanhMuc.SelectedValue.ToString(), out int parsedDm) || parsedDm <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn danh mục cho giao dịch.", "Cảnh báo", this);
                cboDanhMuc.Focus();
                return false;
            }
            maDanhMuc = parsedDm;

            // Kiểm tra ngày giao dịch
            ngayGiaoDich = dpNgayGiaoDich.SelectedDate ?? DateTime.Today;
            if (ngayGiaoDich.Date > DateTime.Today)
            {
                Controls.CustomMessageBox.ShowWarning("Ngày giao dịch không được lớn hơn ngày hiện tại. Hãy dùng giao dịch định kỳ cho khoản tương lai.", "Ngày không hợp lệ", this);
                dpNgayGiaoDich.Focus();
                return false;
            }

            // Ghép nội dung kèm ghi chú nếu có
            string baseNoiDung = txtNoiDung.Text.Trim();
            string ghiChu = txtGhiChu.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ghiChu) && !baseNoiDung.Contains(ghiChu))
            {
                baseNoiDung = $"{baseNoiDung} ({ghiChu})";
            }
            if (baseNoiDung.Length > 255)
            {
                Controls.CustomMessageBox.ShowWarning("Tổng độ dài nội dung và ghi chú không được vượt quá 255 ký tự.", "Nội dung quá dài", this);
                txtGhiChu.Focus();
                return false;
            }
            noiDungCombined = baseNoiDung;

            return true;
        }

        /// <summary>
        /// Thực thi cập nhật hoặc thêm mới đối tượng giao dịch thông qua GiaoDichBUS.
        /// </summary>
        private void ExecuteSaveTransaction(int currentUserId, int maTaiKhoan, int maDanhMuc, decimal soTien, DateTime ngayGiaoDich, string noiDung)
        {
            if (_editingItem != null)
            {
                _editingItem.MaTaiKhoan = maTaiKhoan;
                _editingItem.MaDanhMuc = maDanhMuc;
                // Cố định số tiền ban đầu của giao dịch khi sửa: không cho phép thay đổi số tiền
                _editingItem.LoaiGiaoDich = _currentLoai;
                _editingItem.NoiDung = noiDung;
                _editingItem.NgayGiaoDich = ngayGiaoDich;

                _giaoDichBUS.Update(_editingItem);
                Controls.CustomMessageBox.ShowSuccess("Đã cập nhật giao dịch thành công!", "Thông báo", this);
            }
            else
            {
                var newGiaoDich = new GiaoDichDTO
                {
                    MaNguoiDung = currentUserId,
                    MaTaiKhoan = maTaiKhoan,
                    MaDanhMuc = maDanhMuc,
                    SoTien = soTien,
                    LoaiGiaoDich = _currentLoai,
                    NoiDung = noiDung,
                    NgayGiaoDich = ngayGiaoDich,
                    Nguon = "NHAP_TAY"
                };

                _giaoDichBUS.Insert(newGiaoDich);
                Controls.CustomMessageBox.ShowSuccess("Đã thêm giao dịch và cập nhật số dư thành công!", "Thông báo", this);
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
