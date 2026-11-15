using System;
using System.Collections.Generic;
using System.Globalization;

namespace DTO
{
    /// <summary>
    /// Helper chuẩn hóa biểu tượng danh mục sang Unicode emoji thống nhất toàn ứng dụng Finova
    /// </summary>
    public static class DanhMucIconHelper
    {
        public static IReadOnlyList<DanhMucIconOption> PickerOptions { get; } = new List<DanhMucIconOption>
        {
            new("house", "Tiền nhà / Thuê trọ"), new("zap", "Tiền điện sinh hoạt"),
            new("droplets", "Tiền nước sinh hoạt"), new("wifi", "Internet / Cáp quang"),
            new("smartphone", "Điện thoại / Viễn thông"), new("graduation-cap", "Học phí / Đào tạo"),
            new("shield-check", "Bảo hiểm"), new("calendar-clock", "Trả góp / Định kỳ"),
            new("parking-circle", "Gửi xe"), new("receipt", "Phí dịch vụ"),
            new("utensils", "Ăn uống / Nhà hàng"), new("coffee", "Cà phê / Thức uống"),
            new("shopping-basket", "Đi chợ / Thực phẩm"), new("shopping-bag", "Mua sắm / Tiêu dùng"),
            new("car", "Đi lại / Phương tiện"), new("fuel", "Xăng xe"),
            new("heart-pulse", "Sức khỏe"), new("pill", "Thuốc men / Khám bệnh"),
            new("gamepad-2", "Giải trí / Xem phim"), new("plane", "Du lịch / Nghỉ dưỡng"),
            new("sparkles", "Làm đẹp / Chăm sóc"), new("shirt", "Quần áo / Thời trang"),
            new("gift", "Hiếu hỉ / Quà biếu"), new("paw-print", "Thú cưng"),
            new("LUONG", "Tiền lương hàng tháng"), new("THUONG", "Tiền thưởng / Quà biếu"),
            new("PHU", "Thu nhập phụ / Freelance"), new("DAU_TU", "Lợi nhuận đầu tư"),
            new("ellipsis", "Danh mục khác")
        };

        private static readonly Dictionary<string, string> IconMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // 1. Nhóm CỐ ĐỊNH (CO_DINH)
            { "house", "🏠" },
            { "home", "🏠" },
            { "nha_cua", "🏠" },
            { "tien_nha", "🏠" },

            { "zap", "⚡" },
            { "electric", "⚡" },
            { "tien_dien", "⚡" },
            { "dien", "⚡" },

            { "droplets", "💧" },
            { "water", "💧" },
            { "tien_nuoc", "💧" },
            { "nuoc", "💧" },

            { "wifi", "🌐" },
            { "internet", "🌐" },
            { "mang", "🌐" },
            { "tien_mang", "🌐" },

            { "smartphone", "📱" },
            { "phone", "📱" },
            { "dien_thoai", "📱" },
            { "cuoc_dien_thoai", "📱" },

            { "graduation-cap", "🎓" },
            { "education", "🎓" },
            { "hoc_phi", "🎓" },
            { "giao_duc", "🎓" },

            { "shield-check", "🛡️" },
            { "shield", "🛡️" },
            { "bao_hiem", "🛡️" },

            { "calendar-clock", "📆" },
            { "calendar", "📆" },
            { "tra_gop", "📆" },
            { "vay_no", "📆" },

            { "parking-circle", "🅿️" },
            { "parking", "🅿️" },
            { "gui_xe", "🅿️" },
            { "ve_xe", "🅿️" },

            { "receipt", "🧾" },
            { "bill", "🧾" },
            { "phi_dich_vu", "🧾" },
            { "hoa_don", "🧾" },

            // 2. Nhóm KHÁC (KHAC)
            { "utensils", "🍜" },
            { "food", "🍜" },
            { "an_uong", "🍜" },
            { "cutlery", "🍜" },
            { "restaurant", "🍜" },

            { "coffee", "☕" },
            { "cafe", "☕" },
            { "tea", "☕" },
            { "ca_phe", "☕" },
            { "tra_sua", "☕" },

