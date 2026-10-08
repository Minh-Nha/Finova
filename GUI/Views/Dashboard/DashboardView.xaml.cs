using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    /// <summary>
    /// Interaction logic for DashboardView.xaml
    /// Các thành phần xử lý được tổ chức theo các file partial class:
    /// - DashboardView.Data.cs: Tải dữ liệu BUS/DAL và cập nhật summary/cards/AI
    /// - DashboardView.Charts.cs: Biểu đồ thu chi, danh mục donut, tuần
    /// - DashboardView.Goals.cs: Quản lý mục tiêu tài chính
    /// - DashboardView.Budget.cs: Quản lý ngân sách
    /// - DashboardView.Notifications.cs: Quản lý hóa đơn sắp đến hạn
    /// - DashboardView.QuickActions.cs: Các nút thao tác nhanh
    /// - DashboardView.Navigation.cs: Hỗ trợ điều hướng chuyển view
    /// - DashboardView.Helpers.cs: Các helper định dạng giao diện
    /// </summary>
    public partial class DashboardView : UserControl
    {
        private readonly DashboardBUS _dashboardBUS = new DashboardBUS();
        private DashboardDataDTO _currentData = new DashboardDataDTO();
        private int _currentPeriodMonths = 6;

        public DashboardView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDashboardData();
        }
    }
}
