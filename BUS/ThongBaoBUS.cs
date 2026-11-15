using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class ThongBaoBUS
    {
        private readonly ThongBaoDAL _dal;
        private readonly NganSachDAL _nganSachDAL;
        private readonly MucTieuDAL _mucTieuDAL;
        private readonly DinhKyDAL _dinhKyDAL;
        private readonly GiaoDichDAL _giaoDichDAL;
        private readonly UserPreferencesBUS _preferencesBUS;

        private static readonly HashSet<string> ValidTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "NGAN_SACH", "MUC_TIEU", "DINH_KY", "GOI_Y_AI", "CANH_BAO", "GIAO_DICH", "HE_THONG"
        };
        private static readonly HashSet<string> ValidPriorities = new(StringComparer.OrdinalIgnoreCase)
        {
            "THUONG", "CANH_BAO", "KHAN_CAP"
        };

        public static event EventHandler? NotificationStateChanged;

        public ThongBaoBUS()
        {
            _dal = new ThongBaoDAL();
            _nganSachDAL = new NganSachDAL();
            _mucTieuDAL = new MucTieuDAL();
            _dinhKyDAL = new DinhKyDAL();
            _giaoDichDAL = new GiaoDichDAL();
            _preferencesBUS = new UserPreferencesBUS();
        }

        public static void NotifyStateChanged()
        {
            NotificationStateChanged?.Invoke(null, EventArgs.Empty);
        }

        public List<ThongBaoDTO> GetList(int maNguoiDung, string? loaiThongBao = null, bool onlyChuaDoc = false)
        {
            if (maNguoiDung <= 0) return new List<ThongBaoDTO>();
            return _dal.GetList(maNguoiDung, loaiThongBao, onlyChuaDoc);
        }

        public ThongBaoCountDTO GetCounts(int maNguoiDung)
        {
            if (maNguoiDung <= 0) return new ThongBaoCountDTO();
            return _dal.GetCounts(maNguoiDung);
        }

        public int GetSoLuongChuaDoc(int maNguoiDung)
        {
            if (maNguoiDung <= 0) return 0;
            return _dal.GetCounts(maNguoiDung).TongChuaDoc;
        }

        public bool MarkAsRead(long maThongBao, int maNguoiDung)
        {
            if (maThongBao <= 0 || maNguoiDung <= 0) return false;
            bool success = _dal.MarkAsRead(maThongBao, maNguoiDung);
            if (success)
            {
                NotifyStateChanged();
            }
            return success;
        }

        public int MarkAllAsRead(int maNguoiDung, string? loaiThongBao = null)
        {
            if (maNguoiDung <= 0) return 0;
            int count = _dal.MarkAllAsRead(maNguoiDung, loaiThongBao);
            if (count > 0)
            {
                NotifyStateChanged();
            }
            return count;
        }

        public bool Delete(long maThongBao, int maNguoiDung)
        {
            if (maThongBao <= 0 || maNguoiDung <= 0) return false;
            bool success = _dal.Delete(maThongBao, maNguoiDung);
            if (success)
            {
                NotifyStateChanged();
            }
            return success;
        }

        public long TaoThongBao(ThongBaoDTO dto)
        {
            if (dto == null || dto.MaNguoiDung <= 0) return 0;
            if (string.IsNullOrWhiteSpace(dto.TieuDe)) return 0;
            if (string.IsNullOrWhiteSpace(dto.NoiDung)) return 0;
            dto.TieuDe = dto.TieuDe.Trim();
            dto.NoiDung = dto.NoiDung.Trim();
            dto.LoaiThongBao = dto.LoaiThongBao?.Trim().ToUpperInvariant() ?? "HE_THONG";
            dto.MucDoUuTien = dto.MucDoUuTien?.Trim().ToUpperInvariant() ?? "THUONG";
            dto.MaSuKien = string.IsNullOrWhiteSpace(dto.MaSuKien) ? null : dto.MaSuKien.Trim();
            if (dto.TieuDe.Length > 200 || dto.NoiDung.Length > 500) return 0;
            if (!ValidTypes.Contains(dto.LoaiThongBao) || !ValidPriorities.Contains(dto.MucDoUuTien)) return 0;
            if (dto.MaSuKien?.Length > 150 || dto.LienKetId is < 1 or > int.MaxValue) return 0;

            // Kiểm tra chống trùng sự kiện nếu có mã sự kiện
            if (!string.IsNullOrWhiteSpace(dto.MaSuKien) && _dal.CheckEventKeyExists(dto.MaNguoiDung, dto.MaSuKien))
            {
                return 0; // Đã tồn tại thông báo cho sự kiện này
            }

            long id = _dal.Insert(dto);
            if (id > 0)
            {
                NotifyStateChanged();
            }
            return id;
        }

        /// <summary>
        /// Quét các phân hệ thực tế (Ngân sách, Mục tiêu, Định kỳ, Giao dịch) và tạo thông báo tự động (có chống trùng)
        /// </summary>
        public int KiemTraVaTaoThongBaoTuDong(int maNguoiDung)
        {
            if (maNguoiDung <= 0) return 0;
            var preferences = _preferencesBUS.GetPreferences(maNguoiDung);
            if (!preferences.ThongBaoDay) return 0;

            int createdCount = 0;
            DateTime today = DateTime.Today;

            // 1. NGÂN SÁCH: Cảnh báo sắp vượt (>= 80%) và đã vượt (> 100%)
            if (preferences.CanhBaoNganSach) try
            {
                var danhSachNganSach = _nganSachDAL.GetList(maNguoiDung);
                foreach (var ns in danhSachNganSach)
                {
                    if (ns.TongNganSach <= 0) continue;

                    string cycleKey = $"{ns.NgayBatDau:yyyyMM}";

                    if (ns.DaChiTieu > ns.TongNganSach)
                    {
                        string eventKey = $"NGAN_SACH_VUOT_{ns.MaNganSach}_{cycleKey}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Ngân sách {ns.TenDanhMuc} đã vượt hạn mức!",
                                NoiDung = $"Chi tiêu {ns.TenDanhMuc} đã vượt ngân sách: {ns.DaChiTieu:N0} đ / {ns.TongNganSach:N0} đ ({ns.TyLeSuDung:0.#}%). Vui lòng cân nhắc điều chỉnh chi tiêu.",
                                LoaiThongBao = "CANH_BAO",
                                LienKetLoai = "NganSach",
                                LienKetId = ns.MaNganSach,
                                MaSuKien = eventKey,
                                MucDoUuTien = "KHAN_CAP"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                    else if (ns.TyLeSuDung >= 80)
                    {
                        string eventKey = $"NGAN_SACH_SAP_VUOT_{ns.MaNganSach}_{cycleKey}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Sắp vượt ngân sách {ns.TenDanhMuc}",
                                NoiDung = $"Bạn đã dùng {ns.TyLeSuDung:0.#}% ngân sách {ns.TenDanhMuc} ({ns.DaChiTieu:N0} / {ns.TongNganSach:N0} đ). Còn lại {ns.SoTienConLai:N0} đ.",
                                LoaiThongBao = "NGAN_SACH",
                                LienKetLoai = "NganSach",
                                LienKetId = ns.MaNganSach,
                                MaSuKien = eventKey,
                                MucDoUuTien = "CANH_BAO"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                }
            }
            catch { /* Không làm gián đoạn hệ thống nếu query ngân sách gặp lỗi */ }

            // 2. MỤC TIÊU: Hoàn thành, sắp hoàn thành (>= 90%), sắp đến hạn (<= 7 ngày)
            try
            {
                var danhSachMucTieu = _mucTieuDAL.GetByUser(maNguoiDung);
                foreach (var mt in danhSachMucTieu)
                {
                    if (mt.IsHoanThanh)
                    {
                        string eventKey = $"MUC_TIEU_HOAN_THANH_{mt.MaMucTieu}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Chúc mừng! Đã hoàn thành mục tiêu: {mt.TenMucTieu}",
                                NoiDung = $"Bạn đã tích lũy đủ 100% mục tiêu '{mt.TenMucTieu}' ({mt.SoTienHienTai:N0} / {mt.SoTienMucTieu:N0} đ). Tuyệt vời!",
                                LoaiThongBao = "MUC_TIEU",
                                LienKetLoai = "MucTieu",
                                LienKetId = mt.MaMucTieu,
                                MaSuKien = eventKey,
                                MucDoUuTien = "THUONG"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                    else if (mt.SoNgayConLai < 0 && mt.CanNapTien)
                    {
                        string eventKey = $"MUC_TIEU_QUA_HAN_{mt.MaMucTieu}_{mt.HanHoanThanh:yyyyMMdd}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Mục tiêu '{mt.TenMucTieu}' đã quá hạn",
                                NoiDung = $"Mục tiêu đã quá hạn ngày {mt.HanHoanThanh:dd/MM/yyyy} và còn thiếu {mt.TienConThieuShort}. Hãy cập nhật kế hoạch hoặc thời hạn.",
                                LoaiThongBao = "MUC_TIEU",
                                LienKetLoai = "MucTieu",
                                LienKetId = mt.MaMucTieu,
                                MaSuKien = eventKey,
                                MucDoUuTien = "CANH_BAO"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                    else if (mt.PhanTramHoanThanh >= 90 && mt.CanNapTien)
                    {
                        string eventKey = $"MUC_TIEU_GAN_HOAN_THANH_{mt.MaMucTieu}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Mục tiêu '{mt.TenMucTieu}' sắp hoàn thành",
                                NoiDung = $"Bạn đã đạt {mt.PhanTramFormatted} mục tiêu '{mt.TenMucTieu}'. Chỉ còn {mt.TienConThieuShort} nữa là về đích!",
                                LoaiThongBao = "MUC_TIEU",
                                LienKetLoai = "MucTieu",
                                LienKetId = mt.MaMucTieu,
                                MaSuKien = eventKey,
                                MucDoUuTien = "THUONG"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                    else if (mt.SoNgayConLai <= 7 && mt.SoNgayConLai > 0 && mt.CanNapTien)
                    {
                        string eventKey = $"MUC_TIEU_SAP_DEN_HAN_{mt.MaMucTieu}_{mt.HanHoanThanh:yyyyMMdd}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = $"Mục tiêu '{mt.TenMucTieu}' sắp đến hạn",
                                NoiDung = $"Mục tiêu sẽ đến hạn vào ngày {mt.HanHoanThanh:dd/MM/yyyy} (còn {mt.SoNgayConLai} ngày). Hiện còn thiếu {mt.TienConThieuShort}.",
                                LoaiThongBao = "MUC_TIEU",
                                LienKetLoai = "MucTieu",
                                LienKetId = mt.MaMucTieu,
                                MaSuKien = eventKey,
                                MucDoUuTien = "CANH_BAO"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                }
            }
            catch { /* Skip error */ }

            // 3. ĐỊNH KỲ: Sắp đến hạn thực thi (<= 3 ngày)
            try
            {
                var danhSachDinhKy = _dinhKyDAL.GetByUser(maNguoiDung);
                foreach (var dk in danhSachDinhKy)
                {
                    if (dk.TrangThaiText == "HOAT_DONG" && dk.SoNgayConLai <= 3)
                    {
                        bool overdue = dk.SoNgayConLai < 0;
                        string eventKey = $"DINH_KY_{(overdue ? "QUA_HAN" : "SAP_DEN_HAN")}_{dk.MaDinhKy}_{dk.NgayTiepTheo:yyyyMMdd}";
                        if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                        {
                            long id = TaoThongBao(new ThongBaoDTO
                            {
                                MaNguoiDung = maNguoiDung,
                                TieuDe = overdue
                                    ? $"Khoản định kỳ '{dk.TenGiaoDich}' đã quá hạn"
                                    : $"Khoản định kỳ '{dk.TenGiaoDich}' sắp đến hạn",
                                NoiDung = overdue
                                    ? $"Khoản {dk.SoTienFormatted} đã quá hạn từ ngày {dk.NgayTiepTheo:dd/MM/yyyy}. Hãy kiểm tra và thực hiện lịch định kỳ."
                                    : $"Khoản {dk.SoTienFormatted} sẽ đến hạn vào ngày {dk.NgayTiepTheo:dd/MM/yyyy}. Hãy kiểm tra số dư tài khoản {dk.TenTaiKhoanNguon}.",
                                LoaiThongBao = "DINH_KY",
                                LienKetLoai = "DinhKy",
                                LienKetId = dk.MaDinhKy,
                                MaSuKien = eventKey,
                                MucDoUuTien = overdue ? "CANH_BAO" : "THUONG"
                            });
                            if (id > 0) createdCount++;
                        }
                    }
                }
            }
            catch { /* Skip error */ }

            // 4. GIAO DỊCH LỚN BẤT THƯỜNG (> 5,000,000 đ)
            try
            {
                int page = 1;
                GiaoDichPagingResultDTO pagingResult;
                do
                {
                    pagingResult = _giaoDichDAL.GetByUser(maNguoiDung, new GiaoDichFilterDTO
                    {
                        LoaiGiaoDich = "CHI",
                        TuNgay = today.AddDays(-7),
                        DenNgay = today.AddDays(1).AddTicks(-1),
                        Page = page,
                        PageSize = 100
                    });
                    foreach (var gd in pagingResult.Items)
                    {
                        double ageInDays = (today - gd.NgayGiaoDich.Date).TotalDays;
                        if (gd.LoaiGiaoDich == "CHI" && gd.SoTien >= 5_000_000m && ageInDays >= 0 && ageInDays <= 7)
                        {
                            string eventKey = $"GIAO_DICH_LON_{gd.MaGiaoDich}";
                            if (!_dal.CheckEventKeyExists(maNguoiDung, eventKey))
                            {
                                long id = TaoThongBao(new ThongBaoDTO
                                {
                                    MaNguoiDung = maNguoiDung,
                                    TieuDe = $"Ghi nhận chi tiêu lớn: {gd.SoTienFormatted}",
                                    NoiDung = $"Giao dịch chi tiêu {gd.SoTien:N0} đ tại danh mục '{gd.TenDanhMuc}' ({gd.NoiDung}) đã được ghi nhận.",
                                    LoaiThongBao = "GIAO_DICH",
                                    LienKetLoai = "GiaoDich",
                                    LienKetId = gd.MaGiaoDich,
                                    MaSuKien = eventKey,
                                    MucDoUuTien = "THUONG"
                                });
                                if (id > 0) createdCount++;
                            }
                        }
                    }
                    page++;
                } while (page <= pagingResult.TotalPages);
            }
            catch { /* Skip error */ }

            return createdCount;
        }
    }
}
