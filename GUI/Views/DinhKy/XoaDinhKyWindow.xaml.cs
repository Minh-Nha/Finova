using System;
using System.Windows;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class XoaDinhKyWindow : Window
    {
        private readonly DinhKyDTO _dinhKy;
        private readonly DinhKyBUS _dinhKyBUS;

        public XoaDinhKyWindow(DinhKyDTO dinhKy)
        {
            InitializeComponent();
            _dinhKy = dinhKy ?? throw new ArgumentNullException(nameof(dinhKy));
            _dinhKyBUS = new DinhKyBUS();

            Loaded += XoaDinhKyWindow_Loaded;
        }

        private void XoaDinhKyWindow_Loaded(object sender, RoutedEventArgs e)
        {
            txtScheduleName.Text = _dinhKy.TenGiaoDich;
            txtScheduleDetails.Text = $"{_dinhKy.LoaiText} · {_dinhKy.SoTienFormatted} · {_dinhKy.TanSuatText}";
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
            this.DialogResult = false;
            this.Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                lblError.Text = "Phiên đăng nhập không hợp lệ.";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            bool success = _dinhKyBUS.XoaDinhKy(userId, _dinhKy.MaDinhKy, out string error);
            if (!success)
            {
                lblError.Text = error;
                lblError.Visibility = Visibility.Visible;
                return;
            }

            this.DialogResult = true;
            this.Close();
        }
    }
}
