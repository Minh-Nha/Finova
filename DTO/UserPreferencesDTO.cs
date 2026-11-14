using System;

namespace DTO
{
    /// <summary>
    /// Lưu trữ các tuỳ chọn người dùng cho ứng dụng Finova
    /// </summary>
    public class UserPreferencesDTO
    {
        public int MaNguoiDung { get; set; }

        /// <summary>
        /// Nhận thông báo đẩy trên hệ thống
        /// </summary>
        public bool ThongBaoDay { get; set; } = true;

        /// <summary>
        /// Nhận cảnh báo khi chi tiêu gần vượt hạn mức ngân sách
        /// </summary>
        public bool CanhBaoNganSach { get; set; } = true;

        /// <summary>
        /// Nhận thông báo gợi ý và lời khuyên tài chính từ AI
        /// </summary>
        public bool GoiYTuAI { get; set; } = true;

        /// <summary>
        /// Ngôn ngữ hiển thị (VN: Tiếng Việt, EN: English)
        /// </summary>
        public string NgonNgu { get; set; } = "VN";

        /// <summary>
        /// Đơn vị tiền tệ (VND: Đồng Việt Nam)
        /// </summary>
        public string DonViTienTe { get; set; } = "VND";

        public string OllamaGatewayUrl { get; set; } = string.Empty;
        public string OllamaModel { get; set; } = string.Empty;
        public string OllamaProtectedApiKey { get; set; } = string.Empty;
    }
}
