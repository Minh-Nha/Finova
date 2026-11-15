using System;
using System.IO;
using System.Text.Json;
using DTO;
using DAL;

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
        private readonly UserPreferencesDAL _dal = new();
        private readonly bool _useDatabase;

        public UserPreferencesBUS(string? customStorageDir = null)
        {
            _useDatabase = string.IsNullOrWhiteSpace(customStorageDir);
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

            try
            {
                var databasePreferences = _useDatabase ? _dal.Get(maNguoiDung) : null;
                if (databasePreferences != null) return databasePreferences;
            }
            catch
            {
                // Giữ khả năng dùng ứng dụng khi SQL tạm thời mất kết nối.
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
                            // Tự động chuyển cấu hình cũ trên máy lên SQL khi có thể.
                            if (_useDatabase) try { _dal.Upsert(pref); } catch { }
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

            string filePath = GetFilePath(preferences.MaNguoiDung);

            lock (_fileLock)
            {
                try
                {
                    if (_useDatabase) _dal.Upsert(preferences);

                    // Cache cục bộ để ứng dụng vẫn đọc được khi SQL tạm mất kết nối.
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(preferences, options);
                    string tempPath = filePath + ".tmp";
                    File.WriteAllText(tempPath, json);
                    File.Move(tempPath, filePath, true);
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
