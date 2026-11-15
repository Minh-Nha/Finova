using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ Chuyển tiền nội bộ giữa các tài khoản của cùng một người dùng:
    /// - Kiểm tra quyền sở hữu đối với cả hai tài khoản nguồn và đích.
    /// - Quy tắc nghiệp vụ nghiêm ngặt: loại trừ hoàn toàn tài khoản Tiền mặt (chỉ cho phép Ngân hàng, Ví điện tử).
    /// - Kiểm tra số dư khả dụng của tài khoản nguồn trước khi chuyển.
    /// - Ngăn ngừa chuyển tiền vòng lặp (nguồn == đích).
    /// - Thực thi giao dịch nguyên tử (Atomic Database Transaction) đảm bảo trừ nguồn và cộng đích luôn đồng bộ.
    /// </summary>
    public class ChuyenTienBUS
    {
        private readonly ChuyenTienDAL _dal;

        /// <summary>
        /// Khởi tạo đối tượng ChuyenTienBUS với thể hiện DAL tương ứng.
        /// </summary>
        public ChuyenTienBUS()
        {
            _dal = new ChuyenTienDAL();
        }

        /// <summary>
        /// Lấy danh sách tài khoản hợp lệ để chuyển tiền:
        /// Tự động loại trừ tài khoản Tiền mặt và chỉ lấy các tài khoản đang kích hoạt.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <returns>Danh sách tài khoản ngân hàng, ví điện tử khả dụng</returns>
        public List<TaiKhoanDTO> GetAccounts(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new List<TaiKhoanDTO>();

            var list = _dal.GetAccountsByUser(maNguoiDung);
            return list.Where(a => a.TrangThai && !a.IsCash).ToList();
        }

        /// <summary>
        /// Lấy lịch sử các giao dịch chuyển tiền nội bộ gần nhất của người dùng.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="top">Số lượng bản ghi tối đa cần lấy (mặc định 20)</param>
        /// <returns>Danh sách ChuyenTienDTO</returns>
        public List<ChuyenTienDTO> GetHistory(int maNguoiDung, int top = 20)
        {
            if (maNguoiDung <= 0)
                return new List<ChuyenTienDTO>();

            return _dal.GetHistoryByUser(maNguoiDung, Math.Clamp(top, 1, 200));
        }

        /// <summary>
        /// Xem trước (Preview) thông tin chuyển tiền: tính toán số dư trước và sau giao dịch
        /// của cả tài khoản nguồn và đích để hiển thị trực quan cho người dùng.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="sourceAccountId">Mã tài khoản nguồn</param>
        /// <param name="destAccountId">Mã tài khoản đích</param>
        /// <param name="amount">Số tiền dự kiến chuyển</param>
        /// <returns>Đối tượng ChuyenTienPreviewDTO</returns>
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

        /// <summary>
        /// Thực thi chuyển tiền nội bộ:
        /// 1. Kiểm tra tính hợp lệ toàn diện về tài khoản nguồn, đích, số dư và quyền sở hữu.
        /// 2. Gọi DAL thực thi Stored Procedure sp_ChuyenTien_ThucHien trong một database transaction duy nhất.
        /// </summary>
        /// <param name="dto">Đối tượng chứa thông tin lệnh chuyển tiền</param>
        /// <returns>Mã định danh giao dịch chuyển tiền vừa được tạo</returns>
        public long ExecuteTransfer(ChuyenTienDTO dto)
        {
            ValidateTransferRequest(dto);

            // Gọi DAL thực hiện giao dịch nguyên tử trong SQL Server
            long transferId = _dal.ExecuteTransfer(dto);
            if (transferId <= 0)
                throw new Exception("Thực hiện chuyển tiền không thành công trong cơ sở dữ liệu.");

            return transferId;
        }

        /// <summary>
        /// Phiên bản bất đồng bộ dùng cho giao diện, tránh khóa UI trong lúc chờ SQL Server.
        /// </summary>
        public async Task<long> ExecuteTransferAsync(ChuyenTienDTO dto)
        {
            await ValidateTransferRequestAsync(dto);

            long transferId = await _dal.ExecuteTransferAsync(dto);
            if (transferId <= 0)
                throw new Exception("Thực hiện chuyển tiền không thành công trong cơ sở dữ liệu.");

            return transferId;
        }

        private async Task ValidateTransferRequestAsync(ChuyenTienDTO dto)
        {
            ValidateBasicTransferRequest(dto);

            var accounts = await _dal.GetAccountsByUserAsync(dto.MaNguoiDung);
            ValidateAccountsAndBalance(dto, accounts);
        }

        /// <summary>
        /// Kiểm tra toàn bộ điều kiện nghiệp vụ của yêu cầu chuyển tiền trước khi gửi xuống database.
        /// </summary>
        private void ValidateTransferRequest(ChuyenTienDTO dto)
        {
            ValidateBasicTransferRequest(dto);

            var accounts = _dal.GetAccountsByUser(dto.MaNguoiDung);
            ValidateAccountsAndBalance(dto, accounts);
        }

        private static void ValidateBasicTransferRequest(ChuyenTienDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Dữ liệu chuyển tiền không được để trống.");

            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (dto.TaiKhoanNguon <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản nguồn.");

            if (dto.TaiKhoanDich <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản đích.");

            // Kiểm tra trùng nhau bằng ID tài khoản
            if (dto.TaiKhoanNguon == dto.TaiKhoanDich)
                throw new ArgumentException("Tài khoản nguồn và tài khoản đích không được trùng nhau.");

            if (dto.SoTien <= 0)
                throw new ArgumentException("Số tiền chuyển phải lớn hơn 0.");

            if (dto.NoiDung?.Length > 255)
                throw new ArgumentException("Nội dung chuyển tiền không được vượt quá 255 ký tự.");
        }

        private static void ValidateAccountsAndBalance(ChuyenTienDTO dto, List<TaiKhoanDTO> accounts)
        {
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
        }
    }
}
