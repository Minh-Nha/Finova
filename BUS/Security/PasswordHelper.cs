using System;
using System.Security.Cryptography;
using System.Text;

namespace BUS.Security
{
    public static class PasswordHelper
    {
        private const int SaltSize = 16;         // 128 bit salt
        private const int KeySize = 32;          // 256 bit subkey
        private const int Iterations = 100000;   // Khuyến nghị chuẩn bảo mật OWASP/NIST
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        /// <summary>
        /// Hash mật khẩu bằng thuật toán PBKDF2 (Rfc2898DeriveBytes) với Salt ngẫu nhiên
        /// Định dạng chuỗi lưu trữ: PBKDF2${Iterations}${SaltBase64}${HashBase64}
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password), "Mật khẩu không được để trống.");

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                Algorithm,
                KeySize
            );

            return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Xác thực mật khẩu đã nhập với chuỗi hash trong database
        /// Hỗ trợ cả định dạng PBKDF2 hiện đại và fallback cho các tài khoản cũ (nếu có)
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            // Kiểm tra định dạng PBKDF2
            if (storedHash.StartsWith("PBKDF2$"))
            {
                var parts = storedHash.Split('$');
                if (parts.Length != 4)
                    return false;

                if (!int.TryParse(parts[1], out int iterations))
                    return false;

                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expectedHash = Convert.FromBase64String(parts[3]);

                    byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                        password,
                        salt,
                        iterations,
                        Algorithm,
                        expectedHash.Length
                    );

                    return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
                }
                catch
                {
                    return false;
                }
            }

            // Fallback plain-text (cho dữ liệu mẫu khởi tạo cũ nếu có)
            if (storedHash == password)
                return true;

            // Fallback SHA256 hex thường (nếu có dữ liệu cũ)
            try
            {
                using var sha = SHA256.Create();
                byte[] testBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                string hex = BitConverter.ToString(testBytes).Replace("-", "").ToLowerInvariant();
                if (string.Equals(hex, storedHash, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            catch
            {
                // Bỏ qua lỗi fallback
            }

            return false;
        }

        /// <summary>
        /// Băm mã OTP bằng SHA-256 để lưu trữ an toàn trong DB thay vì lưu plain-text
        /// </summary>
        public static string HashOtp(string otp)
        {
            if (string.IsNullOrEmpty(otp))
                return string.Empty;

            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(otp));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
