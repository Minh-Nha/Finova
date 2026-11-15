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

namespace GUI.Views
{
    /// <summary>
    /// Giao diện quản lý danh sách giao dịch thu chi (GiaoDichView):
    /// - Hiển thị thẻ KPI tổng quan (Tổng thu, Tổng chi, Chênh lệch).
    /// - Bộ lọc đa chiều: Loại (Tất cả/Thu/Chi), Từ khóa, Tài khoản, Danh mục, Khoảng ngày.
    /// - Phân trang dữ liệu máy chủ bất đồng bộ.
    /// - Thêm mới, chỉnh sửa và xóa giao dịch kèm hoàn tác số dư.
    /// </summary>
    public partial class GiaoDichView : UserControl
    {
        private readonly GiaoDichBUS _giaoDichBUS;
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiSearchRequest;

        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private int _totalRecords = 0;
        private long _loadSequence = 0;

        private string? _currentLoai = null; // null: Tất cả, "THU", "CHI"
        private string? _currentKeyword = null;
        private int? _selectedTaiKhoanId = null;
        private int? _selectedDanhMucId = null;
        private DateTime? _tuNgay = null;
        private DateTime? _denNgay = null;

        private async void AITransactionSearch_AnalyzeRequested(object sender, RoutedEventArgs e)
        {
            string request = aiTransactionSearch.Prompt;
            if (string.IsNullOrWhiteSpace(request))
            {
                aiTransactionSearch.Status = "Hãy mô tả giao dịch cần tìm.";
                aiTransactionSearch.FocusPrompt();
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            _aiSearchRequest?.Cancel();
            _aiSearchRequest?.Dispose();
            _aiSearchRequest = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            aiTransactionSearch.SetBusy(true);
            aiTransactionSearch.Status = "Finova AI đang chuyển câu hỏi thành bộ lọc...";

            try
            {
                var accounts = _taiKhoanBUS.GetByUser(userId);
                var categories = _danhMucBUS.GetByUser(userId);
                string systemPrompt = AITransactionFilterParser.BuildSystemPrompt(DateTime.Today,
                    accounts.Select(x => x.TenTaiKhoan), categories.Select(x => x.TenDanhMuc));
                string provider = aiTransactionSearch.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(systemPrompt, request, _aiSearchRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", request) }, systemPrompt, _aiSearchRequest.Token);

                if (!result.Success)
                {
                    aiTransactionSearch.Status = result.ErrorMessage ?? "Không thể kết nối tới AI.";
                    return;
                }
                if (!AITransactionFilterParser.TryParse(result.Content, out var filter, out string error))
                {
                    aiTransactionSearch.Status = error;
                    return;
                }

                ApplyAITransactionFilter(filter, accounts, categories);
                aiTransactionSearch.Status = $"Đã áp dụng bộ lọc bằng {(provider == "OLLAMA" ? "Ollama" : "GPT")}.";
                LoadData();
            }
            catch (OperationCanceledException)
            {
                aiTransactionSearch.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiTransactionSearch.Status = "Không thể lọc bằng AI: " + ex.Message;
            }
            finally
            {
                aiTransactionSearch.SetBusy(false);
            }
        }

        private void ApplyAITransactionFilter(AITransactionFilterDTO filter,
            IReadOnlyCollection<TaiKhoanDTO> accounts, IReadOnlyCollection<DanhMucDTO> categories)
        {
            _currentPage = 1;
            _currentKeyword = string.IsNullOrWhiteSpace(filter.Keyword) ? null : filter.Keyword;
            _currentLoai = string.IsNullOrWhiteSpace(filter.LoaiGiaoDich) ? null : filter.LoaiGiaoDich;
            _tuNgay = filter.TuNgay;
            _denNgay = filter.DenNgay;
            _selectedTaiKhoanId = FindBestMatch(accounts, filter.TenTaiKhoan, x => x.TenTaiKhoan)?.MaTaiKhoan;
            _selectedDanhMucId = FindBestMatch(categories, filter.TenDanhMuc, x => x.TenDanhMuc)?.MaDanhMuc;

            txtSearch.Text = filter.Keyword;
            txtSearchPlaceholder.Visibility = string.IsNullOrWhiteSpace(filter.Keyword) ? Visibility.Visible : Visibility.Collapsed;
            btnClearSearch.Visibility = string.IsNullOrWhiteSpace(filter.Keyword) ? Visibility.Collapsed : Visibility.Visible;
            cboFilterTaiKhoan.SelectedValue = _selectedTaiKhoanId ?? 0;
            cboFilterDanhMuc.SelectedValue = _selectedDanhMucId ?? 0;
            dpFilterTuNgay.SelectedDate = _tuNgay;
            dpFilterDenNgay.SelectedDate = _denNgay;

            UpdateTabStyles(_currentLoai == "THU" ? btnTabThu : _currentLoai == "CHI" ? btnTabChi : btnTabTatCa);
        }

        private static T? FindBestMatch<T>(IEnumerable<T> items, string requested, Func<T, string> getName)
            where T : class
        {
            if (string.IsNullOrWhiteSpace(requested)) return null;
            string value = requested.Trim();
            return items.FirstOrDefault(x => string.Equals(getName(x), value, StringComparison.CurrentCultureIgnoreCase))
                ?? items.FirstOrDefault(x => getName(x).Contains(value, StringComparison.CurrentCultureIgnoreCase)
                    || value.Contains(getName(x), StringComparison.CurrentCultureIgnoreCase));
        }

        public GiaoDichView()
        {
            InitializeComponent();

            _giaoDichBUS = new GiaoDichBUS();
            _taiKhoanBUS = new TaiKhoanBUS();
            _danhMucBUS = new DanhMucBUS();

            InitFilterControls();
            LoadData();
        }

        /// <summary>
        /// Khởi tạo các danh sách dropdown bộ lọc tài khoản và danh mục cho người dùng hiện tại.
        /// </summary>
        private void InitFilterControls()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0) return;

            try
            {
                // Nạp danh sách tài khoản cho bộ lọc
                var accounts = _taiKhoanBUS.GetByUser(currentUserId);
                var filterAccountList = new List<TaiKhoanDTO>
                {
                    new TaiKhoanDTO { MaTaiKhoan = 0, TenTaiKhoan = "-- Tất cả tài khoản --" }
                };
                filterAccountList.AddRange(accounts);
                cboFilterTaiKhoan.DisplayMemberPath = "TenTaiKhoan";
                cboFilterTaiKhoan.SelectedValuePath = "MaTaiKhoan";
                cboFilterTaiKhoan.ItemsSource = filterAccountList;
                cboFilterTaiKhoan.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Không thể nạp bộ lọc tài khoản: " + ex.Message);
            }

            try
            {
                // Dropdown dùng TransactionCategoryItemTemplate trong XAML, không gán
                // DisplayMemberPath vì hai cơ chế hiển thị này loại trừ lẫn nhau.
                var categories = _danhMucBUS.GetByUser(currentUserId);
                var filterCategoryList = new List<DanhMucDTO>
                {
                    new DanhMucDTO { MaDanhMuc = 0, TenDanhMuc = "Tất cả danh mục", BieuTuong = "tags" }
                };
                filterCategoryList.AddRange(categories.FindAll(category => category != null));
                cboFilterDanhMuc.SelectedValuePath = "MaDanhMuc";
                cboFilterDanhMuc.ItemsSource = filterCategoryList;
                cboFilterDanhMuc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Không thể nạp bộ lọc danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Tải toàn bộ dữ liệu giao dịch và thẻ KPI tổng quan trên luồng phụ để đảm bảo giao diện phản hồi mượt mà.
        /// </summary>
        public async void LoadData()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                ShowEmptyState(false);
                return;
            }

            long currentSeq = ++_loadSequence;
            pnlLoading.Visibility = Visibility.Visible;

            try
            {
                // 1. Chuẩn bị tiêu chí lọc
                var filter = BuildFilterCriteria();

                // 2. Truy vấn dữ liệu từ BUS trên background thread
                var (result, overview) = await Task.Run(() => 
                    (_giaoDichBUS.GetByUser(currentUserId, filter), _giaoDichBUS.GetOverview(currentUserId, filter)));

                // Kiểm tra chống race condition: nếu có yêu cầu tải mới hơn, hủy cập nhật kết quả cũ
                if (currentSeq != _loadSequence)
                {
                    return;
                }

                _totalPages = result.TotalPages;
                _totalRecords = result.TotalRecords;

                // Tự động điều chỉnh trang nếu trang hiện tại vượt quá tổng số trang mới
                if (_totalPages > 0 && _currentPage > _totalPages)
                {
                    _currentPage = _totalPages;
                    LoadData();
                    return;
                }

                // 3. Cập nhật các thẻ KPI tổng quan
                UpdateOverviewCards(overview);

                // 4. Cập nhật bảng dữ liệu và phân trang
                UpdateTransactionDataGrid(result);
            }
            catch (Exception ex)
            {
                if (currentSeq == _loadSequence)
                {
                    Controls.CustomMessageBox.ShowError("Lỗi tải danh sách giao dịch: " + ex.Message, "Lỗi hệ thống", Window.GetWindow(this));
                }
            }
            finally
            {
                if (currentSeq == _loadSequence)
                {
                    pnlLoading.Visibility = Visibility.Collapsed;
                }
            }
        }

