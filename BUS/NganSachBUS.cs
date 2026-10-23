using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class NganSachBUS
    {
        private readonly NganSachDAL _nganSachDAL;

        public NganSachBUS()
        {
            _nganSachDAL = new NganSachDAL();
        }

        public List<NganSachDTO> GetList(
            int maNguoiDung,
            string? keyword = null,
            string? statusFilter = null,
            string? cycleFilter = null,
            int? thang = null,
            int? nam = null)
        {
            if (maNguoiDung <= 0) return new List<NganSachDTO>();

            return _nganSachDAL.GetList(maNguoiDung, keyword, statusFilter, cycleFilter, thang, nam);
        }

        public NganSachDTO? GetById(int maNganSach, int maNguoiDung)
        {
            if (maNganSach <= 0 || maNguoiDung <= 0) return null;

            return _nganSachDAL.GetById(maNganSach, maNguoiDung);
        }

        public bool Insert(NganSachDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Thông tin ngân sách không hợp lệ.";
                return false;
            }

            if (dto.MaNguoiDung <= 0)
            {
                errorMessage = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenNganSach))
            {
                errorMessage = "Tên ngân sách không được để trống.";
                return false;
            }

            dto.TenNganSach = dto.TenNganSach.Trim();
            if (dto.TenNganSach.Length > 100)
            {
                errorMessage = "Tên ngân sách không được vượt quá 100 ký tự.";
                return false;
            }

            if (dto.MaDanhMuc <= 0)
            {
                errorMessage = "Vui lòng chọn danh mục chi tiêu áp dụng cho ngân sách.";
                return false;
            }

            if (dto.TongNganSach <= 0)
            {
                errorMessage = "Hạn mức ngân sách phải lớn hơn 0.";
                return false;
            }

            if (dto.TongNganSach > 999_999_999_999_999.99m)
            {
                errorMessage = "Hạn mức ngân sách vượt quá giá trị tối đa cho phép.";
                return false;
            }

            if (dto.NgayBatDau == DateTime.MinValue || dto.NgayKetThuc == DateTime.MinValue)
            {
                errorMessage = "Vui lòng chọn ngày bắt đầu và ngày kết thúc hợp lệ.";
                return false;
            }

            if (dto.NgayBatDau > dto.NgayKetThuc)
            {
                errorMessage = "Ngày bắt đầu không được sau ngày kết thúc.";
                return false;
            }

            try
            {
                int newId = _nganSachDAL.Insert(dto);
                if (newId <= 0)
                {
                    errorMessage = "Không thể tạo ngân sách mới.";
                    return false;
                }

                dto.MaNganSach = newId;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool Update(NganSachDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Thông tin ngân sách không hợp lệ.";
                return false;
            }

            if (dto.MaNganSach <= 0)
            {
                errorMessage = "Mã ngân sách không tồn tại.";
                return false;
            }

            if (dto.MaNguoiDung <= 0)
            {
                errorMessage = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenNganSach))
            {
                errorMessage = "Tên ngân sách không được để trống.";
                return false;
            }

            dto.TenNganSach = dto.TenNganSach.Trim();
            if (dto.TenNganSach.Length > 100)
            {
                errorMessage = "Tên ngân sách không được vượt quá 100 ký tự.";
                return false;
            }

            if (dto.MaDanhMuc <= 0)
            {
                errorMessage = "Vui lòng chọn danh mục chi tiêu áp dụng cho ngân sách.";
                return false;
            }

            if (dto.TongNganSach <= 0)
            {
                errorMessage = "Hạn mức ngân sách phải lớn hơn 0.";
                return false;
            }

            if (dto.TongNganSach > 999_999_999_999_999.99m)
            {
                errorMessage = "Hạn mức ngân sách vượt quá giá trị tối đa cho phép.";
                return false;
            }

            if (dto.NgayBatDau == DateTime.MinValue || dto.NgayKetThuc == DateTime.MinValue)
            {
                errorMessage = "Vui lòng chọn ngày bắt đầu và ngày kết thúc hợp lệ.";
                return false;
            }

            if (dto.NgayBatDau > dto.NgayKetThuc)
            {
                errorMessage = "Ngày bắt đầu không được sau ngày kết thúc.";
                return false;
            }

            try
            {
                bool success = _nganSachDAL.Update(dto);
                if (!success)
                {
                    errorMessage = "Không thể cập nhật ngân sách.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool Delete(int maNganSach, int maNguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNganSach <= 0)
            {
                errorMessage = "Mã ngân sách không tồn tại.";
                return false;
            }

            if (maNguoiDung <= 0)
            {
                errorMessage = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return false;
            }

            try
            {
                bool success = _nganSachDAL.Delete(maNganSach, maNguoiDung);
                if (!success)
                {
                    errorMessage = "Không thể xóa ngân sách.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public NganSachThongKeDTO GetStatistics(int maNguoiDung, int? thang = null, int? nam = null)
        {
            if (maNguoiDung <= 0) return new NganSachThongKeDTO();

            return _nganSachDAL.GetStatistics(maNguoiDung, thang, nam);
        }

        public List<NganSachCategoryBreakdownDTO> GetCategoryBreakdown(int maNguoiDung, int? thang = null, int? nam = null)
        {
            if (maNguoiDung <= 0) return new List<NganSachCategoryBreakdownDTO>();

            return _nganSachDAL.GetCategoryBreakdown(maNguoiDung, thang, nam);
        }
    }
}
