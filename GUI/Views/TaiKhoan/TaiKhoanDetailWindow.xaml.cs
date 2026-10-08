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

                // 1. Gán dữ liệu cho Mini Bank Card
                tbSoDu.Text = account.SoDuFormatted;
                tbMiniCardBrand.Text = account.CardBrandDisplay;
                tbMiniCardType.Text = account.CardTypeName;
                tbMiniCardNumber.Text = account.CardNumberDisplay;
                tbMiniCardHolder.Text = account.TenTaiKhoan.ToUpperInvariant();

                // Đổi giao diện màu sắc Mini Card theo loại tài khoản
                ApplyMiniCardTheme(account);

                // 2. Gán dữ liệu cho bảng chi tiết bên dưới
                tbMaTaiKhoan.Text = "#" + account.MaTaiKhoan;
                tbLoaiTaiKhoan.Text = account.LoaiTaiKhoanFormatted;
                tbNgayTao.Text = account.NgayTao != DateTime.MinValue ? account.NgayTao.ToString("dd/MM/yyyy HH:mm") : "(Không rõ)";
                tbSoTaiKhoan.Text = string.IsNullOrWhiteSpace(account.SoTaiKhoan) ? "(Không có)" : account.SoTaiKhoan;
                tbTenNganHang.Text = string.IsNullOrWhiteSpace(account.TenNganHang) ? "(Không có)" : account.TenNganHang;

                if (account.TrangThai)
                {
                    borderTrangThai.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7"));
                    tbTrangThai.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A"));
                    tbTrangThai.Text = "● Đang hoạt động";

                    borderMiniStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2510B981"));
                    tbMiniStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399"));
                    tbMiniStatus.Text = "● HOẠT ĐỘNG";
                }
                else
                {
                    borderTrangThai.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                    tbTrangThai.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
                    tbTrangThai.Text = "● Đã khóa";

                    borderMiniStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#25EF4444"));
                    tbMiniStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F87171"));
                    tbMiniStatus.Text = "● ĐÃ KHÓA";
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải chi tiết tài khoản: " + ex.Message, "Lỗi", this);
                this.Close();
            }
        }

        private void ApplyMiniCardTheme(TaiKhoanDTO account)
        {
            string startHex = account.CardGradStart;
            string endHex = account.CardGradEnd;
            string shadowHex = account.CardShadowColor;

            var gradBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };
            gradBrush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(startHex), 0.0));
            gradBrush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(endHex), 1.0));

            borderMiniCard.Background = gradBrush;
            miniCardShadow.Color = (Color)ColorConverter.ConvertFromString(shadowHex);

            if (account.IsCash)
            {
                pathContactless.Visibility = Visibility.Collapsed;
            }
            else
            {
                pathContactless.Visibility = Visibility.Visible;
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
