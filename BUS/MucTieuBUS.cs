using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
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
                throw new ArgumentException("Số tiền dự kiến nạp mỗi tháng không được âm.");

            ValidatePresentation(dto);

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

            if (dto.SoTienMoiThang < 0)
                throw new ArgumentException("Số tiền dự kiến nạp mỗi tháng không được âm.");

            ValidatePresentation(dto);

            var existing = _mucTieuDAL.GetById(dto.MaNguoiDung, dto.MaMucTieu);
            if (existing == null)
                throw new InvalidOperationException("Mục tiêu không tồn tại hoặc bạn không có quyền chỉnh sửa.");

            if (dto.SoTienMucTieu < existing.SoTienHienTai)
                throw new ArgumentException($"Số tiền mục tiêu mới ({dto.SoTienMucTieu:N0} đ) không được nhỏ hơn số tiền đã tích lũy hiện tại ({existing.SoTienHienTai:N0} đ).");

            if (dto.HanHoanThanh.Date < existing.NgayBatDau.Date)
                throw new ArgumentException("Hạn hoàn thành không được trước ngày bắt đầu mục tiêu.");

            ValidateStatusTransition(existing, dto.TrangThai, dto.SoTienMucTieu);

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

        public MucTieuDTO NapTien(int maNguoiDung, int maMucTieu, decimal soTienNap, DateTime ngayNap, string? ghiChu)
        {
            if (maNguoiDung <= 0 || maMucTieu <= 0)
                throw new ArgumentException("Mã mục tiêu hoặc người dùng không hợp lệ.");

            if (soTienNap <= 0)
                throw new ArgumentException("Số tiền nạp vào mục tiêu phải lớn hơn 0.");

            if (ngayNap.Date > DateTime.Today)
                throw new ArgumentException("Ngày nạp tiền không được ở tương lai.");

            if (!string.IsNullOrWhiteSpace(ghiChu) && ghiChu.Trim().Length > 255)
                throw new ArgumentException("Ghi chú nạp tiền không được vượt quá 255 ký tự.");

            var existing = _mucTieuDAL.GetById(maNguoiDung, maMucTieu);
            if (existing == null)
                throw new InvalidOperationException("Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.");

            if (!existing.CanNapTien)
                throw new InvalidOperationException("Mục tiêu hiện không ở trạng thái cho phép nạp tiền.");

            if (ngayNap.Date < existing.NgayBatDau.Date)
                throw new ArgumentException("Ngày nạp tiền không được trước ngày bắt đầu mục tiêu.");

            decimal conThieu = existing.SoTienConThieu;
            if (conThieu > 0 && soTienNap > conThieu)
            {
                throw new ArgumentException($"Số tiền nạp ({soTienNap:N0} đ) vượt quá số tiền còn thiếu để đạt mục tiêu (còn thiếu {conThieu:N0} đ). Vui lòng điều chỉnh số tiền nạp.");
            }

            var updated = _mucTieuDAL.NapTien(maNguoiDung, maMucTieu, soTienNap, ngayNap, ghiChu?.Trim());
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

            var existing = _mucTieuDAL.GetById(maNguoiDung, maMucTieu);
            if (existing == null)
                return false;

            ValidateStatusTransition(existing, trangThaiMoi, existing.SoTienMucTieu);
            return _mucTieuDAL.CapNhatTrangThai(maNguoiDung, maMucTieu, trangThaiMoi);
        }

        private static void ValidateStatusTransition(MucTieuDTO existing, string? requestedStatus, decimal targetAmount)
        {
            string status = string.IsNullOrWhiteSpace(requestedStatus)
                ? existing.TrangThai
                : requestedStatus.Trim().ToUpperInvariant();

            if (status == "DA_HOAN_THANH") status = "HOAN_THANH";
            if (status is not ("DANG_THUC_HIEN" or "HOAN_THANH" or "TAM_DUNG" or "DA_HUY"))
                throw new ArgumentException("Trạng thái mục tiêu không hợp lệ.");

            if (existing.IsDaHuy && status != "DA_HUY")
                throw new InvalidOperationException("Mục tiêu đã hủy để bảo lưu lịch sử nên không thể kích hoạt lại.");

            if (status == "HOAN_THANH" && existing.SoTienHienTai < targetAmount)
                throw new InvalidOperationException("Chỉ có thể hoàn thành khi số tiền tích lũy đã đạt mục tiêu.");
        }

        private static void ValidatePresentation(MucTieuDTO dto)
        {
            if (dto.MucDoUuTien is not ("Cao" or "Trung bình" or "Thấp"))
                throw new ArgumentException("Mức độ ưu tiên không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.MauSac) || !Regex.IsMatch(dto.MauSac, "^#[0-9A-Fa-f]{6}$"))
                throw new ArgumentException("Màu sắc mục tiêu không hợp lệ.");
        }
    }
}
