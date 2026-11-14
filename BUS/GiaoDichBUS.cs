using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ quản lý giao dịch thu chi cá nhân (Transaction):
    /// Cung cấp các thao tác phân trang danh sách, thống kê tổng thu/chi,
    /// thêm mới, cập nhật, xóa giao dịch và kiểm tra tính hợp lệ về mặt tài chính.
    /// </summary>
    public class GiaoDichBUS
    {
        private readonly GiaoDichDAL _giaoDichDAL;

        /// <summary>
        /// Khởi tạo đối tượng GiaoDichBUS với thể hiện DAL tương ứng.
        /// </summary>
        public GiaoDichBUS()
        {
            _giaoDichDAL = new GiaoDichDAL();
        }

        /// <summary>
        /// Lấy danh sách giao dịch có phân trang theo người dùng và bộ lọc tìm kiếm.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng</param>
        /// <param name="filter">Đối tượng chứa các tiêu chí lọc: từ khóa, loại, tài khoản, danh mục, thời gian, trang</param>
        /// <returns>Đối tượng GiaoDichPagingResultDTO chứa danh sách giao dịch và thông tin phân trang</returns>
        public GiaoDichPagingResultDTO GetByUser(int maNguoiDung, GiaoDichFilterDTO? filter = null)
        {
            if (maNguoiDung <= 0)
                return new GiaoDichPagingResultDTO();

            filter ??= new GiaoDichFilterDTO();

            // Đảm bảo số trang và kích thước trang luôn hợp lệ
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;
            if (filter.PageSize > 100) filter.PageSize = 100;

            return _giaoDichDAL.GetByUser(maNguoiDung, filter);
        }

        /// <summary>
        /// Lấy số liệu tổng quan về tình hình thu chi của người dùng (tổng thu, số giao dịch thu, tổng chi, số giao dịch chi, chênh lệch).
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="thang">Tháng cần thống kê (0: tất cả các tháng)</param>
        /// <param name="nam">Năm cần thống kê (0: tất cả các năm)</param>
        /// <returns>Đối tượng GiaoDichOverviewDTO</returns>
        public GiaoDichOverviewDTO GetOverview(int maNguoiDung, int thang = 0, int nam = 0)
        {
            if (maNguoiDung <= 0)
                return new GiaoDichOverviewDTO();

            return _giaoDichDAL.GetOverview(maNguoiDung, thang, nam);
        }

        public GiaoDichOverviewDTO GetOverview(int maNguoiDung, GiaoDichFilterDTO filter)
        {
            if (maNguoiDung <= 0)
                return new GiaoDichOverviewDTO();

            return _giaoDichDAL.GetOverview(maNguoiDung, filter ?? new GiaoDichFilterDTO());
        }

        /// <summary>
        /// Lấy chi tiết thông tin của một giao dịch theo mã giao dịch và mã người dùng sở hữu.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="maGiaoDich">Mã giao dịch cần lấy</param>
        /// <returns>Đối tượng GiaoDichDTO nếu tìm thấy; ngược lại null</returns>
        public GiaoDichDTO? GetById(int maNguoiDung, long maGiaoDich)
        {
            if (maNguoiDung <= 0 || maGiaoDich <= 0)
                return null;

            return _giaoDichDAL.GetById(maNguoiDung, maGiaoDich);
        }

        /// <summary>
        /// Thêm mới một giao dịch tài chính: kiểm tra tính hợp lệ dữ liệu,
        /// tự động cập nhật số dư tài khoản tương ứng thông qua Stored Procedure.
        /// </summary>
        /// <param name="dto">Dữ liệu giao dịch cần thêm</param>
        /// <returns>Đối tượng GiaoDichDTO sau khi thêm thành công</returns>
        public GiaoDichDTO Insert(GiaoDichDTO dto)
        {
            ValidateGiaoDich(dto);
            return _giaoDichDAL.Insert(dto);
        }

        /// <summary>
        /// Cập nhật thông tin giao dịch đã có: kiểm tra dữ liệu và đồng bộ điều chỉnh lại số dư tài khoản.
        /// </summary>
        /// <param name="dto">Dữ liệu giao dịch cần cập nhật</param>
        /// <returns>Đối tượng GiaoDichDTO sau khi cập nhật thành công</returns>
        public GiaoDichDTO Update(GiaoDichDTO dto)
        {
            if (dto.MaGiaoDich <= 0)
                throw new ArgumentException("Mã giao dịch không hợp lệ.");

            ValidateGiaoDich(dto);
            return _giaoDichDAL.Update(dto);
        }

        /// <summary>
        /// Hủy giao dịch: hoàn trả lại số dư tài khoản về trạng thái trước khi có giao dịch này,
        /// chuyển trạng thái sang đã hủy (TrangThai = false) chứ không xóa hẳn khỏi cơ sở dữ liệu.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng sở hữu giao dịch</param>
        /// <param name="maGiaoDich">Mã giao dịch cần hủy</param>
        /// <returns>True nếu hủy thành công; ngược lại False</returns>
        public bool Delete(int maNguoiDung, long maGiaoDich)
        {
            if (maNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (maGiaoDich <= 0)
                throw new ArgumentException("Mã giao dịch không hợp lệ.");

            return _giaoDichDAL.Delete(maNguoiDung, maGiaoDich);
        }

        /// <summary>
        /// Bí danh cho Delete: Hủy giao dịch mà không xóa bản ghi khỏi cơ sở dữ liệu.
        /// </summary>
        public bool HuyGiaoDich(int maNguoiDung, long maGiaoDich)
        {
            return Delete(maNguoiDung, maGiaoDich);
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của giao dịch trước khi thực thi thêm hoặc sửa.
        /// </summary>
        /// <param name="dto">Đối tượng giao dịch cần kiểm tra</param>
        private static void ValidateGiaoDich(GiaoDichDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Dữ liệu giao dịch không được để trống.");

            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Người dùng không hợp lệ. Vui lòng đăng nhập lại.");

            if (dto.MaTaiKhoan <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản giao dịch.");

            if (dto.MaDanhMuc <= 0)
                throw new ArgumentException("Vui lòng chọn danh mục thu chi.");

            if (dto.SoTien <= 0)
                throw new ArgumentException("Số tiền giao dịch phải lớn hơn 0.");

            if (dto.SoTien > 999_999_999_999m)
                throw new ArgumentException("Số tiền giao dịch vượt quá giới hạn tối đa cho phép (999 tỷ đồng).");

            string loai = (dto.LoaiGiaoDich ?? string.Empty).Trim().ToUpperInvariant();
            if (loai != "THU" && loai != "CHI")
            {
                throw new ArgumentException("Loại giao dịch không hợp lệ. Chỉ chấp nhận THU hoặc CHI.");
            }
            dto.LoaiGiaoDich = loai;

            if (dto.NgayGiaoDich.Date > DateTime.Today)
                throw new ArgumentException("Ngày giao dịch không được lớn hơn ngày hiện tại. Hãy dùng giao dịch định kỳ cho khoản tương lai.");

            if (string.IsNullOrWhiteSpace(dto.NoiDung))
            {
                throw new ArgumentException("Nội dung giao dịch không được để trống.");
            }

            dto.NoiDung = dto.NoiDung.Trim();
            if (dto.NoiDung.Length > 255)
            {
                throw new ArgumentException("Nội dung giao dịch không được vượt quá 255 ký tự.");
            }
        }
    }
}
