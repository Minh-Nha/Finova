using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class GiaoDichBUS
    {
        private readonly GiaoDichDAL _giaoDichDAL;

        public GiaoDichBUS()
        {
            _giaoDichDAL = new GiaoDichDAL();
        }

        public GiaoDichPagingResultDTO GetByUser(int maNguoiDung, GiaoDichFilterDTO? filter = null)
        {
            if (maNguoiDung <= 0)
                return new GiaoDichPagingResultDTO();

            filter ??= new GiaoDichFilterDTO();

            // Đảm bảo số trang và kích thước trang hợp lệ
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;

            return _giaoDichDAL.GetByUser(maNguoiDung, filter);
        }

        public GiaoDichOverviewDTO GetOverview(int maNguoiDung, int thang = 0, int nam = 0)
        {
            if (maNguoiDung <= 0)
                return new GiaoDichOverviewDTO();

            return _giaoDichDAL.GetOverview(maNguoiDung, thang, nam);
        }

        public GiaoDichDTO? GetById(int maNguoiDung, long maGiaoDich)
        {
            if (maNguoiDung <= 0 || maGiaoDich <= 0)
                return null;

            return _giaoDichDAL.GetById(maNguoiDung, maGiaoDich);
        }

        public GiaoDichDTO Insert(GiaoDichDTO dto)
        {
            ValidateGiaoDich(dto);
            return _giaoDichDAL.Insert(dto);
        }

        public GiaoDichDTO Update(GiaoDichDTO dto)
        {
            if (dto.MaGiaoDich <= 0)
                throw new ArgumentException("Mã giao dịch không hợp lệ.");

            ValidateGiaoDich(dto);
            return _giaoDichDAL.Update(dto);
        }

        public bool Delete(int maNguoiDung, long maGiaoDich)
        {
            if (maNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (maGiaoDich <= 0)
                throw new ArgumentException("Mã giao dịch không hợp lệ.");

            return _giaoDichDAL.Delete(maNguoiDung, maGiaoDich);
        }

        private static void ValidateGiaoDich(GiaoDichDTO dto)
        {
            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Người dùng không hợp lệ. Vui lòng đăng nhập lại.");

            if (dto.MaTaiKhoan <= 0)
                throw new ArgumentException("Vui lòng chọn tài khoản giao dịch.");

            if (dto.MaDanhMuc <= 0)
                throw new ArgumentException("Vui lòng chọn danh mục thu chi.");

            if (dto.SoTien <= 0)
                throw new ArgumentException("Số tiền giao dịch phải lớn hơn 0.");

            if (string.IsNullOrWhiteSpace(dto.LoaiGiaoDich) || 
                (dto.LoaiGiaoDich != "THU" && dto.LoaiGiaoDich != "CHI"))
            {
                throw new ArgumentException("Loại giao dịch không hợp lệ. Chỉ chấp nhận THU hoặc CHI.");
            }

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
