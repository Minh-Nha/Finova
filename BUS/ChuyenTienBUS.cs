using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class ChuyenTienBUS
    {
        private readonly ChuyenTienDAL _dal;

        public ChuyenTienBUS()
        {
            _dal = new ChuyenTienDAL();
        }

        public List<TaiKhoanDTO> GetAccounts(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new List<TaiKhoanDTO>();

            var list = _dal.GetAccountsByUser(maNguoiDung);
            // Lọc tuyệt đối không cho phép tài khoản Tiền mặt và chỉ lấy tài khoản đang hoạt động
            return list.Where(a => a.TrangThai && !a.IsCash).ToList();
        }

        public List<ChuyenTienDTO> GetHistory(int maNguoiDung, int top = 20)
        {
            if (maNguoiDung <= 0)
                return new List<ChuyenTienDTO>();

            return _dal.GetHistoryByUser(maNguoiDung, top);
        }

        public ChuyenTienPreviewDTO PreviewTransfer(int maNguoiDung, int sourceAccountId, int destAccountId, decimal amount)
        {
            var preview = new ChuyenTienPreviewDTO
            {
                MaTaiKhoanNguon = sourceAccountId,
                MaTaiKhoanDich = destAccountId,
                SoTien = amount
            };

            if (maNguoiDung <= 0 || sourceAccountId <= 0 || destAccountId <= 0 || sourceAccountId == destAccountId)
                return preview;

            var accounts = _dal.GetAccountsByUser(maNguoiDung);
            var src = accounts.FirstOrDefault(a => a.MaTaiKhoan == sourceAccountId);
            var dst = accounts.FirstOrDefault(a => a.MaTaiKhoan == destAccountId);

            if (src != null && !src.IsCash)
            {
                preview.TenTaiKhoanNguon = src.TenTaiKhoan;
                preview.IconNguon = src.IconLoai;
                preview.SoDuNguonTruoc = src.SoDu;
            }

            if (dst != null && !dst.IsCash)
            {
                preview.TenTaiKhoanDich = dst.TenTaiKhoan;
                preview.IconDich = dst.IconLoai;
                preview.SoDuDichTruoc = dst.SoDu;
            }

            return preview;
        }

        public long ExecuteTransfer(ChuyenTienDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Dữ liệu chuyển tiền không được để trống.");

            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (dto.TaiKhoanNguon <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản nguồn.");

            if (dto.TaiKhoanDich <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản đích.");

            // Kiểm tra trùng nhau bằng ID/Khóa chính
            if (dto.TaiKhoanNguon == dto.TaiKhoanDich)
                throw new ArgumentException("Tài khoản nguồn và tài khoản đích không được trùng nhau.");

            if (dto.SoTien <= 0)
                throw new ArgumentException("Số tiền chuyển phải lớn hơn 0.");

            // Kiểm tra quyền sở hữu, trạng thái hoạt động và loại trừ Tiền mặt tại tầng BLL/Service
            var accounts = _dal.GetAccountsByUser(dto.MaNguoiDung);

            var src = accounts.FirstOrDefault(a => a.MaTaiKhoan == dto.TaiKhoanNguon);
            if (src == null)
                throw new InvalidOperationException("Tài khoản nguồn không tồn tại hoặc bạn không có quyền thực hiện.");

            if (!src.TrangThai)
                throw new InvalidOperationException("Tài khoản nguồn hiện đang bị khóa.");

            if (src.IsCash)
                throw new InvalidOperationException("Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.");

            var dst = accounts.FirstOrDefault(a => a.MaTaiKhoan == dto.TaiKhoanDich);
            if (dst == null)
                throw new InvalidOperationException("Tài khoản đích không tồn tại hoặc bạn không có quyền thực hiện.");

            if (!dst.TrangThai)
                throw new InvalidOperationException("Tài khoản đích hiện đang bị khóa.");

            if (dst.IsCash)
                throw new InvalidOperationException("Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.");

            if (src.SoDu < dto.SoTien)
                throw new InvalidOperationException($"Số dư tài khoản {src.TenTaiKhoan} không đủ ({src.SoDu:N0} ₫) để chuyển {dto.SoTien:N0} ₫.");

            // Gọi DAL thực hiện giao dịch nguyên tử trong SQL Server
            long transferId = _dal.ExecuteTransfer(dto);
            if (transferId <= 0)
                throw new Exception("Thực hiện chuyển tiền không thành công trong cơ sở dữ liệu.");

            return transferId;
        }
    }
}
