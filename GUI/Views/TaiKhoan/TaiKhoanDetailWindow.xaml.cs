using System;
using System.Windows;
using System.Windows.Media;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class TaiKhoanDetailWindow : Window
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly int _maTaiKhoan;

        public TaiKhoanDetailWindow(int maTaiKhoan)
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            _maTaiKhoan = maTaiKhoan;

            LoadAccountDetail();
        }

        private void LoadAccountDetail()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi xác thực", this);
                this.Close();
                return;
            }

            try
            {
                var account = _taiKhoanBUS.GetById(userId, _maTaiKhoan);
                if (account == null)
                {
                    Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin tài khoản hoặc bạn không có quyền xem.", "Thông báo", this);
                    this.Close();
                    return;
                }

                tbSoDu.Text = account.SoDuFormatted;
                tbLoaiTien.Text = string.IsNullOrWhiteSpace(account.LoaiTien) ? "VND" : account.LoaiTien;
                tbTenTaiKhoan.Text = account.TenTaiKhoan;
                tbLoaiTaiKhoan.Text = account.LoaiTaiKhoanFormatted;
                tbNgayTao.Text = account.NgayTao.ToString("dd/MM/yyyy HH:mm");
                tbSoTaiKhoan.Text = string.IsNullOrWhiteSpace(account.SoTaiKhoan) ? "(Không có)" : account.SoTaiKhoanMasked;
                tbTenNganHang.Text = string.IsNullOrWhiteSpace(account.TenNganHang) ? "(Không có)" : account.TenNganHang;

                if (account.TrangThai)
                {
                    borderTrangThai.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7"));
                    tbTrangThai.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A"));
                    tbTrangThai.Text = "● Đang hoạt động";
                }
                else
                {
                    borderTrangThai.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                    tbTrangThai.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
                    tbTrangThai.Text = "● Đã khóa";
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải chi tiết tài khoản: " + ex.Message, "Lỗi", this);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
