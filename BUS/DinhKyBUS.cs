using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class DinhKyBUS
    {
        private readonly DinhKyDAL _dinhKyDAL;
        private static readonly SemaphoreSlim _executionLock = new SemaphoreSlim(1, 1);

        public DinhKyBUS()
        {
            _dinhKyDAL = new DinhKyDAL();
        }

        public List<DinhKyDTO> GetByUser(int maNguoiDung, DinhKyFilterDTO? filter = null)
        {
            if (maNguoiDung <= 0) return new List<DinhKyDTO>();
            return _dinhKyDAL.GetByUser(maNguoiDung, filter);
        }

        public DinhKyDTO? GetById(int maNguoiDung, int maDinhKy)
        {
            if (maNguoiDung <= 0 || maDinhKy <= 0) return null;
            return _dinhKyDAL.GetById(maNguoiDung, maDinhKy);
        }

        public DinhKyThongKeDTO GetThongKe(int maNguoiDung)
        {
            if (maNguoiDung <= 0) return new DinhKyThongKeDTO();
            return _dinhKyDAL.GetThongKe(maNguoiDung);
        }

        public List<LichSuThucHienDinhKyDTO> GetLichSuThucHien(int maNguoiDung, int maDinhKy, int top = 50)
        {
            if (maNguoiDung <= 0 || maDinhKy <= 0) return new List<LichSuThucHienDinhKyDTO>();
            return _dinhKyDAL.GetLichSuThucHien(maNguoiDung, maDinhKy, top);
        }

        public bool ThemDinhKy(DinhKyDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!ValidateDinhKy(dto, out errorMessage))
            {
                return false;
            }

            try
            {
                // Nếu chưa gán NgayTiepTheo hoặc ngày bắt đầu trong tương lai, tính ngày tiếp theo phù hợp
                if (dto.NgayTiepTheo == default || dto.NgayTiepTheo < dto.NgayBatDau)
                {
                    dto.NgayTiepTheo = dto.NgayBatDau;
                }

                _dinhKyDAL.Insert(dto);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool CapNhatDinhKy(DinhKyDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto.MaDinhKy <= 0)
            {
                errorMessage = "Mã lịch định kỳ không hợp lệ.";
                return false;
            }

            if (!ValidateDinhKy(dto, out errorMessage))
            {
                return false;
            }

            try
            {
                _dinhKyDAL.Update(dto);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool XoaDinhKy(int maNguoiDung, int maDinhKy, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNguoiDung <= 0 || maDinhKy <= 0)
            {
                errorMessage = "Thông tin xác thực lịch định kỳ không hợp lệ.";
                return false;
            }

            try
            {
                bool success = _dinhKyDAL.Delete(maNguoiDung, maDinhKy);
                if (!success)
                {
                    errorMessage = "Không thể xóa lịch định kỳ. Vui lòng thử lại.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool TamDungDinhKy(int maNguoiDung, int maDinhKy, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                return _dinhKyDAL.CapNhatTrangThai(maNguoiDung, maDinhKy, "TAM_DUNG");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool TiepTucDinhKy(int maNguoiDung, int maDinhKy, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                return _dinhKyDAL.CapNhatTrangThai(maNguoiDung, maDinhKy, "HOAT_DONG");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool KetThucDinhKy(int maNguoiDung, int maDinhKy, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                return _dinhKyDAL.CapNhatTrangThai(maNguoiDung, maDinhKy, "DA_KET_THUC");
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public ThucThiDinhKyResultDTO ThucThiLichThuCong(int maNguoiDung, int maDinhKy)
        {
            var schedule = _dinhKyDAL.GetById(maNguoiDung, maDinhKy);
            if (schedule == null)
            {
                return new ThucThiDinhKyResultDTO
                {
                    MaDinhKy = maDinhKy,
                    TrangThai = "THAT_BAI",
                    ThongBao = "Lịch định kỳ không tồn tại hoặc không thuộc tài khoản của bạn."
                };
            }

            return _dinhKyDAL.ThucThiLich(maNguoiDung, maDinhKy, schedule.NgayTiepTheo);
        }

        public async Task<List<ThucThiDinhKyResultDTO>> KiemTraVaThucThiLichDenHanAsync(int maNguoiDung)
        {
            var results = new List<ThucThiDinhKyResultDTO>();

            // Chống Race Condition / Concurrency giữa nhiều lần mở app hoặc background tick
            if (!await _executionLock.WaitAsync(100))
            {
                // Đang có tiến trình khác thực thi, bỏ qua để không chạy trùng
                return results;
            }

            try
            {
                var dueList = _dinhKyDAL.GetDanhSachDenHan(maNguoiDung);
                foreach (var item in dueList)
                {
                    // Chỉ xử lý những lịch có ngày tiếp theo <= ngày hôm nay
                    if (item.NgayTiepTheo.Date <= DateTime.Today)
                    {
                        var res = _dinhKyDAL.ThucThiLich(maNguoiDung, item.MaDinhKy, item.NgayTiepTheo);
                        res.TenGiaoDich = item.TenGiaoDich;
                        results.Add(res);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Recurring Execution Error]: {ex.Message}");
            }
            finally
            {
                _executionLock.Release();
            }

            return results;
        }

        public List<ThucThiDinhKyResultDTO> KiemTraVaThucThiLichDenHan(int maNguoiDung)
        {
            return Task.Run(() => KiemTraVaThucThiLichDenHanAsync(maNguoiDung)).GetAwaiter().GetResult();
        }

        public static DateTime TinhNgayTiepTheo(DateTime fromDate, string tanSuat)
        {
            return tanSuat switch
            {
                "HANG_NGAY" => fromDate.AddDays(1),
                "HANG_TUAN" => fromDate.AddDays(7),
                "HANG_THANG" => TinhThangTiepTheo(fromDate),
                "HANG_NAM" => TinhNamTiepTheo(fromDate),
                _ => fromDate.AddMonths(1)
            };
        }

        private static DateTime TinhThangTiepTheo(DateTime date)
        {
            int targetYear = date.Month == 12 ? date.Year + 1 : date.Year;
            int targetMonth = date.Month == 12 ? 1 : date.Month + 1;
            int daysInTargetMonth = DateTime.DaysInMonth(targetYear, targetMonth);
            int targetDay = Math.Min(date.Day, daysInTargetMonth);
            return new DateTime(targetYear, targetMonth, targetDay);
        }

        private static DateTime TinhNamTiepTheo(DateTime date)
        {
            int targetYear = date.Year + 1;
            int daysInMonth = DateTime.DaysInMonth(targetYear, date.Month);
            int targetDay = Math.Min(date.Day, daysInMonth);
            return new DateTime(targetYear, date.Month, targetDay);
        }

        private static bool ValidateDinhKy(DinhKyDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto.MaNguoiDung <= 0)
            {
                errorMessage = "Thông tin người dùng không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenGiaoDich))
            {
                errorMessage = "Vui lòng nhập tên giao dịch định kỳ.";
                return false;
            }

            if (dto.TenGiaoDich.Trim().Length > 100)
            {
                errorMessage = "Tên giao dịch định kỳ không được vượt quá 100 ký tự.";
                return false;
            }

            if (dto.SoTien <= 0)
            {
                errorMessage = "Số tiền phải lớn hơn 0.";
                return false;
            }

            if (dto.Loai != "THU" && dto.Loai != "CHI" && dto.Loai != "CHUYEN_TIEN")
            {
                errorMessage = "Loại giao dịch không hợp lệ (Thu nhập, Chi tiêu hoặc Chuyển tiền).";
                return false;
            }

            if (dto.TanSuat != "HANG_NGAY" && dto.TanSuat != "HANG_TUAN" && dto.TanSuat != "HANG_THANG" && dto.TanSuat != "HANG_NAM")
            {
                errorMessage = "Tần suất lặp lại không hợp lệ.";
                return false;
            }

            if (dto.TaiKhoanNguon <= 0)
            {
                errorMessage = "Vui lòng chọn tài khoản thanh toán.";
                return false;
            }

            if (dto.Loai == "CHUYEN_TIEN")
            {
                if (!dto.TaiKhoanDich.HasValue || dto.TaiKhoanDich.Value <= 0)
                {
                    errorMessage = "Vui lòng chọn tài khoản nhận tiền.";
                    return false;
                }

                if (dto.TaiKhoanNguon == dto.TaiKhoanDich.Value)
                {
                    errorMessage = "Tài khoản nguồn và tài khoản nhận không được trùng nhau.";
                    return false;
                }
            }

            if (dto.NgayKetThuc.HasValue && dto.NgayKetThuc.Value.Date < dto.NgayBatDau.Date)
            {
                errorMessage = "Ngày kết thúc không được sớm hơn ngày bắt đầu.";
                return false;
            }

            if (dto.TongSoLanLap.HasValue && dto.TongSoLanLap.Value <= 0)
            {
                errorMessage = "Tổng số lần lặp tối đa phải lớn hơn 0 nếu được thiết lập.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(dto.GhiChu) && dto.GhiChu.Trim().Length > 255)
            {
                errorMessage = "Ghi chú không được vượt quá 255 ký tự.";
                return false;
            }

            return true;
        }
    }
}
