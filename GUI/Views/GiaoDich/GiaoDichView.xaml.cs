using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class GiaoDichView : UserControl
    {
        private readonly GiaoDichBUS _giaoDichBUS;
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly DanhMucBUS _danhMucBUS;

        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private int _totalRecords = 0;

        private string? _currentLoai = null; // null: Tất cả, "THU", "CHI"
        private string? _currentKeyword = null;
        private int? _selectedTaiKhoanId = null;
        private int? _selectedDanhMucId = null;
        private DateTime? _tuNgay = null;
        private DateTime? _denNgay = null;

        public GiaoDichView()
        {
            InitializeComponent();

            _giaoDichBUS = new GiaoDichBUS();
            _taiKhoanBUS = new TaiKhoanBUS();
            _danhMucBUS = new DanhMucBUS();

            InitFilterControls();
            LoadData();
        }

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
                cboFilterTaiKhoan.ItemsSource = filterAccountList;
                cboFilterTaiKhoan.DisplayMemberPath = "TenTaiKhoan";
                cboFilterTaiKhoan.SelectedValuePath = "MaTaiKhoan";
                cboFilterTaiKhoan.SelectedIndex = 0;

                // Nạp danh mục cho bộ lọc
                var categories = _danhMucBUS.GetByUser(currentUserId);
                var filterCategoryList = new List<DanhMucDTO>
                {
                    new DanhMucDTO { MaDanhMuc = 0, TenDanhMuc = "-- Tất cả danh mục --", BieuTuong = "" }
                };
                filterCategoryList.AddRange(categories);
                cboFilterDanhMuc.ItemsSource = filterCategoryList;
                cboFilterDanhMuc.DisplayMemberPath = "TenHienThi";
                cboFilterDanhMuc.SelectedValuePath = "MaDanhMuc";
                cboFilterDanhMuc.SelectedIndex = 0;
            }
            catch
            {
                // Bỏ qua lỗi nạp bộ lọc ban đầu
            }
        }

        public async void LoadData()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                // Chưa đăng nhập hoặc phiên hết hạn
                ShowEmptyState(false);
                return;
            }

            pnlLoading.Visibility = Visibility.Visible;

            try
            {
                // 1. Chuẩn bị filter DTO
                var filter = new GiaoDichFilterDTO
                {
                    Page = _currentPage,
                    PageSize = _pageSize,
                    LoaiGiaoDich = _currentLoai,
                    Keyword = _currentKeyword,
                    MaTaiKhoan = _selectedTaiKhoanId,
                    MaDanhMuc = _selectedDanhMucId,
                    TuNgay = _tuNgay,
                    DenNgay = _denNgay
                };

                // 2. Lấy dữ liệu từ BUS trên background thread để UI mượt mà
                var (result, overview) = await System.Threading.Tasks.Task.Run(() => 
                    (_giaoDichBUS.GetByUser(currentUserId, filter), _giaoDichBUS.GetOverview(currentUserId)));

                _totalPages = result.TotalPages;
                _totalRecords = result.TotalRecords;

                // 3. Cập nhật thẻ KPI Tổng quan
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

                // 4. Cập nhật DataGrid và Empty State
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
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi tải danh sách giao dịch: " + ex.Message, "Lỗi hệ thống", Window.GetWindow(this));
            }
            finally
            {
                pnlLoading.Visibility = Visibility.Collapsed;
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
            txtPageSummary.Text = $"Hiển thị {Math.Min(_pageSize, _totalRecords - (_currentPage - 1) * _pageSize)} / {_totalRecords} giao dịch";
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
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                _currentKeyword = txtSearch.Text.Trim();
                btnClearSearch.Visibility = string.IsNullOrWhiteSpace(_currentKeyword) ? Visibility.Collapsed : Visibility.Visible;
                _currentPage = 1;
                LoadData();
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            _currentKeyword = null;
            btnClearSearch.Visibility = Visibility.Collapsed;
            txtSearchPlaceholder.Visibility = Visibility.Visible;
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
                var wd = new ThemGiaoDichWindow();
                wd.Owner = mainWindow ?? Window.GetWindow(this);
                if (wd.ShowDialog() == true)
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
            var button = sender as Button;
            var item = button?.DataContext as GiaoDichDTO;
            if (item != null)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    var wd = new ThemGiaoDichWindow(item);
                    wd.Owner = mainWindow ?? Window.GetWindow(this);
                    if (wd.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void BtnXoaGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as GiaoDichDTO;
            if (item != null)
            {
                int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (currentUserId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ.", "Cảnh báo", Window.GetWindow(this));
                    return;
                }

                var parentWindow = Window.GetWindow(this);
                bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc chắn muốn xóa giao dịch:\n\"{item.NoiDung}\" ({item.SoTienFormatted})?\n\nSố dư tài khoản liên quan sẽ được tự động hoàn tác.",
                    "Xác nhận xóa giao dịch",
                    "Xóa giao dịch",
                    parentWindow);

                if (confirmed)
                {
                    try
                    {
                        bool success = _giaoDichBUS.Delete(currentUserId, item.MaGiaoDich);
                        if (success)
                        {
                            Controls.CustomMessageBox.ShowSuccess("Đã xóa giao dịch và hoàn tác số dư tài khoản thành công!", "Thông báo", parentWindow);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        Controls.CustomMessageBox.ShowError("Lỗi khi xóa giao dịch: " + ex.Message, "Lỗi thực hiện", parentWindow);
                    }
                }
            }
        }
    }
}