        /// <summary>
        /// Tạo đối tượng filter DTO từ các trạng thái bộ lọc trên form.
        /// </summary>
        private GiaoDichFilterDTO BuildFilterCriteria()
        {
            DateTime? tuNgayFilter = _tuNgay?.Date;
            DateTime? denNgayFilter = _denNgay != null ? _denNgay.Value.Date.AddDays(1).AddTicks(-1) : null;

            return new GiaoDichFilterDTO
            {
                Page = _currentPage,
                PageSize = _pageSize,
                LoaiGiaoDich = _currentLoai,
                Keyword = _currentKeyword,
                MaTaiKhoan = _selectedTaiKhoanId,
                MaDanhMuc = _selectedDanhMucId,
                TuNgay = tuNgayFilter,
                DenNgay = denNgayFilter
            };
        }

        /// <summary>
        /// Cập nhật các số liệu trên thẻ KPI: tổng thu, tổng chi và mức chênh lệch tài chính.
        /// </summary>
        private void UpdateOverviewCards(GiaoDichOverviewDTO overview)
        {
            txtChenhLech.Text = overview.ChenhLech >= 0 
                ? $"+ {overview.ChenhLech:N0} đ" 
                : $"- {Math.Abs(overview.ChenhLech):N0} đ";

            txtChenhLechSub.Text = overview.ChenhLech >= 0
                ? "Đang quản lý tài chính rất tốt. Thu nhập cao hơn chi tiêu."
                : "Chi tiêu đang vượt quá thu nhập. Hãy cân nhắc điều chỉnh ngân sách.";

            txtTongThu.Text = $"{overview.TongThu:N0} đ";
            txtTongThuSub.Text = $"{overview.SoGiaoDichThu} giao dịch thu nhập";

            txtTongChi.Text = $"{overview.TongChi:N0} đ";
            txtTongChiSub.Text = $"{overview.SoGiaoDichChi} giao dịch chi tiêu";
        }