            { "shopping-basket", "🧺" },
            { "basket", "🧺" },
            { "di_cho", "🧺" },
            { "market", "🧺" },
            { "thuc_pham", "🧺" },

            { "shopping-bag", "🛍️" },
            { "bag", "🛍️" },
            { "mua_sam", "🛍️" },
            { "shopping", "🛍️" },
            { "tieu_dung", "🛍️" },

            { "car", "🚗" },
            { "di_lai", "🚗" },
            { "traffic", "🚗" },
            { "xe_co", "🚗" },
            { "phuong_tien", "🚗" },

            { "fuel", "⛽" },
            { "gas", "⛽" },
            { "xang_xe", "⛽" },
            { "xang", "⛽" },
            { "nhien_lieu", "⛽" },

            { "heart-pulse", "❤️‍🩹" },
            { "heart", "❤️‍🩹" },
            { "suc_khoe", "❤️‍🩹" },
            { "kham_benh", "❤️‍🩹" },

            { "pill", "💊" },
            { "medicine", "💊" },
            { "y_te", "💊" },
            { "thuoc_men", "💊" },
            { "thuoc", "💊" },

            { "gamepad-2", "🎮" },
            { "gamepad", "🎮" },
            { "game", "🎮" },
            { "giai_tri", "🎮" },

            { "plane", "✈️" },
            { "travel", "✈️" },
            { "du_lich", "✈️" },

            { "sparkles", "✨" },
            { "beauty", "✨" },
            { "lam_dep", "✨" },
            { "spa", "✨" },

            { "shirt", "👕" },
            { "clothes", "👕" },
            { "quan_ao", "👕" },
            { "thoi_trang", "👕" },

            { "gift", "🎁" },
            { "present", "🎁" },
            { "thuong", "🎁" },
            { "hieu_hi", "🎁" },
            { "qua_tang", "🎁" },

            { "paw-print", "🐾" },
            { "pet", "🐾" },
            { "thu_cung", "🐾" },

            { "ellipsis", "🏷️" },
            { "other", "🏷️" },
            { "khac", "🏷️" },

            // 3. Thu nhập & Tiện ích
            { "luong", "💼" },
            { "salary", "💼" },
            { "briefcase", "💼" },
            { "cong_viec", "💼" },

            { "so_du", "💰" },
            { "rut_tien", "💸" },
            { "phu", "💰" },
            { "freelance", "💰" },
            { "dau_tu", "📈" },
            { "investment", "📈" },
            { "trending-up", "📈" },

            { "target", "🎯" },
            { "box", "📦" },
            { "package", "📦" }
        };

        private static readonly Dictionary<string, string> EmojiToLucideMap = new(StringComparer.Ordinal)
        {
            { "🏠", "House" }, { "⚡", "Zap" }, { "💧", "Droplets" }, { "🌐", "Wifi" },
            { "📱", "Smartphone" }, { "🎓", "GraduationCap" }, { "🛡️", "ShieldCheck" },
            { "📆", "CalendarClock" }, { "🅿️", "ParkingCircle" }, { "🧾", "Receipt" },
            { "🍜", "Utensils" }, { "☕", "Coffee" }, { "🧺", "ShoppingBasket" },
            { "🛍️", "ShoppingBag" }, { "🚗", "Car" }, { "⛽", "Fuel" },
            { "❤️‍🩹", "HeartPulse" }, { "💊", "Pill" }, { "🎮", "Gamepad2" },
            { "✈️", "Plane" }, { "✨", "Sparkles" }, { "👕", "Shirt" },
            { "🎁", "Gift" }, { "🐾", "PawPrint" }, { "🏷️", "Tag" },
            { "💼", "Banknote" }, { "💰", "Coins" }, { "💸", "BanknoteArrowDown" },
            { "📈", "TrendingUp" }, { "🎯", "Target" }, { "📦", "ReceiptText" },
            { "📅", "Calendar" }, { "💡", "Lightbulb" }, { "⚠", "TriangleAlert" },
            { "⚠️", "TriangleAlert" }, { "🛡", "ShieldCheck" }
        };

