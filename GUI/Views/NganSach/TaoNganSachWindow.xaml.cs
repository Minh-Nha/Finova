using System;
using System.Collections.Generic;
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
    public partial class TaoNganSachWindow : Window
    {
        private readonly NganSachBUS _nganSachBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private readonly BaoCaoBUS _baoCaoBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiRequest;
        private bool _isUserCustomName = false;
        private bool _isUpdatingDates = false;
        private readonly AIBudgetReviewDTO? _initialDraft;

        public bool IsCreated { get; private set; } = false;

        public TaoNganSachWindow()
        {
            InitializeComponent();
            _nganSachBUS = new NganSachBUS();
            _danhMucBUS = new DanhMucBUS();
            _baoCaoBUS = new BaoCaoBUS();

            CurrencyInputHelper.Attach(txtHanMuc);

            Loaded += TaoNganSachWindow_Loaded;

            txtTenNganSach.TextChanged += (s, e) =>
            {
                if (txtTenNganSach.IsFocused)
                {
                    _isUserCustomName = !string.IsNullOrWhiteSpace(txtTenNganSach.Text);
                }
                ClearError();
            };

            txtHanMuc.TextChanged += (s, e) => ClearError();

            this.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    BtnClose_Click(this, new RoutedEventArgs());
                }
            };
        }

        public TaoNganSachWindow(AIBudgetReviewDTO draft) : this()
        {
            _initialDraft = draft;
        }

        private void TaoNganSachWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            SetCycleDates("THANG_NAY");
            if (_initialDraft != null)
            {
                var category = (cboDanhMuc.ItemsSource as IEnumerable<DanhMucDTO>)?
                    .FirstOrDefault(x => string.Equals(x.TenDanhMuc, _initialDraft.TenDanhMuc, StringComparison.CurrentCultureIgnoreCase));
                if (category != null) cboDanhMuc.SelectedValue = category.MaDanhMuc;
                dpNgayBatDau.SelectedDate = _initialDraft.NgayBatDau;
                dpNgayKetThuc.SelectedDate = _initialDraft.NgayKetThuc;
                txtTenNganSach.Text = _initialDraft.TenNganSach;
                CurrencyInputHelper.SetAmount(txtHanMuc, _initialDraft.Draft.HanMuc);
                aiQuickEntry.Status = "Bản nháp đang chờ bạn kiểm tra và xác nhận tạo.";
            }
        }

        private void LoadCategories()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            // Lấy danh mục đang hoạt động (áp dụng theo mô hình danh mục mới không phân loại Thu/Chi)
            var categories = _danhMucBUS.GetList(userId, null, true, null, null)
                .FindAll(c => c.ApDungNganSach);

            cboDanhMuc.ItemsSource = categories;
            cboDanhMuc.DisplayMemberPath = "TenHienThi";
            cboDanhMuc.SelectedValuePath = "MaDanhMuc";

            if (categories.Count > 0)
            {
                cboDanhMuc.SelectedIndex = 0;
            }
            else
            {
                ShowError("Bạn chưa có danh mục nào đang hoạt động. Vui lòng tạo hoặc kích hoạt danh mục trước khi lập ngân sách.");
                btnSave.IsEnabled = false;
            }
        }

        private void CboDanhMuc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ClearError();
            UpdateSuggestedName();
        }

        private void Cycle_Checked(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded || dpNgayBatDau == null || dpNgayKetThuc == null) return;

            if (rbThangNay?.IsChecked == true)
            {
                SetCycleDates("THANG_NAY");
            }
            else if (rbThangToi?.IsChecked == true)
            {
                SetCycleDates("THANG_TOI");
            }
            else if (rbQuyNay?.IsChecked == true)
            {
                SetCycleDates("QUY_NAY");
            }
        }

        private void SetCycleDates(string cycle)
        {
            if (dpNgayBatDau == null || dpNgayKetThuc == null) return;

            _isUpdatingDates = true;
            DateTime now = DateTime.Today;

            switch (cycle)
            {
                case "THANG_NAY":
                    dpNgayBatDau.SelectedDate = new DateTime(now.Year, now.Month, 1);
                    dpNgayKetThuc.SelectedDate = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
                    break;

                case "THANG_TOI":
                    DateTime nextMonth = now.AddMonths(1);
                    dpNgayBatDau.SelectedDate = new DateTime(nextMonth.Year, nextMonth.Month, 1);
                    dpNgayKetThuc.SelectedDate = new DateTime(nextMonth.Year, nextMonth.Month, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
                    break;

                case "QUY_NAY":
                    int currentQuarter = (now.Month - 1) / 3 + 1;
                    int startMonth = (currentQuarter - 1) * 3 + 1;
                    int endMonth = startMonth + 2;
                    dpNgayBatDau.SelectedDate = new DateTime(now.Year, startMonth, 1);
                    dpNgayKetThuc.SelectedDate = new DateTime(now.Year, endMonth, DateTime.DaysInMonth(now.Year, endMonth));
                    break;
            }

            _isUpdatingDates = false;
            UpdateSuggestedName();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            if (!_isUpdatingDates)
            {
                if (rbTuyChon != null) rbTuyChon.IsChecked = true;
                UpdateSuggestedName();
            }
            ClearError();
        }

        private void UpdateSuggestedName()
        {
            if (_isUserCustomName || txtTenNganSach == null || cboDanhMuc == null || dpNgayBatDau == null) return;

            if (cboDanhMuc.SelectedItem is DanhMucDTO cat)
            {
                DateTime start = dpNgayBatDau.SelectedDate ?? DateTime.Today;
                txtTenNganSach.Text = $"{cat.TenDanhMuc} tháng {start.Month}/{start.Year}";
            }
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
            _aiRequest?.Cancel();
            this.DialogResult = false;
            this.Close();
        }

        private async void BtnAISuggest_Click(object sender, RoutedEventArgs e)
        {
            await SuggestBudgetAsync();
        }

        private async Task SuggestBudgetAsync()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0 || cboDanhMuc.SelectedItem is not DanhMucDTO category)
            {
                aiQuickEntry.Status = "Vui lòng chọn danh mục trước khi yêu cầu AI gợi ý.";
                return;
            }
            if (!dpNgayBatDau.SelectedDate.HasValue || !dpNgayKetThuc.SelectedDate.HasValue ||
                dpNgayBatDau.SelectedDate.Value.Date > dpNgayKetThuc.SelectedDate.Value.Date)
            {
                aiQuickEntry.Status = "Vui lòng chọn khoảng thời gian ngân sách hợp lệ.";
                return;
            }

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(65));
            aiQuickEntry.SetBusy(true);
            aiQuickEntry.Status = "Đang tổng hợp lịch sử chi tiêu và xin gợi ý từ AI...";

            try
            {
                DateTime historyEnd = DateTime.Today;
                DateTime historyStart = historyEnd.AddDays(-89);
                var historyFilter = new BaoCaoFilterDTO
                {
                    MaNguoiDung = userId,
                    LoaiBoLoc = "TUY_CHON",
                    TuNgay = historyStart,
                    DenNgay = historyEnd
                };
                BaoCaoDataDTO history = await Task.Run(
                    () => _baoCaoBUS.GetBaoCaoData(userId, historyFilter), _aiRequest.Token);
                var categoryHistory = history.DanhMucList.FirstOrDefault(x => x.MaDanhMuc == category.MaDanhMuc);
                decimal spent = categoryHistory?.TongChi ?? 0;
                int transactionCount = categoryHistory?.SoGiaoDich ?? 0;

                string prompt = AIBudgetDraftParser.BuildSystemPrompt(
                    category.TenDanhMuc,
                    dpNgayBatDau.SelectedDate.Value.Date,
                    dpNgayKetThuc.SelectedDate.Value.Date,
                    spent, transactionCount, 90);
                string goal = aiQuickEntry.Prompt;
                string request = goal.Length == 0
                    ? "Hãy đề xuất hạn mức phù hợp từ dữ liệu đã cung cấp."
                    : "Mục tiêu bổ sung của người dùng: " + goal;
                string provider = aiQuickEntry.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(prompt, request, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", request) }, prompt, _aiRequest.Token);

                if (!result.Success)
                {
                    aiQuickEntry.Status = result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
                    return;
                }
                if (!AIBudgetDraftParser.TryParse(result.Content, out var draft, out string error))
                {
                    aiQuickEntry.Status = error;
                    return;
                }

                CurrencyInputHelper.SetAmount(txtHanMuc, draft.HanMuc);
                var review = new AIBudgetReviewDTO
                {
                    Draft = draft,
                    TenDanhMuc = category.TenDanhMuc,
                    TenNganSach = txtTenNganSach.Text?.Trim() ?? $"Ngân sách {category.TenDanhMuc}",
                    NgayBatDau = dpNgayBatDau.SelectedDate.Value.Date,
                    NgayKetThuc = dpNgayKetThuc.SelectedDate.Value.Date
                };
                AIReviewDraftStore.Add(userId, "NGAN_SACH", review.TenNganSach,
                    $"{category.TenDanhMuc} · hạn mức {draft.HanMuc:N0} đ", provider, review);
                aiQuickEntry.Status = $"Gợi ý {(provider == "OLLAMA" ? "Ollama" : "GPT")}: {draft.LyDo} Hãy kiểm tra trước khi tạo.";
            }
            catch (OperationCanceledException)
            {
                aiQuickEntry.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiQuickEntry.Status = "Không thể gợi ý ngân sách: " + ex.Message;
            }
            finally
            {
                aiQuickEntry.SetBusy(false);
            }
        }

        private bool _isSaving = false;

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_isSaving) return;
            _isSaving = true;
            btnSave.IsEnabled = false;

            try
            {
                ClearError();

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    ShowError("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                    return;
                }

                // 1. Kiểm tra danh mục
                if (cboDanhMuc.SelectedValue == null || !(cboDanhMuc.SelectedValue is int catId) || catId <= 0)
                {
                    ShowError("Vui lòng chọn danh mục chi tiêu cho ngân sách.");
                    cboDanhMuc.Focus();
                    return;
                }

                // 2. Validate Tên ngân sách
                string name = txtTenNganSach.Text?.Trim() ?? string.Empty;
                if (!InputValidationHelper.ValidateRequiredText(name, "Tên ngân sách", out string errName, minLength: 2, maxLength: 100))
                {
                    ShowError(errName);
                    txtTenNganSach.Focus();
                    return;
                }

                // 3. Validate Ngày
                if (!dpNgayBatDau.SelectedDate.HasValue)
                {
                    ShowError("Vui lòng chọn ngày bắt đầu ngân sách.");
                    dpNgayBatDau.Focus();
                    return;
                }

                if (!dpNgayKetThuc.SelectedDate.HasValue)
                {
                    ShowError("Vui lòng chọn ngày kết thúc ngân sách.");
                    dpNgayKetThuc.Focus();
                    return;
                }

                DateTime startDate = dpNgayBatDau.SelectedDate.Value.Date;
                DateTime endDate = dpNgayKetThuc.SelectedDate.Value.Date;

                if (startDate > endDate)
                {
                    ShowError("Ngày bắt đầu không được sau ngày kết thúc.");
                    return;
                }

                // 4. Validate Hạn mức
                string limitStr = txtHanMuc.Text?.Trim() ?? string.Empty;
                if (!InputValidationHelper.ValidatePositiveNumber(limitStr, "Hạn mức ngân sách", out decimal limit, out string errLimit))
                {
                    ShowError(errLimit);
                    txtHanMuc.Focus();
                    return;
                }

                var dto = new NganSachDTO
                {
                    MaNguoiDung = userId,
                    TenNganSach = name,
                    MaDanhMuc = catId,
                    NgayBatDau = startDate,
                    NgayKetThuc = endDate,
                    TongNganSach = limit,
                    TrangThai = true
                };

                bool success = _nganSachBUS.Insert(dto, out string busError);
                if (!success)
                {
                    ShowError(busError);
                    Controls.CustomMessageBox.ShowWarning(busError, "Không thể tạo ngân sách", this);
                    return;
                }

                IsCreated = true;
                Controls.CustomMessageBox.ShowSuccess("Tạo ngân sách mới thành công!", "Thông báo", this);
                this.DialogResult = true;
                this.Close();
            }
            finally
            {
                _isSaving = false;
                btnSave.IsEnabled = true;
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

        private void ClearError()
        {
            if (lblError != null && lblError.Visibility == Visibility.Visible)
            {
                lblError.Text = string.Empty;
                lblError.Visibility = Visibility.Collapsed;
            }
        }
    }
}