        /// <summary>
        /// Cập nhật bảng DataGrid hoặc hiển thị màn hình rỗng nếu không có dữ liệu phù hợp.
        /// </summary>
        private void UpdateTransactionDataGrid(GiaoDichPagingResultDTO result)
        {
            if (result.Items.Count == 0)
            {
                bool isFiltering = !string.IsNullOrWhiteSpace(_currentKeyword) ||
                                   !string.IsNullOrWhiteSpace(_currentLoai) ||
                                   (_selectedTaiKhoanId != null && _selectedTaiKhoanId > 0) ||
                                   (_selectedDanhMucId != null && _selectedDanhMucId > 0) ||
                                   _tuNgay != null || _denNgay != null;

                ShowEmptyState(isFiltering);
            }
            else
            {
                pnlEmptyState.Visibility = Visibility.Collapsed;
                dgTransactions.Visibility = Visibility.Visible;
                dgTransactions.ItemsSource = result.Items;
                pnlPagination.Visibility = Visibility.Visible;
                RenderPaginationUi();
            }
        }

        private void ShowEmptyState(bool isFiltered)
        {
            dgTransactions.ItemsSource = null;
            dgTransactions.Visibility = Visibility.Collapsed;
            pnlEmptyState.Visibility = Visibility.Visible;
            pnlPagination.Visibility = Visibility.Collapsed;

            if (isFiltered)
            {
                txtEmptyTitle.Text = "Không tìm thấy giao dịch phù hợp";
                txtEmptyMessage.Text = "Không có kết quả nào khớp với tiêu chí tìm kiếm hoặc bộ lọc hiện tại. Vui lòng thử lại.";
                btnEmptyCta.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtEmptyTitle.Text = "Chưa có giao dịch";
                txtEmptyMessage.Text = "Hãy ghi nhận các khoản thu chi đầu tiên của bạn để bắt đầu quản lý tài chính.";
                btnEmptyCta.Visibility = Visibility.Visible;
            }
        }

