using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class CaiDatView : UserControl
    {
        public CaiDatView()
        {
            InitializeComponent();
            // Mặc định chọn tab Hồ sơ
            SwitchTab("HoSo");
        }

        private void BtnHoSo_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("HoSo");
        }

        private void BtnBaoMat_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("BaoMat");
        }

        private void BtnTuyChon_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("TuyChon");
        }

        private void SwitchTab(string tabName)
        {
            // Reset active styles
            BtnHoSo.Style = (Style)FindResource("SidebarItemStyle");
            BtnBaoMat.Style = (Style)FindResource("SidebarItemStyle");
            BtnTuyChon.Style = (Style)FindResource("SidebarItemStyle");
            BtnGoiDichVu.Style = (Style)FindResource("SidebarItemStyle");

            // Hide all content grids
            GridHoSo.Visibility = Visibility.Collapsed;
            GridBaoMat.Visibility = Visibility.Collapsed;
            GridTuyChon.Visibility = Visibility.Collapsed;

            // Activate selected tab
            switch (tabName)
            {
                case "HoSo":
                    BtnHoSo.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridHoSo.Visibility = Visibility.Visible;
                    break;
                case "BaoMat":
                    BtnBaoMat.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridBaoMat.Visibility = Visibility.Visible;
                    break;
                case "TuyChon":
                    BtnTuyChon.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridTuyChon.Visibility = Visibility.Visible;
                    break;
            }
        }
    }
}
