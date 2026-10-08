using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class GiaoDichView : UserControl
    {
        private ObservableCollection<TransactionItem> _transactions;

        public GiaoDichView()
        {
            InitializeComponent();
            LoadMockData();
        }

        private void LoadMockData()
        {
            _transactions = new ObservableCollection<TransactionItem>
            {
                new TransactionItem { Ngay = "14/09/2026", Icon = "🍜", NoiDung = "Ăn trưa văn phòng", GhiChu = "", DanhMuc = "Ăn uống", DanhMucBg = "#FDEAEA", DanhMucFg = "#E6513A", TaiKhoan = "MoMo", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-85.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "10/09/2026", Icon = "💼", NoiDung = "Lương tháng 9", GhiChu = "Lương net tháng 9", DanhMuc = "Lương", DanhMucBg = "#E8F6ED", DanhMucFg = "#2ECC71", TaiKhoan = "Vietcombank", Loai = "THU", LoaiBg = "#E8F6ED", LoaiFg = "#2ECC71", SoTien = "+16.500.000 đ", SoTienColor = "#2ECC71", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "09/09/2026", Icon = "🛒", NoiDung = "Mua sắm Vinmart", GhiChu = "", DanhMuc = "Mua sắm", DanhMucBg = "#FEF9E7", DanhMucFg = "#F39C12", TaiKhoan = "MoMo", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-350.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "08/09/2026", Icon = "💡", NoiDung = "Tiền điện tháng 9", GhiChu = "EVN", DanhMuc = "Hóa đơn", DanhMucBg = "#E8F6ED", DanhMucFg = "#2ECC71", TaiKhoan = "MoMo", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-420.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "07/09/2026", Icon = "🎁", NoiDung = "Thưởng dự án Q3", GhiChu = "", DanhMuc = "Thưởng", DanhMucBg = "#FEF9E7", DanhMucFg = "#F39C12", TaiKhoan = "Vietcombank", Loai = "THU", LoaiBg = "#E8F6ED", LoaiFg = "#2ECC71", SoTien = "+5.000.000 đ", SoTienColor = "#2ECC71", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "06/09/2026", Icon = "🚕", NoiDung = "Grab đi làm", GhiChu = "", DanhMuc = "Đi lại", DanhMucBg = "#EBF5FA", DanhMucFg = "#3498DB", TaiKhoan = "MoMo", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-65.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "05/09/2026", Icon = "🎬", NoiDung = "Xem phim CGV", GhiChu = "Avengers", DanhMuc = "Giải trí", DanhMucBg = "#F4EEFA", DanhMucFg = "#8E44AD", TaiKhoan = "Vietcombank", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-150.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "04/09/2026", Icon = "🥤", NoiDung = "Nước uống văn phòng", GhiChu = "", DanhMuc = "Ăn uống", DanhMucBg = "#FDEAEA", DanhMucFg = "#E6513A", TaiKhoan = "Tiền mặt", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-25.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" },
                new TransactionItem { Ngay = "03/09/2026", Icon = "💰", NoiDung = "Thu nhập freelance", GhiChu = "Dự án web tháng 9", DanhMuc = "Thu nhập khác", DanhMucBg = "#E8F6ED", DanhMucFg = "#2ECC71", TaiKhoan = "Vietcombank", Loai = "THU", LoaiBg = "#E8F6ED", LoaiFg = "#2ECC71", SoTien = "+3.200.000 đ", SoTienColor = "#2ECC71", TrangThaiIcon = "⏱", TrangThai = "Chờ xử lý", TrangThaiColor = "#F39C12" },
                new TransactionItem { Ngay = "02/09/2026", Icon = "💡", NoiDung = "Internet VNPT", GhiChu = "", DanhMuc = "Hóa đơn", DanhMucBg = "#E8F6ED", DanhMucFg = "#2ECC71", TaiKhoan = "MoMo", Loai = "CHI", LoaiBg = "#FDEAEA", LoaiFg = "#E6513A", SoTien = "-250.000 đ", SoTienColor = "#E6513A", TrangThaiIcon = "✔", TrangThai = "Hoàn thành", TrangThaiColor = "#2ECC71" }
            };
            
            dgTransactions.ItemsSource = _transactions;
        }

        private void BtnThemGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var wd = new ThemGiaoDichWindow();
                wd.Owner = mainWindow ?? Window.GetWindow(this);
                wd.ShowDialog();
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private void BtnSuaGiaoDich_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as TransactionItem;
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
                        dgTransactions.Items.Refresh();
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
            var item = button?.DataContext as TransactionItem;
            if (item != null)
            {
                var parentWindow = Window.GetWindow(this);
                bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc chắn muốn xóa giao dịch:\n{item.NoiDung} ({item.SoTien})?",
                    "Xác nhận xóa",
                    "Xóa giao dịch",
                    parentWindow);

                if (confirmed)
                {
                    _transactions.Remove(item);
                    Controls.CustomMessageBox.ShowSuccess("Đã xóa giao dịch thành công!", "Thông báo", parentWindow);
                }
            }
        }
    }

    public class TransactionItem
    {
        public string Ngay { get; set; }
        public string Icon { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public string DanhMuc { get; set; }
        public string DanhMucBg { get; set; }
        public string DanhMucFg { get; set; }
        public string TaiKhoan { get; set; }
        public string Loai { get; set; }
        public string LoaiBg { get; set; }
        public string LoaiFg { get; set; }
        public string SoTien { get; set; }
        public string SoTienColor { get; set; }
        public string TrangThaiIcon { get; set; }
        public string TrangThai { get; set; }
        public string TrangThaiColor { get; set; }
    }
}