        private void RenderPaginationUi()
        {
            int itemsOnCurrentPage = Math.Max(0, Math.Min(_pageSize, _totalRecords - (_currentPage - 1) * _pageSize));
            txtPageSummary.Text = $"Hiển thị {itemsOnCurrentPage} / {_totalRecords} giao dịch";
            txtPageInfo.Text = $"Trang {_currentPage} / {Math.Max(1, _totalPages)}";

            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < _totalPages;

            pnlPageButtons.Children.Clear();

            var activeStyle = (Style)FindResource("PillTabActiveStyle");
            var outlineStyle = (Style)FindResource("OutlineBtnStyle");

            int maxPagesToShow = 5;
            int startPage = Math.Max(1, _currentPage - 2);
            int endPage = Math.Min(_totalPages, startPage + maxPagesToShow - 1);
            if (endPage - startPage < maxPagesToShow - 1)
            {
                startPage = Math.Max(1, endPage - maxPagesToShow + 1);
            }

            for (int p = startPage; p <= endPage; p++)
            {
                int pageNum = p;
                var btn = new Button
                {
                    Content = pageNum.ToString(),
                    Style = pageNum == _currentPage ? activeStyle : outlineStyle,
                    Width = 36,
                    Height = 36,
                    Margin = new Thickness(0, 0, 6, 0),
                    Padding = new Thickness(0)
                };
                btn.Click += (s, e) =>
                {
                    _currentPage = pageNum;
                    LoadData();
                };
                pnlPageButtons.Children.Add(btn);
            }
        }

