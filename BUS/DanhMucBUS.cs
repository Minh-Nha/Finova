using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class DanhMucBUS
    {
        private readonly DanhMucDAL _danhMucDAL;

        public DanhMucBUS()
        {
            _danhMucDAL = new DanhMucDAL();
        }

        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? loai = null)
        {
            if (maNguoiDung <= 0)
                return new List<DanhMucDTO>();

            return _danhMucDAL.GetByUser(maNguoiDung, loai);
        }

        public List<DanhMucDTO> GetList(int maNguoiDung, string? nhomDanhMuc = null, string? loai = null, bool? trangThai = null, string? keyword = null, string? sortBy = null)
        {
            if (maNguoiDung <= 0)
                return new List<DanhMucDTO>();

            return _danhMucDAL.GetList(maNguoiDung, nhomDanhMuc, loai, trangThai, keyword, sortBy);
        }

        public DanhMucDTO? GetById(int maDanhMuc, int maNguoiDung)
        {
            if (maDanhMuc <= 0 || maNguoiDung <= 0)
                return null;

            return _danhMucDAL.GetById(maDanhMuc, maNguoiDung);
        }

        public bool Insert(DanhMucDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Dữ liệu danh mục không hợp lệ.";
                return false;
            }

            if (!dto.MaNguoiDung.HasValue || dto.MaNguoiDung.Value <= 0)
            {
                errorMessage = "Người dùng không hợp lệ hoặc phiên làm việc đã hết hạn.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenDanhMuc))
            {
                errorMessage = "Tên danh mục không được để trống.";
                return false;
            }

            dto.TenDanhMuc = dto.TenDanhMuc.Trim();
            if (dto.TenDanhMuc.Length > 100)
            {
                errorMessage = "Tên danh mục không được vượt quá 100 ký tự.";
                return false;
            }

            string loai = (dto.Loai ?? string.Empty).Trim().ToUpperInvariant();
            if (loai != "THU" && loai != "CHI")
            {
                errorMessage = "Loại giao dịch phải là THU hoặc CHI.";
                return false;
            }
            dto.Loai = loai;

            string nhom = (dto.NhomDanhMuc ?? string.Empty).Trim().ToUpperInvariant();
            if (nhom != "CO_DINH" && nhom != "KHAC")
            {
                errorMessage = "Nhóm danh mục phải là Cố định (CO_DINH) hoặc Khác (KHAC).";
                return false;
            }
            dto.NhomDanhMuc = nhom;

            try
            {
                int newId = _danhMucDAL.Insert(dto);
                if (newId > 0)
                {
                    dto.MaDanhMuc = newId;
                    return true;
                }
                errorMessage = "Không thể thêm mới danh mục vào cơ sở dữ liệu.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool Update(DanhMucDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null || dto.MaDanhMuc <= 0)
            {
                errorMessage = "Danh mục không hợp lệ.";
                return false;
            }

            if (!dto.MaNguoiDung.HasValue || dto.MaNguoiDung.Value <= 0)
            {
                errorMessage = "Người dùng không hợp lệ hoặc phiên làm việc đã hết hạn.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenDanhMuc))
            {
                errorMessage = "Tên danh mục không được để trống.";
                return false;
            }

            dto.TenDanhMuc = dto.TenDanhMuc.Trim();
            if (dto.TenDanhMuc.Length > 100)
            {
                errorMessage = "Tên danh mục không được vượt quá 100 ký tự.";
                return false;
            }

            string loai = (dto.Loai ?? string.Empty).Trim().ToUpperInvariant();
            if (loai != "THU" && loai != "CHI")
            {
                errorMessage = "Loại giao dịch phải là THU hoặc CHI.";
                return false;
            }
            dto.Loai = loai;

            string nhom = (dto.NhomDanhMuc ?? string.Empty).Trim().ToUpperInvariant();
            if (nhom != "CO_DINH" && nhom != "KHAC")
            {
                errorMessage = "Nhóm danh mục phải là Cố định (CO_DINH) hoặc Khác (KHAC).";
                return false;
            }
            dto.NhomDanhMuc = nhom;

            try
            {
                bool success = _danhMucDAL.Update(dto);
                if (!success)
                {
                    errorMessage = "Không thể cập nhật danh mục.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool Delete(int maDanhMuc, int maNguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maDanhMuc <= 0)
            {
                errorMessage = "Danh mục không tồn tại.";
                return false;
            }

            if (maNguoiDung <= 0)
            {
                errorMessage = "Người dùng không hợp lệ.";
                return false;
            }

            try
            {
                bool success = _danhMucDAL.Delete(maDanhMuc, maNguoiDung);
                if (!success)
                {
                    errorMessage = "Không thể xóa danh mục.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool ToggleStatus(int maDanhMuc, int maNguoiDung, bool trangThai, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maDanhMuc <= 0 || maNguoiDung <= 0)
            {
                errorMessage = "Thông tin danh mục không hợp lệ.";
                return false;
            }

            try
            {
                return _danhMucDAL.ToggleStatus(maDanhMuc, maNguoiDung, trangThai);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public DanhMucThongKeDTO GetStatistics(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new DanhMucThongKeDTO();

            return _danhMucDAL.GetStatistics(maNguoiDung);
        }
    }
}
