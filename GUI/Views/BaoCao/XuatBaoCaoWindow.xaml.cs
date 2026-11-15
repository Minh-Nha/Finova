using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class XuatBaoCaoWindow : Window
    {
        private readonly BaoCaoBUS _baoCaoBUS;
        private readonly BaoCaoFilterDTO _initialFilter;
        private readonly string _accountName;

        public XuatBaoCaoWindow() : this(new BaoCaoFilterDTO(), "Tất cả tài khoản")
        {
        }

        public XuatBaoCaoWindow(BaoCaoFilterDTO filter, string accountName = "Tất cả tài khoản")
        {
            InitializeComponent();
            _baoCaoBUS = new BaoCaoBUS();
            _initialFilter = filter ?? new BaoCaoFilterDTO();
            _accountName = accountName;

            dpTuNgay.SelectedDate = _initialFilter.TuNgay != DateTime.MinValue ? _initialFilter.TuNgay.Date : DateTime.Today.AddMonths(-1);
            dpDenNgay.SelectedDate = _initialFilter.DenNgay != DateTime.MinValue ? _initialFilter.DenNgay.Date : DateTime.Today;

            rbRangeCurrent.Content = $"Bộ lọc hiện tại ({_initialFilter.TuNgay:dd/MM} - {_initialFilter.DenNgay:dd/MM/yyyy})";
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void TimeRange_Checked(object sender, RoutedEventArgs e)
        {
            if (gridCustomDates == null) return;
            gridCustomDates.Visibility = rbRangeCustom.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                    return;
                }
                string userName = UserSession.CurrentUser?.HoTen ?? "Người dùng Finova";
                if (chkOverview.IsChecked != true && chkCategories.IsChecked != true &&
                    chkBudget.IsChecked != true && chkTransactions.IsChecked != true)
                {
                    Controls.CustomMessageBox.ShowWarning("Vui lòng chọn ít nhất một nội dung cần xuất.", "Thiếu nội dung", this);
                    return;
                }

                // 1. Xác định khoảng thời gian xuất
                DateTime tuNgay;
                DateTime denNgay;

                if (rbRangeCurrent.IsChecked == true)
                {
                    tuNgay = _initialFilter.TuNgay;
                    denNgay = _initialFilter.DenNgay;
                }
                else if (rbRangeThisMonth.IsChecked == true)
                {
                    var range = _baoCaoBUS.GetDateRangeForFilter("THANG_NAY");
                    tuNgay = range.TuNgay;
                    denNgay = range.DenNgay;
                }
                else if (rbRangeLastMonth.IsChecked == true)
                {
                    var range = _baoCaoBUS.GetDateRangeForFilter("THANG_TRUOC");
                    tuNgay = range.TuNgay;
                    denNgay = range.DenNgay;
                }
                else if (rbRangeThisYear.IsChecked == true)
                {
                    var range = _baoCaoBUS.GetDateRangeForFilter("NAM_NAY");
                    tuNgay = range.TuNgay;
                    denNgay = range.DenNgay;
                }
                else
                {
                    DateTime start = dpTuNgay.SelectedDate ?? DateTime.Today.AddMonths(-1);
                    DateTime end = dpDenNgay.SelectedDate ?? DateTime.Today;
                    if (start > end)
                    {
                        MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    tuNgay = start.Date;
                    denNgay = end.Date.AddDays(1).AddMilliseconds(-3);
                }

                // 2. Xác định định dạng tệp
                string ext;
                string filterStr;
                string formatCode;

                if (rbFormatPdf.IsChecked == true)
                {
                    ext = ".pdf";
                    filterStr = "Tài liệu PDF (*.pdf)|*.pdf";
                    formatCode = "PDF";
                }
                else if (rbFormatCsv.IsChecked == true)
                {
                    ext = ".csv";
                    filterStr = "Tệp CSV (Comma-separated values) (*.csv)|*.csv";
                    formatCode = "CSV";
                }
                else
                {
                    ext = ".xlsx";
                    filterStr = "Bảng tính Excel (*.xlsx)|*.xlsx";
                    formatCode = "XLSX";
                }

                // 3. Mở hộp thoại lưu tệp Windows
                var sfd = new SaveFileDialog
                {
                    Title = "Lưu tệp báo cáo tài chính",
                    Filter = filterStr,
                    DefaultExt = ext,
                    FileName = $"Finova_BaoCao_{tuNgay:yyyyMMdd}_{denNgay:yyyyMMdd}{ext}",
                    OverwritePrompt = true
                };

                if (sfd.ShowDialog() != true)
                {
                    return; // Người dùng nhấn hủy
                }

                string destinationPath = sfd.FileName;

                // 4. Lấy dữ liệu báo cáo
                var queryFilter = new BaoCaoFilterDTO
                {
                    MaNguoiDung = userId,
                    LoaiBoLoc = "TUY_CHON",
                    TuNgay = tuNgay,
                    DenNgay = denNgay,
                    MaTaiKhoan = _initialFilter.MaTaiKhoan
                };

                Mouse.OverrideCursor = Cursors.Wait;
                BaoCaoDataDTO data = await System.Threading.Tasks.Task.Run(() => _baoCaoBUS.GetBaoCaoData(userId, queryFilter));

                // 5. Cấu hình tùy chọn xuất
                var options = new BaoCaoExportOptionsDTO
                {
                    DinhDang = formatCode,
                    TuNgay = tuNgay,
                    DenNgay = denNgay,
                    MaTaiKhoan = _initialFilter.MaTaiKhoan,
                    TenTaiKhoan = _accountName,
                    BaoGomTongQuan = chkOverview.IsChecked == true,
                    BaoGomDanhMuc = chkCategories.IsChecked == true,
                    BaoGomNganSach = chkBudget.IsChecked == true,
                    BaoGomGiaoDich = chkTransactions.IsChecked == true,
                    FilePath = destinationPath
                };

                // 6. Thực thi xuất báo cáo
                await System.Threading.Tasks.Task.Run(() => _baoCaoBUS.ExportReport(data, options, userName));
                Mouse.OverrideCursor = null;

                // 7. Thông báo thành công và đề xuất mở tệp
                var result = MessageBox.Show(
                    $"Xuất báo cáo tài chính thành công!\n\nĐường dẫn: {destinationPath}\n\nBạn có muốn mở tệp vừa xuất ngay bây giờ không?",
                    "Xuất báo cáo thành công",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(destinationPath) { UseShellExecute = true });
                    }
                    catch (Exception exOpen)
                    {
                        MessageBox.Show($"Không thể mở tệp tự động: {exOpen.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }

                this.Close();
            }
            catch (IOException ioEx)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show(
                    $"Không thể ghi vào tệp đích. Tệp có thể đang được mở bởi ứng dụng khác (ví dụ: Microsoft Excel).\n\nChi tiết: {ioEx.Message}",
                    "Lỗi ghi tệp",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (UnauthorizedAccessException uEx)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show(
                    $"Không có quyền ghi vào thư mục được chọn. Vui lòng thử lưu vào vị trí khác (như Desktop hoặc Documents).\n\nChi tiết: {uEx.Message}",
                    "Từ chối quyền truy cập",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show(
                    $"Đã xảy ra lỗi trong quá trình xuất báo cáo: {ex.Message}",
                    "Lỗi xuất báo cáo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