        private void BtnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadData();
            }
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                LoadData();
            }
        }

        private void BtnTabTatCa_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = null;
            UpdateTabStyles(btnTabTatCa);
            _currentPage = 1;
            LoadData();
        }

        private void BtnTabThu_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "THU";
            UpdateTabStyles(btnTabThu);
            _currentPage = 1;
            LoadData();
        }

        private void BtnTabChi_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "CHI";
            UpdateTabStyles(btnTabChi);
            _currentPage = 1;
            LoadData();
        }

        private void UpdateTabStyles(Button activeButton)
        {
            var activeStyle = (Style)FindResource("PillTabActiveStyle");
            var normalStyle = (Style)FindResource("PillTabStyle");

            btnTabTatCa.Style = normalStyle;
            btnTabThu.Style = normalStyle;
            btnTabChi.Style = normalStyle;

            activeButton.Style = activeStyle;
        }

        private void BtnBoLoc_Click(object sender, RoutedEventArgs e)
        {
            if (pnlFilterBox.Visibility == Visibility.Visible)
            {
                pnlFilterBox.Visibility = Visibility.Collapsed;
                iconFilterArrow.Kind = "ChevronDown";
            }
            else
            {
                pnlFilterBox.Visibility = Visibility.Visible;
                iconFilterArrow.Kind = "ChevronUp";
            }
        }

        private void BtnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            _selectedTaiKhoanId = cboFilterTaiKhoan.SelectedValue is int tkId && tkId > 0 ? tkId : null;
            _selectedDanhMucId = cboFilterDanhMuc.SelectedValue is int dmId && dmId > 0 ? dmId : null;
            _tuNgay = dpFilterTuNgay.SelectedDate;
            _denNgay = dpFilterDenNgay.SelectedDate;

            _currentPage = 1;
            LoadData();
        }

        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            cboFilterTaiKhoan.SelectedIndex = 0;
            cboFilterDanhMuc.SelectedIndex = 0;
            dpFilterTuNgay.SelectedDate = null;
            dpFilterDenNgay.SelectedDate = null;

            _selectedTaiKhoanId = null;
            _selectedDanhMucId = null;
            _tuNgay = null;
            _denNgay = null;

            _currentPage = 1;
            LoadData();
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                _currentKeyword = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();
                _currentPage = 1;
                LoadData();
            }
        }

        private void TxtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            txtSearchPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void TxtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearchPlaceholder.Visibility = Visibility.Visible;
                btnClearSearch.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtSearchPlaceholder.Visibility = Visibility.Collapsed;
                btnClearSearch.Visibility = Visibility.Visible;
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            txtSearchPlaceholder.Visibility = Visibility.Visible;
            btnClearSearch.Visibility = Visibility.Collapsed;
            _currentKeyword = null;
            _currentPage = 1;
            LoadData();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void BtnThemGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();

            try
            {
                var addDialog = new ThemGiaoDichWindow();
                if (mainWindow != null)
                {
                    addDialog.Owner = mainWindow;
                }

                if (addDialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private void BtnSuaGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.Tag as GiaoDichDTO
                    ?? (sender as FrameworkElement)?.DataContext as GiaoDichDTO;

            if (item != null)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                try
                {
                    var editDialog = new ThemGiaoDichWindow(item);
                    if (mainWindow != null)
                    {
                        editDialog.Owner = mainWindow;
                    }

                    if (editDialog.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    Controls.CustomMessageBox.ShowError(
                        "Không thể mở giao dịch để chỉnh sửa: " + ex.Message,
                        "Lỗi chỉnh sửa giao dịch",
                        mainWindow);
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void BtnXoaGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as FrameworkElement)?.Tag as GiaoDichDTO
                    ?? (sender as FrameworkElement)?.DataContext as GiaoDichDTO;

            if (item == null)
                return;

            var mainWindow = Window.GetWindow(this) as MainWindow;
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn.", "Cảnh báo", mainWindow);
                return;
            }

            string loaiText = item.LoaiGiaoDich == "THU" ? "thu nhập" : "chi tiêu";
            string msg = $"Bạn có chắc chắn muốn hủy giao dịch {loaiText} \"{item.NoiDung}\" với số tiền {item.SoTien:N0} đ?\n\n• Số dư tài khoản sẽ tự động được hoàn tác.\n• Giao dịch sẽ được chuyển sang trạng thái ĐÃ HỦY (không xóa hẳn khỏi cơ sở dữ liệu).";

            bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                msg,
                "Xác nhận hủy giao dịch",
                "Hủy giao dịch",
                mainWindow,
                isDanger: true);

            if (confirmed)
            {
                try
                {
                    bool success = _giaoDichBUS.Delete(currentUserId, item.MaGiaoDich);
                    if (success)
                    {
                        Controls.CustomMessageBox.ShowSuccess("Đã hủy giao dịch và hoàn tác số dư tài khoản thành công!", "Thông báo", mainWindow);
                        LoadData();
                    }
                    else
                    {
                        Controls.CustomMessageBox.ShowWarning("Không thể hủy giao dịch. Vui lòng thử lại sau.", "Cảnh báo", mainWindow);
                    }
                }
                catch (Exception ex)
                {
                    Controls.CustomMessageBox.ShowError("Lỗi hủy giao dịch: " + ex.Message, "Lỗi thực thi", mainWindow);
                }
            }
        }
    }
}
