using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BUS.Services
{
    public class EmailService : IEmailService
    {
        // Các tham số cấu hình SMTP có thể gán từ bên ngoài hoặc cấu hình file
        public static string SmtpHost { get; set; } = "";
        public static int SmtpPort { get; set; } = 587;
        public static bool EnableSsl { get; set; } = true;
        public static string SenderEmail { get; set; } = "";
        public static string SenderPassword { get; set; } = "";
        public static string SenderDisplayName { get; set; } = "Finova Financial App";

        public static bool IsSmtpConfigured =>
            !string.IsNullOrWhiteSpace(SmtpHost) &&
            !string.IsNullOrWhiteSpace(SenderEmail) &&
            !string.IsNullOrWhiteSpace(SenderPassword);

        /// <summary>
        /// Gửi email OTP. Nếu chưa cấu hình SMTP, ghi log dev và trả về thông báo để không ngắt quãng trải nghiệm.
        /// </summary>
        public async Task<(bool Success, string Message)> SendOtpEmailAsync(string toEmail, string recipientName, string otp)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                return (false, "Địa chỉ email nhận không được để trống.");

            // Trường hợp 1: Chưa cấu hình SMTP thực tế
            if (!IsSmtpConfigured)
            {
                Debug.WriteLine($"[Finova EmailService - Dev Mode] Gửi OTP '{otp}' đến '{toEmail}'");
                return (true, "Chế độ phát triển: Mã OTP đã được tạo và ghi nhận.");
            }

            // Trường hợp 2: Đã cấu hình SMTP thực tế
            try
            {
                using var client = new SmtpClient(SmtpHost, SmtpPort)
                {
                    EnableSsl = EnableSsl,
                    Credentials = new NetworkCredential(SenderEmail, SenderPassword),
                    Timeout = 10000 // 10s
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(SenderEmail, SenderDisplayName),
                    Subject = "Finova - Mã xác thực đặt lại mật khẩu của bạn",
                    IsBodyHtml = true
                };

                mailMessage.To.Add(new MailAddress(toEmail, recipientName));

                mailMessage.Body = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 12px;'>
                        <h2 style='color: #E8472A; text-align: center;'>FINOVA - BẢO MẬT TÀI KHOẢN</h2>
                        <p>Xin chào <strong>{recipientName}</strong>,</p>
                        <p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản Finova liên kết với email này.</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <span style='font-size: 32px; font-weight: bold; letter-spacing: 6px; color: #1E293B; background: #F1F5F9; padding: 12px 24px; border-radius: 8px; border: 1px dashed #CBD5E1;'>{otp}</span>
                        </div>
                        <p style='color: #64748B; font-size: 13px;'>Mã OTP này có hiệu lực trong vòng <strong>2 phút</strong>. Vui lòng không chia sẻ mã này cho bất kỳ ai.</p>
                        <hr style='border: none; border-top: 1px solid #E2E8F0; margin: 20px 0;'/>
                        <p style='font-size: 12px; color: #94A3B8; text-align: center;'>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email.</p>
                    </div>";

                await client.SendMailAsync(mailMessage);
                return (true, "Đã gửi email OTP thành công.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Finova EmailService Error] {ex.Message}");
                return (false, "Không thể gửi email OTP qua máy chủ SMTP: " + ex.Message);
            }
        }
    }
}
