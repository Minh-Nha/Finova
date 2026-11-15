using System;

namespace DTO
{
    /// <summary>
    /// DTO đại diện cho một thông báo trong hệ thống Finova
    /// </summary>
    public class ThongBaoDTO
    {
        public long MaThongBao { get; set; }
        public int MaNguoiDung { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public string LoaiThongBao { get; set; } = "HE_THONG"; // NGAN_SACH, MUC_TIEU, DINH_KY, GOI_Y_AI, CANH_BAO, GIAO_DICH, HE_THONG
        public bool DaDoc { get; set; } = false;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public bool DaXoa { get; set; } = false;
        public string? LienKetLoai { get; set; } // NGAN_SACH, MUC_TIEU, DINH_KY, GIAO_DICH, AIChat
        public long? LienKetId { get; set; }
        public string? MaSuKien { get; set; }
        public string MucDoUuTien { get; set; } = "THUONG"; // THUONG, CANH_BAO, KHAN_CAP

        // =========================================================================
        // UI Presentation Properties
        // =========================================================================
        public bool IsUnread => !DaDoc;

        public string LoaiText => LoaiThongBao switch
        {
            "NGAN_SACH" => "Ngân sách",
            "MUC_TIEU" => "Mục tiêu",
            "DINH_KY" => "Định kỳ",
            "GOI_Y_AI" => "Gợi ý AI",
            "CANH_BAO" => "Cảnh báo",
            "GIAO_DICH" => "Giao dịch",
            _ => "Hệ thống"
        };

        public string IconKind => LoaiThongBao switch
        {
            "NGAN_SACH" => "TriangleAlert",
            "MUC_TIEU" => "Target",
            "DINH_KY" => "Repeat",
            "GOI_Y_AI" => "Bot",
            "CANH_BAO" => "CircleAlert",
            "GIAO_DICH" => "ReceiptText",
            _ => "Bell"
        };

        public string ThemeColorHex => LoaiThongBao switch
        {
            "NGAN_SACH" => "#F59E0B",
            "MUC_TIEU" => "#FF4785",
            "DINH_KY" => "#3B82F6",
            "GOI_Y_AI" => "#8B5CF6",
            "CANH_BAO" => "#E8472A",
            "GIAO_DICH" => "#2ECC71",
            _ => "#888888"
        };

        public string IconBgHex => LoaiThongBao switch
        {
            "NGAN_SACH" => "#FFF5E5",
            "MUC_TIEU" => "#FFF0F5",
            "DINH_KY" => "#EAF4FF",
            "GOI_Y_AI" => "#F5F3FF",
            "CANH_BAO" => "#FFEAEA",
            "GIAO_DICH" => "#E2F2E9",
            _ => "#F3F4F6"
        };

        public string CardBgHex
        {
            get
            {
                if (DaDoc) return "#FFFFFF";

                return LoaiThongBao switch
                {
                    "NGAN_SACH" => "#FFFFFA",
                    "MUC_TIEU" => "#FFFAFC",
                    "DINH_KY" => "#F7FBFF",
                    "GOI_Y_AI" => "#FAF8FF",
                    "CANH_BAO" => "#FFFDFD",
                    _ => "#FFFFFF"
                };
            }
        }

        public string BorderBrushHex
        {
            get
            {
                if (DaDoc) return "#F3EFE9";

                return LoaiThongBao switch
                {
                    "NGAN_SACH" => "#FDECC8",
                    "MUC_TIEU" => "#FFD9E8",
                    "DINH_KY" => "#D6E8FF",
                    "GOI_Y_AI" => "#E9D5FF",
                    "CANH_BAO" => "#FCE8E8",
                    _ => "#F0EDE6"
                };
            }
        }

        public string ThoiGianFormatted
        {
            get
            {
                var diff = DateTime.Now - NgayTao;
                if (diff.TotalSeconds < 60)
                    return "Vừa xong";
                if (diff.TotalMinutes < 60)
                    return $"{(int)diff.TotalMinutes} phút trước";
                if (diff.TotalHours < 24)
                    return $"{(int)diff.TotalHours} giờ trước";
                if (diff.TotalDays < 2)
                    return "Hôm qua";
                if (diff.TotalDays < 7)
                    return $"{(int)diff.TotalDays} ngày trước";
                return NgayTao.ToString("dd/MM/yyyy HH:mm");
            }
        }

        public bool ShowUnreadDot => !DaDoc;
        public string? NavigationTarget => LienKetLoai?.Trim().ToUpperInvariant() switch
        {
            "NGAN_SACH" or "NGANSACH" => "NganSach",
            "MUC_TIEU" or "MUCTIEU" => "MucTieu",
            "DINH_KY" or "DINHKY" => "DinhKy",
            "GIAO_DICH" or "GIAODICH" => "GiaoDich",
            "AICHAT" or "GOI_Y_AI" => "AIChat",
            _ => null
        };
        public bool HasNavigation => NavigationTarget != null;
        public double CardOpacity => DaDoc ? 0.88 : 1.0;
    }

    /// <summary>
    /// Số lượng thông báo chưa đọc theo từng loại để cập nhật badge
    /// </summary>
    public class ThongBaoCountDTO
    {
        public int TongChuaDoc { get; set; }
        public int ChuaDocNganSach { get; set; }
        public int ChuaDocMucTieu { get; set; }
        public int ChuaDocDinhKy { get; set; }
        public int ChuaDocGoiYAI { get; set; }
        public int ChuaDocCanhBao { get; set; }
        public int ChuaDocGiaoDich { get; set; }
        public int TongTatCa { get; set; }

        public string TongChuaDocBadgeText => TongChuaDoc > 99 ? "99+" : TongChuaDoc.ToString();
        public bool HasUnread => TongChuaDoc > 0;
    }
}
