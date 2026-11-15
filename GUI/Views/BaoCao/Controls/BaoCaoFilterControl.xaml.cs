using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoFilterControl : UserControl
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private BaoCaoFilterDTO _currentFilter;
        private bool _isInitialized = false;

        public event EventHandler<BaoCaoFilterDTO>? FilterChanged;
        public event EventHandler? RefreshRequested;
        public event EventHandler? ExportRequested;

        public BaoCaoFilterDTO CurrentFilter => _currentFilter;

        public string SelectedAccountName
        {
            get
            {
                return (cbTaiKhoan.SelectedItem as AccountFilterOption)?.Name ?? "Tất cả tài khoản";
            }
        }

        public BaoCaoFilterControl()
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            _currentFilter = new BaoCaoFilterDTO
            {
                LoaiBoLoc = "THANG_NAY"
            };

            dpCustomTuNgay.SelectedDate = DateTime.Today.AddMonths(-1);
            dpCustomDenNgay.SelectedDate = DateTime.Today;
        }

        public void InitializeControl(int userId)
        {
            LoadAccounts(userId);
            _isInitialized = true;
        }

        private void LoadAccounts(int userId)
        {
            var options = new List<AccountFilterOption>
            {
                new(null, "Tất cả tài khoản")
            };

            try
            {
                var accounts = _taiKhoanBUS.GetByUser(userId);
                foreach (var tk in accounts)
                {
                    if (tk != null)
                        options.Add(new AccountFilterOption(tk.MaTaiKhoan, tk.TenTaiKhoan));
                }
            }
            catch
            {
                // Fallback nếu chưa kết nối được
            }

            cbTaiKhoan.ItemsSource = options;
            cbTaiKhoan.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized) return;

            if (rbHomNay.IsChecked == true)
                _currentFilter.LoaiBoLoc = "HOM_NAY";
            else if (rbTuanNay.IsChecked == true)
                _currentFilter.LoaiBoLoc = "TUAN_NAY";
            else if (rbThangNay.IsChecked == true)
                _currentFilter.LoaiBoLoc = "THANG_NAY";
            else if (rbThangTruoc.IsChecked == true)
                _currentFilter.LoaiBoLoc = "THANG_TRUOC";
            else if (rbQuyNay.IsChecked == true)
                _currentFilter.LoaiBoLoc = "QUY_NAY";
            else if (rbNamNay.IsChecked == true)
                _currentFilter.LoaiBoLoc = "NAM_NAY";
            else if (rbTuyChon.IsChecked == true)
            {
                _currentFilter.LoaiBoLoc = "TUY_CHON";
                borderCustomDates.Visibility = Visibility.Visible;
                return; // Đợi bấm "Áp dụng"
            }

            if (borderCustomDates != null)
                borderCustomDates.Visibility = Visibility.Collapsed;

            NotifyFilterChanged();
        }

        private void BtnApplyCustomDates_Click(object sender, RoutedEventArgs e)
        {
            DateTime start = dpCustomTuNgay.SelectedDate ?? DateTime.Today.AddMonths(-1);
            DateTime end = dpCustomDenNgay.SelectedDate ?? DateTime.Today;

            if (start > end)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentFilter.TuNgay = start;
            _currentFilter.DenNgay = end;
            _currentFilter.LoaiBoLoc = "TUY_CHON";

            NotifyFilterChanged();
        }

        private void CbTaiKhoan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized) return;

            if (cbTaiKhoan.SelectedItem is AccountFilterOption selectedItem)
            {
                _currentFilter.MaTaiKhoan = selectedItem.Id;
                NotifyFilterChanged();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            ExportRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NotifyFilterChanged()
        {
            FilterChanged?.Invoke(this, _currentFilter);
        }

        public sealed record AccountFilterOption(int? Id, string Name)
        {
            // Fallback cho các ControlTemplate ComboBox dùng SelectionBoxItem
            // trực tiếp thay vì áp dụng DisplayMemberPath/ItemTemplate.
            public override string ToString() => Name;
        }
    }
}
