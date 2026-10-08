using System.Threading.Tasks;

namespace BUS.Services
{
    public interface IEmailService
    {
        /// <summary>
        /// Gửi email chứa mã OTP xác thực
        /// </summary>
        Task<(bool Success, string Message)> SendOtpEmailAsync(string toEmail, string recipientName, string otp);
    }
}
