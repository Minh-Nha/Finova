using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class ThemGiaoDichWindow : Window
    {
        public ThemGiaoDichWindow()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Simulate saving transaction
            MessageBox.Show("Đã thêm giao dịch thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        // Allow dragging the window by clicking on the modal container
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
