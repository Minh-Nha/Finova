using System.Windows;
using DTO;

namespace GUI.Views
{
    public partial class ChuyenTienView
    {
        /// <summary>
        /// Cập nhật nội dung và icon trên thẻ hiển thị tài khoản nguồn và đích.
        /// </summary>
        private void UpdateAccountCards()
        {
            var src = GetSelectedSourceAccount();
            if (src != null && !src.IsCash)
            {
                if (iconCardFrom != null) iconCardFrom.Kind = src.LucideIconKind;
                txtCardFromName.Text = src.TenTaiKhoan;
                txtCardFromType.Text = $"{src.LoaiTaiKhoanFormatted} • Nguồn trích xuất";
                txtCardFromBalance.Text = src.SoDuFormatted;
            }
            else
            {
                if (iconCardFrom != null) iconCardFrom.Kind = "Landmark";
                txtCardFromName.Text = "Chưa chọn tài khoản nguồn";
                txtCardFromType.Text = "Nguồn tiền trích xuất";
                txtCardFromBalance.Text = "0 ₫";
            }

            var dst = GetSelectedDestinationAccount();
            if (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan))
            {
                if (iconCardTo != null) iconCardTo.Kind = dst.LucideIconKind;
                txtCardToName.Text = dst.TenTaiKhoan;
                txtCardToType.Text = $"{dst.LoaiTaiKhoanFormatted} • Đích thụ hưởng";
                txtCardToBalance.Text = dst.SoDuFormatted;
            }
            else
            {
                if (iconCardTo != null) iconCardTo.Kind = "Wallet";
                txtCardToName.Text = "Chưa chọn tài khoản đích";
                txtCardToType.Text = "Tài khoản thụ hưởng";
                txtCardToBalance.Text = "0 ₫";
            }
        }

        /// <summary>
        /// Cập nhật vùng xem trước biến động số dư của 2 tài khoản trước khi thực hiện chuyển tiền.
        /// </summary>
        private void UpdatePreview()
        {
            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();

            // Nếu nguồn và đích trùng nhau hoặc là Tiền mặt thì không hiển thị preview hợp lệ
            if (src == null || dst == null || src.MaTaiKhoan == dst.MaTaiKhoan || src.IsCash || dst.IsCash)
            {
                if (lblPreviewFromName != null)
                {
                    if (iconPreviewFrom != null) iconPreviewFrom.Kind = src?.LucideIconKind ?? "Landmark";
                    lblPreviewFromName.Text = (src != null && !src.IsCash) ? src.TenTaiKhoan : "Chưa chọn";
                    lblPreviewFromBal.Text = (src != null && !src.IsCash) ? src.SoDuFormatted : "0 ₫";
                }
                if (lblPreviewToName != null)
                {
                    if (iconPreviewTo != null) iconPreviewTo.Kind = dst?.LucideIconKind ?? "Wallet";
                    lblPreviewToName.Text = (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan)) ? dst.TenTaiKhoan : "Chưa chọn";
                    lblPreviewToBal.Text = (dst != null && !dst.IsCash && (src == null || dst.MaTaiKhoan != src.MaTaiKhoan)) ? dst.SoDuFormatted : "0 ₫";
                }
                if (lblPreviewAmount != null)
                {
                    lblPreviewAmount.Text = "0 ₫";
                }
                return;
            }

            if (lblPreviewAmount != null)
            {
                lblPreviewAmount.Text = amount > 0 ? amount.ToString("N0") + " ₫" : "0 ₫";
            }

            if (lblPreviewFromName != null)
            {
                if (iconPreviewFrom != null) iconPreviewFrom.Kind = src.LucideIconKind;
                lblPreviewFromName.Text = src.TenTaiKhoan;
                decimal remain = src.SoDu - amount;
                lblPreviewFromBal.Text = (remain >= 0 ? remain.ToString("N0") : "0") + " ₫";
            }

            if (lblPreviewToName != null)
            {
                if (iconPreviewTo != null) iconPreviewTo.Kind = dst.LucideIconKind;
                lblPreviewToName.Text = dst.TenTaiKhoan;
                decimal after = dst.SoDu + amount;
                lblPreviewToBal.Text = after.ToString("N0") + " ₫";
            }
        }

        /// <summary>
        /// Kiểm tra toàn bộ điều kiện form chuyển tiền để kích hoạt hoặc vô hiệu hóa nút bấm xác nhận.
        /// </summary>
        private void ValidateFormAndToggleButton()
        {
            var src = GetSelectedSourceAccount();
            var dst = GetSelectedDestinationAccount();
            decimal amount = GetEnteredAmount();
            bool hasDate = dpNgayChuyen?.SelectedDate != null;

            bool isValid = true;
            string? errorMessage = null;

            if (src == null)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn tài khoản nguồn.";
            }
            else if (src.IsCash)
            {
                isValid = false;
                errorMessage = "Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.";
            }
            else if (dst == null)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn tài khoản đích.";
            }
            else if (dst.IsCash)
            {
                isValid = false;
                errorMessage = "Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.";
            }
            else if (src.MaTaiKhoan == dst.MaTaiKhoan)
            {
                isValid = false;
                errorMessage = "Tài khoản nguồn và tài khoản đích không được trùng nhau.";
            }
            else if (amount <= 0)
            {
                isValid = false;
            }
            else if (amount > src.SoDu)
            {
                isValid = false;
                errorMessage = $"Số dư khả dụng của {src.TenTaiKhoan} không đủ ({src.SoDu:N0} ₫) để chuyển {amount:N0} ₫.";
            }
            else if (!hasDate)
            {
                isValid = false;
                errorMessage = "Vui lòng chọn ngày chuyển.";
            }

            if (btnXacNhan != null)
            {
                btnXacNhan.IsEnabled = isValid;
            }

            if (lblError != null)
            {
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    lblError.Text = errorMessage;
                    lblError.Visibility = Visibility.Visible;
                }
                else
                {
                    lblError.Visibility = Visibility.Collapsed;
                }
            }
        }
    }
}
