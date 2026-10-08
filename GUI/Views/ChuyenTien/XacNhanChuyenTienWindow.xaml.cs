using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class XacNhanChuyenTienWindow : Window
    {
        public XacNhanChuyenTienWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void SetTransferDetails(string amount, string fromName, string fromIcon, string fromBal, string toName, string toIcon, string toBal, string note, string date, bool isRecurring)
        {
            if (txtConfirmAmount != null) txtConfirmAmount.Text = amount;
            if (txtConfirmFromName != null) txtConfirmFromName.Text = fromName;
            if (txtConfirmFromIcon != null) txtConfirmFromIcon.Text = fromIcon;
            if (txtConfirmFromBal != null) txtConfirmFromBal.Text = fromBal;
            if (txtConfirmToName != null) txtConfirmToName.Text = toName;
            if (txtConfirmToIcon != null) txtConfirmToIcon.Text = toIcon;
            if (txtConfirmToBal != null) txtConfirmToBal.Text = toBal;
            if (txtConfirmNote != null) txtConfirmNote.Text = string.IsNullOrWhiteSpace(note) ? "Chuyển tiền nội bộ" : note;
            if (txtConfirmDate != null) txtConfirmDate.Text = string.IsNullOrWhiteSpace(date) ? "Hôm nay" : date;
            if (txtConfirmRecurring != null) txtConfirmRecurring.Text = isRecurring ? "Có (Định kỳ)" : "Không";
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
