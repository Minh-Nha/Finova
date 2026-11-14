using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class TaiKhoanBUS
    {
        private const decimal MaxSqlMoneyValue = 9_999_999_999_999_999.99m;
        private readonly TaiKhoanDAL _taiKhoanDAL;

        public TaiKhoanBUS()
        {
            _taiKhoanDAL = new TaiKhoanDAL();
        }

        public List<TaiKhoanDTO> GetByUser(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new List<TaiKhoanDTO>();

            var list = _taiKhoanDAL.GetByUser(maNguoiDung);

            // Tính phần trăm phân bổ tài sản cho từng tài khoản
            decimal total = list.Where(x => x.TrangThai).Sum(x => x.SoDu);
            if (total > 0)
            {
                foreach (var tk in list)
                {
                    if (tk.TrangThai)
                    {
                        tk.PhanTram = (double)Math.Round(tk.SoDu / total * 100M, 1);
                    }
                }
            }

            return list;
        }

        public TaiKhoanDTO? GetById(int maNguoiDung, int maTaiKhoan)
        {
            if (maNguoiDung <= 0 || maTaiKhoan <= 0)
                return null;

            return _taiKhoanDAL.GetById(maNguoiDung, maTaiKhoan);
        }

        public TaiKhoanOverviewDTO GetTongSoDu(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new TaiKhoanOverviewDTO();

            return _taiKhoanDAL.GetTongSoDu(maNguoiDung);
        }

        public TaiKhoanDTO Insert(TaiKhoanDTO dto)
        {
            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenTaiKhoan))
                throw new ArgumentException("Tên tài khoản không được để trống.");

            dto.TenTaiKhoan = dto.TenTaiKhoan.Trim();
            if (dto.TenTaiKhoan.Length > 100)
                throw new ArgumentException("Tên tài khoản không được vượt quá 100 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.TenNganHang))
            {
                dto.TenNganHang = dto.TenNganHang.Trim();
                if (dto.TenNganHang.Length > 100)
                    throw new ArgumentException("Tên ngân hàng không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrWhiteSpace(dto.SoTaiKhoan))
            {
                dto.SoTaiKhoan = dto.SoTaiKhoan.Trim();
                if (dto.SoTaiKhoan.Length > 30)
                    throw new ArgumentException("Số tài khoản không được vượt quá 30 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(dto.LoaiTaiKhoan))
                throw new ArgumentException("Vui lòng chọn loại tài khoản.");

            if (dto.SoDu < 0)
                throw new ArgumentException("Số dư ban đầu không được âm.");
            if (dto.SoDu > MaxSqlMoneyValue)
                throw new ArgumentException("Số dư ban đầu vượt quá giới hạn cho phép.");

            // Chuẩn hóa loại tài khoản
            dto.LoaiTaiKhoan = NormalizeLoaiTaiKhoan(dto.LoaiTaiKhoan);

            return _taiKhoanDAL.Insert(dto);
        }

        public TaiKhoanDTO Update(TaiKhoanDTO dto)
        {
            if (dto.MaNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (dto.MaTaiKhoan <= 0)
                throw new ArgumentException("Mã tài khoản không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.TenTaiKhoan))
                throw new ArgumentException("Tên tài khoản không được để trống.");

            dto.TenTaiKhoan = dto.TenTaiKhoan.Trim();
            if (dto.TenTaiKhoan.Length > 100)
                throw new ArgumentException("Tên tài khoản không được vượt quá 100 ký tự.");

            if (!string.IsNullOrWhiteSpace(dto.TenNganHang))
            {
                dto.TenNganHang = dto.TenNganHang.Trim();
                if (dto.TenNganHang.Length > 100)
                    throw new ArgumentException("Tên ngân hàng không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrWhiteSpace(dto.SoTaiKhoan))
            {
                dto.SoTaiKhoan = dto.SoTaiKhoan.Trim();
                if (dto.SoTaiKhoan.Length > 30)
                    throw new ArgumentException("Số tài khoản không được vượt quá 30 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(dto.LoaiTaiKhoan))
                throw new ArgumentException("Vui lòng chọn loại tài khoản.");

            dto.LoaiTaiKhoan = NormalizeLoaiTaiKhoan(dto.LoaiTaiKhoan);

            return _taiKhoanDAL.Update(dto);
        }

        public bool Delete(int maNguoiDung, int maTaiKhoan)
        {
            if (maNguoiDung <= 0 || maTaiKhoan <= 0)
                throw new ArgumentException("Thông tin tài khoản không hợp lệ.");

            return _taiKhoanDAL.Delete(maNguoiDung, maTaiKhoan);
        }

        public TaiKhoanDTO NapTien(int maNguoiDung, int maTaiKhoan, decimal soTien, string? ghiChu)
        {
            if (maNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (maTaiKhoan <= 0)
                throw new ArgumentException("Mã tài khoản không hợp lệ.");

            if (soTien <= 0)
                throw new ArgumentException("Số tiền nạp phải lớn hơn 0.");
            if (soTien > MaxSqlMoneyValue)
                throw new ArgumentException("Số tiền nạp vượt quá giới hạn cho phép.");

            var current = _taiKhoanDAL.GetById(maNguoiDung, maTaiKhoan);
            if (current == null)
                throw new InvalidOperationException("Tài khoản không tồn tại hoặc bạn không có quyền thực hiện.");
            if (!current.TrangThai)
                throw new InvalidOperationException("Tài khoản đang bị khóa, không thể nạp tiền.");

            return _taiKhoanDAL.NapTien(maNguoiDung, maTaiKhoan, soTien, ghiChu);
        }

        public TaiKhoanDTO RutTien(int maNguoiDung, int maTaiKhoan, decimal soTien, string? ghiChu)
        {
            if (maNguoiDung <= 0)
                throw new ArgumentException("Mã người dùng không hợp lệ.");

            if (maTaiKhoan <= 0)
                throw new ArgumentException("Mã tài khoản không hợp lệ.");

            if (soTien <= 0)
                throw new ArgumentException("Số tiền rút phải lớn hơn 0.");
            if (soTien > MaxSqlMoneyValue)
                throw new ArgumentException("Số tiền rút vượt quá giới hạn cho phép.");

            // Kiểm tra số dư hiện tại trước khi gọi DAL
            var current = _taiKhoanDAL.GetById(maNguoiDung, maTaiKhoan);
            if (current == null)
                throw new InvalidOperationException("Tài khoản không tồn tại hoặc bạn không có quyền thực hiện.");

            if (!current.TrangThai)
                throw new InvalidOperationException("Tài khoản đang bị khóa, không thể rút tiền.");

            if (current.SoDu < soTien)
                throw new InvalidOperationException("Số dư tài khoản không đủ.");

            return _taiKhoanDAL.RutTien(maNguoiDung, maTaiKhoan, soTien, ghiChu);
        }

        private static string NormalizeLoaiTaiKhoan(string loai)
        {
            string l = loai.Trim().ToLowerInvariant();
            if (l.Contains("tien mat") || l.Contains("tiền mặt"))
                return "Tien mat";
            if (l.Contains("vi dien tu") || l.Contains("ví điện tử"))
                return "Vi dien tu";
            return "Ngan hang";
        }
    }
}
