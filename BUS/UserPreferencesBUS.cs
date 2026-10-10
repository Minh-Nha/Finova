using System;
using System.IO;
using System.Text.Json;
using DTO;

namespace BUS
{
    /// <summary>
    /// Xử lý nghiệp vụ và lưu trữ tuỳ chọn người dùng Finova
    /// Đảm bảo tính độc lập dữ liệu theo từng tài khoản người dùng
    /// </summary>
    public class UserPreferencesBUS
    {
        private static readonly object _fileLock = new();
        private readonly string _baseStorageDir;

        public UserPreferencesBUS(string? customStorageDir = null)
        {
            if (!string.IsNullOrWhiteSpace(customStorageDir))
            {
                _baseStorageDir = customStorageDir;
            }
            else
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                _baseStorageDir = Path.Combine(appData, "Finova", "Preferences");
            }

            try
            {
                if (!Directory.Exists(_baseStorageDir))
                {
                    Directory.CreateDirectory(_baseStorageDir);
                }
            }
            catch
            {
                // Fallback thư mục tạm nếu không có quyền ghi AppData
                _baseStorageDir = Path.Combine(Path.GetTempPath(), "Finova_Preferences");
                if (!Directory.Exists(_baseStorageDir))
                {
                    Directory.CreateDirectory(_baseStorageDir);
                }
            }
        }

        private string GetFilePath(int maNguoiDung)
        {
            return Path.Combine(_baseStorageDir, $"user_preferences_{maNguoiDung}.json");
        }

        /// <summary>
        /// Nạp các tuỳ chọn của người dùng theo MaNguoiDung
        /// </summary>
        public UserPreferencesDTO GetPreferences(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
            {
                return new UserPreferencesDTO { MaNguoiDung = maNguoiDung };
            }

            string filePath = GetFilePath(maNguoiDung);

            lock (_fileLock)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        string json = File.ReadAllText(filePath);
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var pref = JsonSerializer.Deserialize<UserPreferencesDTO>(json, options);
                        if (pref != null)
                        {
                            pref.MaNguoiDung = maNguoiDung;
                            return pref;
                        }
                    }
                }
                catch
                {
                    // Trả về mặc định nếu file lỗi hoặc corrupt
                }
            }

            return new UserPreferencesDTO { MaNguoiDung = maNguoiDung };
        }

        /// <summary>
        /// Lưu tuỳ chọn của người dùng xuống tệp cấu hình an toàn
        /// </summary>
        public bool SavePreferences(UserPreferencesDTO preferences, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (preferences == null)
            {
                errorMessage = "Dữ liệu tuỳ chọn không hợp lệ.";
                return false;
            }

            if (preferences.MaNguoiDung <= 0)
            {
                errorMessage = "Không xác định được mã người dùng.";
                return false;
            }

            // Đơn vị tiền tệ chuẩn của Finova hiện tại là VND
            if (string.IsNullOrWhiteSpace(preferences.DonViTienTe))
            {
                preferences.DonViTienTe = "VND";
            }

            // Ngôn ngữ mặc định VN
            if (string.IsNullOrWhiteSpace(preferences.NgonNgu))
            {
                preferences.NgonNgu = "VN";
            }

            string filePath = GetFilePath(preferences.MaNguoiDung);

            lock (_fileLock)
            {
                try
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(preferences, options);
                    File.WriteAllText(filePath, json);
                    return true;
                }
                catch (Exception ex)
                {
                    errorMessage = "Lỗi khi lưu cấu hình tuỳ chọn: " + ex.Message;
                    return false;
                }
            }
        }
    }
}
