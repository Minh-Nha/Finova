using System;
using System.Text.RegularExpressions;

namespace GUI.Helpers
{
    /// <summary>
    /// Quản lý tập trung toàn bộ biểu thức chính quy (Regex) và quy tắc kiểm tra định dạng cho hệ thống Finova.
    /// File này chỉ chịu trách nhiệm định nghĩa pattern và kiểm tra chuỗi, không chứa code UI event.
    /// </summary>
    public static class ValidationRegex
    {
        // -------------------------------------------------------------
        // A. EMAIL PATTERN
        // -------------------------------------------------------------
        // Hợp lệ: abc@gmail.com, minh.nha123@gmail.com
        // Không hợp lệ: abc, abc@, abc@gmail, abc @gmail.com, abc@@gmail.com
        public const string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        private static readonly Regex _emailRegex = new Regex(EmailPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // -------------------------------------------------------------
        // B. HỌ TÊN (VIETNAMESE FULL NAME) PATTERN
        // -------------------------------------------------------------
        // Cho phép: chữ cái Latin, chữ cái tiếng Việt có dấu, khoảng trắng.
        // Không cho phép: số, ký tự đặc biệt (@, #, !...), emoji.
        public const string VietnameseNamePattern = @"^[a-zA-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠàáâãèéêìíòóôõùúăđĩũơƯĂẠẢẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂưăạảấầẩẫậắằẳẵặẹẻẽềềểỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪễệỉịọỏốồổỗộớờởỡợụủứừỬỮỰỲỴÝỶỸửữựỳỵỷỹ\s]+$";
        private static readonly Regex _vietnameseNameRegex = new Regex(VietnameseNamePattern, RegexOptions.Compiled);

        // Ký tự đơn dùng cho realtime validation của họ tên (chữ cái hoặc khoảng trắng)
        private static readonly Regex _nameCharRegex = new Regex(@"^[a-zA-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠàáâãèéêìíòóôõùúăđĩũơƯĂẠẢẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂưăạảấầẩẫậắằẳẵặẹẻẽềềểỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪễệỉịọỏốồổỗộớờởỡợụủứừỬỮỰỲỴÝỶỸửữựỳỵỷỹ\s]$", RegexOptions.Compiled);

        // -------------------------------------------------------------
        // C. SỐ NGUYÊN (DIGITS ONLY)
        // -------------------------------------------------------------
        // Chỉ cho phép: 0-9
        public const string DigitsOnlyPattern = @"^\d+$";
        private static readonly Regex _digitsOnlyRegex = new Regex(DigitsOnlyPattern, RegexOptions.Compiled);

        // -------------------------------------------------------------
        // D. SỐ THẬP PHÂN / TIỀN TỆ (DECIMAL / CURRENCY)
        // -------------------------------------------------------------
        // Hỗ trợ cả dấu chấm (.) và dấu phẩy (,) phân tách thập phân, không chứa ký tự lạ
        public const string DecimalPattern = @"^\d+([.,]\d+)?$";
        private static readonly Regex _decimalRegex = new Regex(DecimalPattern, RegexOptions.Compiled);

        // -------------------------------------------------------------
        // E. SỐ ĐIỆN THOẠI (PHONE NUMBER)
        // -------------------------------------------------------------
        // Yêu cầu bắt buộc: CHÍNH XÁC 10 CHỮ SỐ KHI SUBMIT
        public const string PhonePattern = @"^\d{10}$";
        private static readonly Regex _phoneRegex = new Regex(PhonePattern, RegexOptions.Compiled);

        // -------------------------------------------------------------
        // F. TEXT LINH HOẠT THEO NGHIỆP VỤ
        // -------------------------------------------------------------
        // Tên thực thể ngắn (Tên tài khoản, Tên danh mục, Tên ngân sách, Tên mục tiêu)
        // Cho phép chữ, số, khoảng trắng và các ký tự phân tách phổ biến (-, _, ., &)
        public const string EntityNamePattern = @"^[\p{L}0-9\s._\-,/&()]+$";
        private static readonly Regex _entityNameRegex = new Regex(EntityNamePattern, RegexOptions.Compiled);

        // -------------------------------------------------------------
        // G. NỘI DUNG (CHỈ CHỮ CÁI, SỐ VÀ KHOẢNG TRẮNG - CHẶN KÝ TỰ ĐẶC BIỆT)
        // -------------------------------------------------------------
        // Cho phép: chữ cái Latin/tiếng Việt có dấu, chữ số 0-9, khoảng trắng
        // Chặn: toàn bộ ký tự đặc biệt (!, @, #, $, %, ^, &, *, emoji...)
        public const string AlphaNumericPattern = @"^[\p{L}0-9\s]+$";
        private static readonly Regex _alphaNumericRegex = new Regex(AlphaNumericPattern, RegexOptions.Compiled);

        // -------------------------------------------------------------
        // CÁC HÀM KIỂM TRA CHUỖI (VALIDATION METHODS)
        // -------------------------------------------------------------

        /// <summary>
        /// Kiểm tra định dạng email hợp lệ
        /// </summary>
        public static bool IsEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return _emailRegex.IsMatch(email.Trim());
        }