        /// <summary>
        /// Chuẩn hóa dữ liệu icon cũ (tên Lucide, alias hoặc emoji) thành Kind của LucideIcon.
        /// </summary>
        public static string ResolveLucideKind(string? bieuTuong, string? tenDanhMuc = null, string defaultFallback = "Tag")
        {
            string raw = (bieuTuong ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(raw) && IconMap.TryGetValue(raw, out string? mappedEmoji) &&
                EmojiToLucideMap.TryGetValue(mappedEmoji, out string? mappedKind))
            {
                return mappedKind;
            }

            if (EmojiToLucideMap.TryGetValue(raw, out string? directKind))
            {
                return directKind;
            }

            string inferredEmoji = ResolveIcon(raw, tenDanhMuc, "🏷️");
            return EmojiToLucideMap.TryGetValue(inferredEmoji, out string? inferredKind)
                ? inferredKind
                : defaultFallback;
        }

        /// <summary>
        /// Phân giải tên icon (vd: utensils, shopping-bag, house) hoặc tên danh mục sang Unicode Emoji hiển thị trên giao diện
        /// </summary>
        /// <param name="bieuTuong">Giá trị chuỗi biểu tượng lưu trong database hoặc DTO</param>
        /// <param name="tenDanhMuc">Tên danh mục (dùng để suy luận thông minh khi biểu tượng rỗng/mặc định)</param>
        /// <param name="defaultFallback">Biểu tượng dự phòng khi không xác định được (mặc định 🏷️)</param>
        /// <returns>Chuỗi Unicode Emoji đại diện trực quan</returns>
        public static string ResolveIcon(string? bieuTuong, string? tenDanhMuc = null, string defaultFallback = "🏷️")
        {
            string b = (bieuTuong ?? string.Empty).Trim();
            string name = (tenDanhMuc ?? string.Empty).Trim().ToLowerInvariant();

            // 1. Nếu có trong từ điển ánh xạ icon
            if (!string.IsNullOrEmpty(b) && IconMap.TryGetValue(b, out var mappedEmoji))
            {
                return mappedEmoji;
            }

            // 2. Nếu tên danh mục có từ khóa đặc trưng, suy luận biểu tượng theo nghiệp vụ
            if (!string.IsNullOrEmpty(name))
            {
                // Cố định
                if (name.Contains("tiền nhà") || name.Contains("nha cua") || name.Contains("nhà trọ") || name.Contains("thuê nhà")) return "🏠";
                if (name.Contains("tiền điện") || name.Contains("dien sinh hoat") || name.Contains("điện")) return "⚡";
                if (name.Contains("tiền nước") || name.Contains("nuoc sinh hoat") || name.Contains("nước")) return "💧";
                if (name.Contains("internet") || name.Contains("mạng") || name.Contains("wifi")) return "🌐";
                if (name.Contains("điện thoại") || name.Contains("cước") || name.Contains("viễn thông")) return "📱";
                if (name.Contains("học phí") || name.Contains("hoc phi") || name.Contains("đào tạo") || name.Contains("giáo dục")) return "🎓";
                if (name.Contains("bảo hiểm") || name.Contains("bao hiem")) return "🛡️";
                if (name.Contains("trả góp") || name.Contains("tra gop") || name.Contains("vay nợ")) return "📆";
                if (name.Contains("gửi xe") || name.Contains("gui xe") || name.Contains("vé xe") || name.Contains("bãi xe")) return "🅿️";
                if (name.Contains("phí dịch vụ") || name.Contains("phi dich vu") || name.Contains("hóa đơn") || name.Contains("hoa don")) return "🧾";

                // Khác
                if (name.Contains("ăn uống") || name.Contains("an uong") || name.Contains("nhà hàng") || name.Contains("cơm") || name.Contains("ăn tiệm")) return "🍜";
                if (name.Contains("cà phê") || name.Contains("ca phe") || name.Contains("cafe") || name.Contains("trà sữa") || name.Contains("đồ uống")) return "☕";
                if (name.Contains("đi chợ") || name.Contains("di cho") || name.Contains("siêu thị") || name.Contains("thực phẩm")) return "🧺";
                if (name.Contains("mua sắm") || name.Contains("mua sam") || name.Contains("shopping") || name.Contains("tiêu dùng")) return "🛍️";
                if (name.Contains("đi lại") || name.Contains("di lai") || name.Contains("xe buýt") || name.Contains("taxi") || name.Contains("grab")) return "🚗";
                if (name.Contains("xăng xe") || name.Contains("xang xe") || name.Contains("nhiên liệu") || name.Contains("xăng")) return "⛽";
                if (name.Contains("sức khỏe") || name.Contains("suc khoe") || name.Contains("khám bệnh") || name.Contains("bác sĩ")) return "❤️‍🩹";
                if (name.Contains("thuốc men") || name.Contains("thuoc men") || name.Contains("y tế") || name.Contains("nhà thuốc")) return "💊";
                if (name.Contains("giải trí") || name.Contains("giai tri") || name.Contains("game") || name.Contains("xem phim")) return "🎮";
                if (name.Contains("du lịch") || name.Contains("du lich") || name.Contains("nghỉ dưỡng") || name.Contains("khách sạn")) return "✈️";
                if (name.Contains("làm đẹp") || name.Contains("lam dep") || name.Contains("spa") || name.Contains("mỹ phẩm")) return "✨";
                if (name.Contains("quần áo") || name.Contains("quan ao") || name.Contains("thời trang") || name.Contains("giày dép")) return "👕";
                if (name.Contains("hiếu hỉ") || name.Contains("quà tặng") || name.Contains("thưởng") || name.Contains("mừng")) return "🎁";
                if (name.Contains("thú cưng") || name.Contains("thu cung") || name.Contains("pet") || name.Contains("chó mèo")) return "🐾";

                // Thu nhập
                if (name.Contains("lương") || name.Contains("luong")) return "💼";
                if (name.Contains("số dư") || name.Contains("so du")) return "💰";
                if (name.Contains("rút tiền") || name.Contains("rut tien")) return "💸";
                if (name.Contains("freelance") || name.Contains("phụ") || name.Contains("thu nhập")) return "💰";
                if (name.Contains("đầu tư") || name.Contains("dau tu") || name.Contains("lợi nhuận")) return "📈";
            }

            // 3. Nếu b đã là emoji hoặc ký hiệu Unicode hợp lệ (không phải tên chuỗi ký tự ASCII), giữ nguyên
            if (!string.IsNullOrEmpty(b) && IsVisualEmojiOrSymbol(b))
            {
                return b;
            }

            // 4. Dự phòng an toàn cho giá trị null, rỗng hoặc tên icon không được hỗ trợ
            return string.IsNullOrWhiteSpace(defaultFallback) ? "🏷️" : defaultFallback;
        }

