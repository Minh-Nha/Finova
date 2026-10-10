using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class MucTieuBUS
    {
        private readonly MucTieuDAL _mucTieuDAL;

        public MucTieuBUS()
        {
            _mucTieuDAL = new MucTieuDAL();
        }

        public List<MucTieuDTO> GetByUser(int maNguoiDung, string? trangThai = null, string? tuKhoa = null)
        {
            if (maNguoiDung <= 0)
                return new List<MucTieuDTO>();

            return _mucTieuDAL.GetByUser(maNguoiDung, trangThai, tuKhoa);
        }

        public MucTieuDTO? GetById(int maNguoiDung, int maMucTieu)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                return null;

            return _mucTieuDAL.GetById(maNguoiDung, maMucTieu);
        }

        public MucTieuThongKeDTO GetThongKe(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new MucTieuThongKeDTO();

            return _mucTieuDAL.GetThongKe(maNguoiDung);
        }

        public int Insert(MucTieuDTO dto)
        {
            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenMucTieu))
                throw new ArgumentException("Tên mục tiêu không được để trống.");

            dto.TenMucTieu = dto.TenMucTieu.Trim();
            if (dto.TenMucTieu.Length > 100)
                throw new ArgumentException("Tên mục tiêu không được vượt quá 100 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.MoTa))
            {
                dto.MoTa = dto.MoTa.Trim();
                if (dto.MoTa.Length > 255)
                    throw new ArgumentException("Ghi chú mô tả không được vượt quá 255 ký tự.");
            }

            if (dto.SoTienMucTieu <= 0)
                throw new ArgumentException("Số tiền mục tiêu phải lớn hơn 0.");

            if (dto.SoTienHienTai < 0)
                throw new ArgumentException("Số tiền đã tích lũy ban đầu không được âm.");

            if (dto.SoTienHienTai > dto.SoTienMucTieu)
                throw new ArgumentException("Số tiền đã tích lũy không được vượt quá số tiền mục tiêu.");

            if (dto.SoTienMoiThang < 0)
                dto.SoTienMoiThang = 0;

            if (dto.HanHoanThanh < dto.NgayBatDau)
                throw new ArgumentException("Hạn hoàn thành phải sau ngày bắt đầu.");

            return _mucTieuDAL.Insert(dto);
        }

        public bool Update(MucTieuDTO dto)
        {
            if (dto.MaNguoiDung <= 0 || dto.MaMucTieu <= 0)
                throw new ArgumentException("Mã mục tiêu hoặc người dùng không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenMucTieu))
                throw new ArgumentException("Tên mục tiêu không được để trống.");

            dto.TenMucTieu = dto.TenMucTieu.Trim();
            if (dto.TenMucTieu.Length > 100)
                throw new ArgumentException("Tên mục tiêu không được vượt quá 100 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.MoTa))
            {
                dto.MoTa = dto.MoTa.Trim();
                if (dto.MoTa.Length > 255)
                    throw new ArgumentException("Ghi chú mô tả không được vượt quá 255 ký tự.");
            }

            if (dto.SoTienMucTieu <= 0)
                throw new ArgumentException("Số tiền mục tiêu phải lớn hơn 0.");

            var existing = _mucTieuDAL.GetById(dto.MaNguoiDung, dto.MaMucTieu);
            if (existing == null)
                throw new InvalidOperationException("Mục tiêu không tồn tại hoặc bạn không có quyền chỉnh sửa.");

            if (dto.SoTienMucTieu < existing.SoTienHienTai)
                throw new ArgumentException($"Số tiền mục tiêu mới ({dto.SoTienMucTieu:N0} đ) không được nhỏ hơn số tiền đã tích lũy hiện tại ({existing.SoTienHienTai:N0} đ).");

            return _mucTieuDAL.Update(dto);
        }

        public (bool Success, string ResultType, string Message) Delete(int maNguoiDung, int maMucTieu)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                return (false, "INVALID", "Mã mục tiêu hoặc người dùng không hợp lệ.");

            var existing = _mucTieuDAL.GetById(maNguoiDung, maMucTieu);
            if (existing == null)
                return (false, "NOT_FOUND", "Mục tiêu không tồn tại hoặc bạn không có quyền xóa.");

            return _mucTieuDAL.Delete(maNguoiDung, maMucTieu);
        }

        public MucTieuDTO NapTien(int maNguoiDung, int maMucTieu, decimal soTienNap, string? ghiChu)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                throw new ArgumentException("Mã mục tiêu hoặc người dùng không hợp lệ.");

            if (soTienNap <= 0)
                throw new ArgumentException("Số tiền nạp vào mục tiêu phải lớn hơn 0.");

            var existing = _mucTieuDAL.GetById(maNguoiDung, maMucTieu);
            if (existing == null)
                throw new InvalidOperationException("Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.");

            if (existing.IsDaHuy)
                throw new InvalidOperationException("Mục tiêu này đã bị hủy, không thể nạp thêm tiền.");

            if (existing.IsHoanThanh)
                throw new InvalidOperationException("Mục tiêu này đã hoàn thành 100%, không cần nạp thêm.");

            decimal conThieu = existing.SoTienConThieu;
            if (conThieu > 0 && soTienNap > conThieu)
            {
                throw new ArgumentException($"Số tiền nạp ({soTienNap:N0} đ) vượt quá số tiền còn thiếu để đạt mục tiêu (còn thiếu {conThieu:N0} đ). Vui lòng điều chỉnh số tiền nạp.");
            }

            var updated = _mucTieuDAL.NapTien(maNguoiDung, maMucTieu, soTienNap, ghiChu);
            if (updated == null)
                throw new Exception("Không thể thực hiện nạp tiền vào mục tiêu.");

            return updated;
        }

        public List<LichSuNapTienMucTieuDTO> GetLichSuNapTien(int maNguoiDung, int maMucTieu)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                return new List<LichSuNapTienMucTieuDTO>();

            return _mucTieuDAL.GetLichSuNapTien(maNguoiDung, maMucTieu);
        }

        public bool CapNhatTrangThai(int maNguoiDung, int maMucTieu, string trangThaiMoi)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                return false;

            return _mucTieuDAL.CapNhatTrangThai(maNguoiDung, maMucTieu, trangThaiMoi);
        }
    }
}
