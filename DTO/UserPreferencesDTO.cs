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
        /// Đơn vị tiền tệ (VND: Đồng Việt Nam)
        /// </summary>
        public string DonViTienTe { get; set; } = "VND";

        /// <summary>
        /// Groq API key đã được mã hoá trước khi lưu; không chứa key dạng rõ.
        /// </summary>
        public string? GroqApiKeyEncrypted { get; set; }

    }
}