        /// <summary>
        /// Kiểm tra họ tên: chỉ gồm chữ cái tiếng Việt/tiếng Anh và khoảng trắng, không chứa số, ký tự đặc biệt, emoji
        /// </summary>
        public static bool IsVietnameseName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string trimmed = name.Trim();
            if (trimmed.Length < 2 || trimmed.Length > 100)
                return false;

            return _vietnameseNameRegex.IsMatch(trimmed);
        }

        /// <summary>
        /// Kiểm tra ký tự đơn khi gõ realtime cho họ tên (chỉ cho phép chữ và dấu cách)
        /// </summary>
        public static bool IsNameChar(string text)
        {
            if (string.IsNullOrEmpty(text))
                return true;

            foreach (char c in text)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Kiểm tra chuỗi chỉ chứa toàn chữ số 0-9
        /// </summary>
        public static bool IsDigitsOnly(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return _digitsOnlyRegex.IsMatch(text.Trim());
        }

        /// <summary>
        /// Kiểm tra chuỗi số thập phân hợp lệ (chấp nhận cả dấu chấm và dấu phẩy)
        /// </summary>
        public static bool IsDecimal(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return _decimalRegex.IsMatch(text.Trim());
        }

        /// <summary>
        /// Kiểm tra số điện thoại: BẮT BUỘC CHÍNH XÁC 10 CHỮ SỐ
        /// </summary>
        public static bool IsPhoneNumber(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return _phoneRegex.IsMatch(phone.Trim());
        }

        /// <summary>
        /// Kiểm tra tên thực thể (tài khoản, danh mục, ngân sách, mục tiêu): không được rỗng, không chứa ký tự nguy hiểm
        /// </summary>
        public static bool IsEntityNameValid(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string trimmed = name.Trim();
            if (trimmed.Length < 1 || trimmed.Length > 100)
                return false;

            return _entityNameRegex.IsMatch(trimmed);
        }

        /// <summary>
        /// Kiểm tra mật khẩu: không giới hạn chỉ chữ, cho phép chữ, số, ký tự đặc biệt; tối thiểu 6 ký tự
        /// </summary>
        public static bool IsPasswordValid(string? password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Mật khẩu không được để trống.";
                return false;
            }

            if (password.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự.";
                return false;
            }

            if (password.Length > 100)
            {
                errorMessage = "Mật khẩu không được vượt quá 100 ký tự.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra xác nhận mật khẩu khớp nhau
        /// </summary>
        public static bool IsConfirmPasswordMatch(string password, string confirmPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (password != confirmPassword)
            {
                errorMessage = "Mật khẩu xác nhận không khớp.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Kiểm tra ký tự đơn khi gõ realtime cho nội dung: cho phép chữ cái, chữ số và khoảng trắng; chặn ký tự đặc biệt
        /// </summary>
        public static bool IsAlphaNumericChar(string text)
        {
            if (string.IsNullOrEmpty(text))
                return true;

            foreach (char c in text)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ')
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Kiểm tra chuỗi chỉ chứa chữ cái, chữ số và khoảng trắng (không chứa ký tự đặc biệt)
        /// </summary>
        public static bool IsAlphaNumericWithSpace(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string trimmed = text.Trim();
            if (trimmed.Length < 1 || trimmed.Length > 255)
                return false;

            return _alphaNumericRegex.IsMatch(trimmed);
        }
    }
}
