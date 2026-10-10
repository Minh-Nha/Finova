using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DTO;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoTransactionControl : UserControl
    {
        private List<BaoCaoDanhMucDTO> _categoryList = new();
        private List<GiaoDichDTO> _transactionList = new();

        public BaoCaoTransactionControl()
        {
            InitializeComponent();
        }

        public void BindData(List<BaoCaoDanhMucDTO>? categories, List<GiaoDichDTO>? transactions)
        {
            _categoryList = categories ?? new List<BaoCaoDanhMucDTO>();
            _transactionList = transactions ?? new List<GiaoDichDTO>();

            // Category table
            icCategoryTable.ItemsSource = _categoryList;
            txtTableEmpty.Visibility = _categoryList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            // Transaction table
            FilterTransactions();
        }

        private void ReportTab_Checked(object sender, RoutedEventArgs e)
        {
            if (panelCategoryTable == null || panelTxTable == null || panelTxFilter == null) return;

            if (tabCategories.IsChecked == true)
            {
                panelCategoryTable.Visibility = Visibility.Visible;
                panelTxTable.Visibility = Visibility.Collapsed;
                panelTxFilter.Visibility = Visibility.Collapsed;
            }
            else
            {
                panelCategoryTable.Visibility = Visibility.Collapsed;
                panelTxTable.Visibility = Visibility.Visible;
                panelTxFilter.Visibility = Visibility.Visible;
                FilterTransactions();
            }
        }

        private void CbTxType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterTransactions();
        }

        private void TxtSearchTx_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterTransactions();
        }

        private void FilterTransactions()
        {
            if (icTransactionsTable == null || _transactionList == null) return;

            var list = _transactionList.AsEnumerable();

            // Loại GD filter
            if (cbTxType?.SelectedIndex == 1) // Thu
            {
                list = list.Where(t => t.LoaiGiaoDich == "THU");
            }
            else if (cbTxType?.SelectedIndex == 2) // Chi
            {
                list = list.Where(t => t.LoaiGiaoDich == "CHI");
            }

            // Keyword search
            string keyword = txtSearchTx?.Text?.Trim().ToLowerInvariant() ?? "";
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(t =>
                    (t.TenDanhMuc?.ToLowerInvariant().Contains(keyword) ?? false) ||
                    (t.TenTaiKhoan?.ToLowerInvariant().Contains(keyword) ?? false) ||
                    (t.NoiDung?.ToLowerInvariant().Contains(keyword) ?? false) ||
                    t.SoTien.ToString().Contains(keyword));
            }

            var filteredList = list.ToList();
            icTransactionsTable.ItemsSource = filteredList;
            txtTxEmpty.Visibility = filteredList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
