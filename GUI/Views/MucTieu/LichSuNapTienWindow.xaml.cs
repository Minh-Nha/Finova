using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class LichSuNapTienWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private readonly MucTieuDTO _goal;

        public LichSuNapTienWindow(MucTieuDTO goal)
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
            _goal = goal ?? throw new ArgumentNullException(nameof(goal));

            LoadHistory();
        }

        private void LoadHistory()
        {
            txtTitle.Text = $"Lịch sử nạp: {_goal.TenMucTieu}";
            txtSubtitle.Text = $"Đã tích lũy: {_goal.SoTienHienTaiFormatted} / {_goal.SoTienMucTieuFormatted}";

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                borderEmpty.Visibility = Visibility.Visible;
                scrollList.Visibility = Visibility.Collapsed;
                return;
            }

            try
            {
                var list = _mucTieuBUS.GetLichSuNapTien(userId, _goal.MaMucTieu);
                if (list == null || list.Count == 0)
                {
                    borderEmpty.Visibility = Visibility.Visible;
                    scrollList.Visibility = Visibility.Collapsed;
                }
                else
                {
                    borderEmpty.Visibility = Visibility.Collapsed;
                    scrollList.Visibility = Visibility.Visible;
                    icHistory.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow ?? this.Owner as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải lịch sử nạp tiền: " + ex.Message, "Lỗi kết nối", mainWindow);
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