        private static bool IsVisualEmojiOrSymbol(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;

            bool hasSurrogateOrSymbol = false;
            bool hasAsciiWordOnly = true;

            foreach (char c in s)
            {
                if (char.IsSurrogate(c))
                {
                    hasSurrogateOrSymbol = true;
                    hasAsciiWordOnly = false;
                }
                else if (c > 127)
                {
                    var cat = CharUnicodeInfo.GetUnicodeCategory(c);
                    if (cat == UnicodeCategory.OtherSymbol ||
                        cat == UnicodeCategory.MathSymbol ||
                        cat == UnicodeCategory.CurrencySymbol ||
                        cat == UnicodeCategory.ModifierSymbol)
                    {
                        hasSurrogateOrSymbol = true;
                        hasAsciiWordOnly = false;
                    }
                }
                else if (!char.IsLetterOrDigit(c) && c != '-' && c != '_' && c != ' ')
                {
                    hasSurrogateOrSymbol = true;
                }
            }

            return hasSurrogateOrSymbol && !hasAsciiWordOnly;
        }
    }

    public sealed class DanhMucIconOption
    {
        public DanhMucIconOption(string value, string label)
        {
            Value = value;
            Label = label;
        }

        public string Value { get; }
        public string Label { get; }
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(Value, Label);
        public override string ToString() => Label;
    }
}
