using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Helpers
{
    /// <summary>
    /// Helper chịu trách nhiệm xử lý realtime input validation trên UI (PreviewTextInput, Paste/Clipboard, Selection)
    /// và cung cấp các hàm validation nghiệp vụ khi Submit form cho toàn bộ các màn hình trong Finova.
    /// </summary>
    public static class InputValidationHelper
    {
        // =========================================================================
        // 1. GẮN SỰ KIỆN CHO TEXTBOX (ATTACH METHODS)
        // =========================================================================

        /// <summary>
        /// Gắn quy tắc CHỈ NHẬP SỐ NGUYÊN (0-9) cho TextBox, đồng thời kiểm soát Paste/Clipboard.
        /// Không làm ảnh hưởng các phím điều hướng, Backspace, Delete, Ctrl+A, Ctrl+C.
        /// </summary>
        public static void AttachNumericOnly(TextBox? textBox, int? maxLength = null)
        {
            if (textBox == null) return;

            if (maxLength.HasValue)
            {
                textBox.MaxLength = maxLength.Value;
            }

            textBox.PreviewTextInput -= Numeric_PreviewTextInput;
            textBox.PreviewTextInput += Numeric_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, Numeric_Pasting);
            DataObject.AddPastingHandler(textBox, Numeric_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc CHỈ NHẬP SỐ THẬP PHÂN / TIỀN TỆ (0-9, tối đa một dấu '.' hoặc ',') cho TextBox.
        /// </summary>
        public static void AttachDecimalOnly(TextBox? textBox)
        {
            if (textBox == null) return;

            textBox.PreviewTextInput -= Decimal_PreviewTextInput;
            textBox.PreviewTextInput += Decimal_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, Decimal_Pasting);
            DataObject.AddPastingHandler(textBox, Decimal_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc SỐ ĐIỆN THOẠI:
        /// - Realtime: CHỈ nhận số 0-9, TỐI ĐA 10 số (không cho nhập số thứ 11).
        /// - Paste: Chặn nếu chứa chữ, ký tự lạ hoặc làm độ dài vượt quá 10 số.
        /// </summary>
        public static void AttachPhone(TextBox? textBox)
        {
            if (textBox == null) return;

            textBox.MaxLength = 10;

            textBox.PreviewTextInput -= Phone_PreviewTextInput;
            textBox.PreviewTextInput += Phone_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, Phone_Pasting);
            DataObject.AddPastingHandler(textBox, Phone_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc HỌ TÊN TIẾNG VIỆT:
        /// - Realtime: Chỉ cho phép chữ cái (tiếng Việt có dấu/tiếng Anh) và khoảng trắng.
        /// - Chặn hoàn toàn số, ký tự đặc biệt, emoji kể cả khi gõ hoặc Paste.
        /// </summary>
        public static void AttachVietnameseName(TextBox? textBox, int maxLength = 100)
        {
            if (textBox == null) return;

            textBox.MaxLength = maxLength;

            textBox.PreviewTextInput -= Name_PreviewTextInput;
            textBox.PreviewTextInput += Name_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, Name_Pasting);
            DataObject.AddPastingHandler(textBox, Name_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc MÃ OTP: Chỉ số, độ dài cố định (mặc định 6 chữ số).
        /// </summary>
        public static void AttachOtp(TextBox? textBox, int length = 6)
        {
            if (textBox == null) return;

            textBox.MaxLength = length;

            textBox.PreviewTextInput -= Otp_PreviewTextInput;
            textBox.PreviewTextInput += Otp_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, Otp_Pasting);
            DataObject.AddPastingHandler(textBox, Otp_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc NỘI DUNG (CHỈ CHỮ CÁI, SỐ VÀ KHOẢNG TRẮNG):
        /// - Realtime: Chỉ cho phép chữ (tiếng Việt/tiếng Anh), chữ số (0-9) và khoảng trắng.
        /// - Chặn hoàn toàn ký tự đặc biệt, emoji kể cả khi gõ hoặc Paste.
        /// </summary>
        public static void AttachAlphaNumericWithSpace(TextBox? textBox, int maxLength = 255)
        {
            if (textBox == null) return;

            textBox.MaxLength = maxLength;

            textBox.PreviewTextInput -= AlphaNumeric_PreviewTextInput;
            textBox.PreviewTextInput += AlphaNumeric_PreviewTextInput;

            DataObject.RemovePastingHandler(textBox, AlphaNumeric_Pasting);
            DataObject.AddPastingHandler(textBox, AlphaNumeric_Pasting);
        }

        /// <summary>
        /// Gắn quy tắc tên thực thể linh hoạt cho tên tài khoản/ngân hàng.
        /// Cho phép chữ, số và các ký tự phân tách thông dụng.
        /// </summary>
        public static void AttachEntityName(TextBox? textBox, int maxLength = 100)
        {
            if (textBox == null) return;

            textBox.MaxLength = maxLength;
            textBox.PreviewTextInput -= EntityName_PreviewTextInput;
            textBox.PreviewTextInput += EntityName_PreviewTextInput;
            DataObject.RemovePastingHandler(textBox, EntityName_Pasting);
            DataObject.AddPastingHandler(textBox, EntityName_Pasting);
        }

        // =========================================================================
        // 2. XỬ LÝ SỰ KIỆN PREVIEWTEXTINPUT (REALTIME TYPING)
        // =========================================================================

        private static void Numeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            string proposed = GetProposedText(textBox, e.Text);
            // Chuỗi sau khi chèn phải chỉ chứa số
            if (!ValidationRegex.IsDigitsOnly(proposed))
            {
                e.Handled = true;
            }
        }

        private static void Decimal_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            string proposed = GetProposedText(textBox, e.Text);

            // Cho phép người dùng đang gõ dở dấu phân tách (vd: "100." hoặc "100,")
            if (proposed == "." || proposed == ",")
            {
                e.Handled = true;
                return;
            }

            if (proposed.EndsWith(".") || proposed.EndsWith(","))
            {
                string baseNumber = proposed.Substring(0, proposed.Length - 1);
                if (!ValidationRegex.IsDigitsOnly(baseNumber))
                {
                    e.Handled = true;
                }
                return;
            }

            if (!ValidationRegex.IsDecimal(proposed))
            {
                e.Handled = true;
            }
        }

        private static void Phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            string proposed = GetProposedText(textBox, e.Text);

            // Chặn nếu có ký tự không phải số hoặc vượt quá 10 chữ số
            if (!ValidationRegex.IsDigitsOnly(proposed) || proposed.Length > 10)
            {
                e.Handled = true;
            }
        }

        private static void Name_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Chỉ cho phép chữ cái và khoảng trắng khi gõ từng ký tự
            if (!ValidationRegex.IsNameChar(e.Text))
            {
                e.Handled = true;
            }
        }

        private static void Otp_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            string proposed = GetProposedText(textBox, e.Text);
            if (!ValidationRegex.IsDigitsOnly(proposed) || proposed.Length > textBox.MaxLength)
            {
                e.Handled = true;
            }
        }

        private static void AlphaNumeric_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Chỉ cho phép chữ cái, chữ số và khoảng trắng (chặn ký tự đặc biệt)
            if (!ValidationRegex.IsAlphaNumericChar(e.Text))
            {
                e.Handled = true;
            }
        }

        private static void EntityName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox) return;
            string proposed = GetProposedText(textBox, e.Text);
            if (!string.IsNullOrWhiteSpace(proposed) && !ValidationRegex.IsEntityNameValid(proposed))
                e.Handled = true;
        }

        // =========================================================================
        // 3. XỬ LÝ SỰ KIỆN DÁN CLIPBOARD (PASTE HANDLING)
        // =========================================================================

        private static void Numeric_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                string proposed = GetProposedText(textBox, pasteText);

                if (!ValidationRegex.IsDigitsOnly(proposed) || (textBox.MaxLength > 0 && proposed.Length > textBox.MaxLength))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static void EntityName_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox || !e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                e.CancelCommand();
                return;
            }

            string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
            string proposed = GetProposedText(textBox, pasteText);
            if (!ValidationRegex.IsEntityNameValid(proposed) || (textBox.MaxLength > 0 && proposed.Length > textBox.MaxLength))
                e.CancelCommand();
        }

        public static bool ValidateEntityName(string? value, out string errorMessage, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"Vui lòng nhập {fieldName.ToLower()}.";
                return false;
            }

            if (!ValidationRegex.IsEntityNameValid(value))
            {
                errorMessage = $"{fieldName} chỉ được chứa chữ, số và các ký tự . _ - , / & ( ).";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private static void Decimal_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                string proposed = GetProposedText(textBox, pasteText);

                if (!ValidationRegex.IsDecimal(proposed))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static void Phone_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                string proposed = GetProposedText(textBox, pasteText);

                // Số điện thoại sau paste phải là toàn số và tối đa đúng 10 số
                if (!ValidationRegex.IsDigitsOnly(proposed) || proposed.Length > 10)
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static void Name_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                if (!ValidationRegex.IsNameChar(pasteText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static void Otp_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                string proposed = GetProposedText(textBox, pasteText);

                if (!ValidationRegex.IsDigitsOnly(proposed) || proposed.Length > textBox.MaxLength)
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private static void AlphaNumeric_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                string pasteText = (string)e.DataObject.GetData(DataFormats.UnicodeText);
                if (!ValidationRegex.IsAlphaNumericChar(pasteText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // =========================================================================
        // 4. TIỆN ÍCH TÍNH TOÁN VĂN BẢN KÈM VÙNG CHỌN (SELECTION REPLACEMENT)
        // =========================================================================

        /// <summary>
        /// Tính toán chuỗi kết quả nếu người dùng thực hiện gõ/dán văn bản mới,
        /// có xét đến vùng văn bản đang được bôi đen (SelectionStart, SelectionLength).
        /// </summary>
        public static string GetProposedText(TextBox textBox, string newText)
        {
            string currentText = textBox.Text ?? string.Empty;
            int selStart = textBox.SelectionStart;
            int selLength = textBox.SelectionLength;

            if (selStart < 0) selStart = 0;
            if (selStart > currentText.Length) selStart = currentText.Length;
            if (selLength < 0 || selStart + selLength > currentText.Length)
                selLength = currentText.Length - selStart;

            return currentText.Remove(selStart, selLength).Insert(selStart, newText ?? string.Empty);
        }

        // =========================================================================
        // 5. CÁC HÀM VALIDATION KHI SUBMIT FORM (SUBMIT VALIDATION)
        // =========================================================================

        /// <summary>
        /// Kết quả kiểm tra dữ liệu validation
        /// </summary>
        public readonly struct ValidationResult
        {
            public bool IsValid { get; }
            public string ErrorMessage { get; }

            public ValidationResult(bool isValid, string errorMessage = "")
            {
                IsValid = isValid;
                ErrorMessage = errorMessage ?? string.Empty;
            }

            public static ValidationResult Success() => new ValidationResult(true);
            public static ValidationResult Fail(string message) => new ValidationResult(false, message);

            public static implicit operator bool(ValidationResult result) => result.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Email khi Submit
        /// </summary>
        public static ValidationResult ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return ValidationResult.Fail("Vui lòng nhập địa chỉ email.");
            }

            if (!ValidationRegex.IsEmail(email))
            {
                return ValidationResult.Fail("Email không hợp lệ (ví dụ: example@domain.com).");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateEmail(string? email, out string errorMessage)
        {
            var res = ValidateEmail(email);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Số điện thoại khi Submit:
        /// BẮT BUỘC CHÍNH XÁC 10 CHỮ SỐ.
        /// </summary>
        public static ValidationResult ValidatePhoneNumber(string? phone, bool isRequired = false)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                if (isRequired)
                {
                    return ValidationResult.Fail("Vui lòng nhập số điện thoại.");
                }
                return ValidationResult.Success();
            }

            string cleanPhone = phone.Trim();
            if (!ValidationRegex.IsPhoneNumber(cleanPhone))
            {
                return ValidationResult.Fail("Số điện thoại phải gồm đúng 10 chữ số.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidatePhoneNumber(string? phone, out string errorMessage, bool isRequired = false)
        {
            var res = ValidatePhoneNumber(phone, isRequired);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Họ và tên / Tên (chỉ chữ cái và khoảng trắng) khi Submit
        /// </summary>
        public static ValidationResult ValidateVietnameseName(string? name, string fieldName = "Họ và tên")
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            if (!ValidationRegex.IsVietnameseName(name))
            {
                return ValidationResult.Fail($"{fieldName} chỉ được chứa chữ cái và khoảng trắng.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateVietnameseName(string? name, out string errorMessage, string fieldName = "Họ và tên")
        {
            var res = ValidateVietnameseName(name, fieldName);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Số tài khoản ngân hàng khi Submit:
        /// Bắt buộc nhập (khi isRequired = true), chỉ chứa chữ số, độ dài từ minLength đến maxLength.
        /// </summary>
        public static ValidationResult ValidateAccountNumber(string? accountNumber, bool isRequired = true, int minLength = 4, int maxLength = 30)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                if (isRequired)
                {
                    return ValidationResult.Fail("Vui lòng nhập số tài khoản.");
                }
                return ValidationResult.Success();
            }

            string clean = accountNumber.Trim();
            if (!ValidationRegex.IsDigitsOnly(clean))
            {
                return ValidationResult.Fail("Số tài khoản chỉ được chứa chữ số (0-9).");
            }

            if (clean.Length < minLength)
            {
                return ValidationResult.Fail($"Số tài khoản phải có ít nhất {minLength} chữ số.");
            }

            if (clean.Length > maxLength)
            {
                return ValidationResult.Fail($"Số tài khoản không được vượt quá {maxLength} chữ số.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateAccountNumber(string? accountNumber, out string errorMessage, bool isRequired = true, int minLength = 4, int maxLength = 30)
        {
            var res = ValidateAccountNumber(accountNumber, isRequired, minLength, maxLength);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Mật khẩu khi Submit:
        /// Không rỗng, độ dài tối thiểu, cho phép chữ, số, ký tự đặc biệt.
        /// </summary>
        public static ValidationResult ValidatePassword(string? password, string fieldName = "Mật khẩu", int minLength = 6)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            if (password.Length < minLength)
            {
                return ValidationResult.Fail($"{fieldName} phải có ít nhất {minLength} ký tự.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidatePassword(string? password, out string errorMessage, string fieldName = "Mật khẩu", int minLength = 6)
        {
            var res = ValidatePassword(password, fieldName, minLength);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra số tiền / số dương (> 0) khi Submit
        /// </summary>
        public static ValidationResult ValidatePositiveNumber(string? text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            if (!CurrencyInputHelper.TryParse(text, out decimal value))
            {
                return ValidationResult.Fail($"{fieldName} không phải là số hợp lệ.");
            }

            if (value <= 0)
            {
                return ValidationResult.Fail($"{fieldName} phải lớn hơn 0.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidatePositiveNumber(string? text, string fieldName, out decimal value, out string errorMessage)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                errorMessage = $"Vui lòng nhập {fieldName.ToLower()}.";
                return false;
            }

            if (!CurrencyInputHelper.TryParse(text, out value))
            {
                errorMessage = $"{fieldName} không phải là số hợp lệ.";
                return false;
            }

            if (value <= 0)
            {
                errorMessage = $"{fieldName} phải lớn hơn 0.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Kiểm tra số không âm (>= 0) khi Submit
        /// </summary>
        public static ValidationResult ValidateNonNegativeNumber(string? text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            if (!CurrencyInputHelper.TryParse(text, out decimal value))
            {
                return ValidationResult.Fail($"{fieldName} không phải là số hợp lệ.");
            }

            if (value < 0)
            {
                return ValidationResult.Fail($"{fieldName} không được là số âm.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateNonNegativeNumber(string? text, string fieldName, out decimal value, out string errorMessage)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                errorMessage = $"Vui lòng nhập {fieldName.ToLower()}.";
                return false;
            }

            if (!CurrencyInputHelper.TryParse(text, out value))
            {
                errorMessage = $"{fieldName} không phải là số hợp lệ.";
                return false;
            }

            if (value < 0)
            {
                errorMessage = $"{fieldName} không được là số âm.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Kiểm tra trường văn bản bắt buộc (tên thực thể, nội dung, ghi chú)
        /// </summary>
        public static ValidationResult ValidateRequiredText(string? text, string fieldName, int minLength = 1, int maxLength = 255)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            string trimmed = text.Trim();
            if (trimmed.Length < minLength)
            {
                return ValidationResult.Fail($"{fieldName} phải có ít nhất {minLength} ký tự.");
            }

            if (trimmed.Length > maxLength)
            {
                return ValidationResult.Fail($"{fieldName} không được vượt quá {maxLength} ký tự.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateRequiredText(string? text, string fieldName, out string errorMessage, int minLength = 1, int maxLength = 255)
        {
            var res = ValidateRequiredText(text, fieldName, minLength, maxLength);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra khoảng ngày: ngày kết thúc không được trước ngày bắt đầu
        /// </summary>
        public static ValidationResult ValidateDateRange(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue)
            {
                return ValidationResult.Fail("Vui lòng chọn ngày bắt đầu.");
            }

            if (!endDate.HasValue)
            {
                return ValidationResult.Fail("Vui lòng chọn ngày kết thúc.");
            }

            if (endDate.Value.Date < startDate.Value.Date)
            {
                return ValidationResult.Fail("Ngày kết thúc không được trước ngày bắt đầu.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateDateRange(DateTime? startDate, DateTime? endDate, out string errorMessage)
        {
            var res = ValidateDateRange(startDate, endDate);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra ComboBox đã chọn mục hợp lệ chưa
        /// </summary>
        public static ValidationResult ValidateComboBoxSelected(ComboBox? comboBox, string fieldName)
        {
            if (comboBox == null || comboBox.SelectedIndex < 0 || comboBox.SelectedItem == null)
            {
                return ValidationResult.Fail($"Vui lòng chọn {fieldName.ToLower()}.");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateComboBoxSelected(ComboBox? comboBox, string fieldName, out string errorMessage)
        {
            var res = ValidateComboBoxSelected(comboBox, fieldName);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của Nội dung khi Submit:
        /// Bắt buộc nhập, không được chứa ký tự đặc biệt (chỉ cho phép chữ cái, số và khoảng trắng).
        /// </summary>
        public static ValidationResult ValidateAlphaNumericText(string? text, string fieldName = "Nội dung", int minLength = 1, int maxLength = 255)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return ValidationResult.Fail($"Vui lòng nhập {fieldName.ToLower()}.");
            }

            string trimmed = text.Trim();
            if (trimmed.Length < minLength)
            {
                return ValidationResult.Fail($"{fieldName} phải có ít nhất {minLength} ký tự.");
            }

            if (trimmed.Length > maxLength)
            {
                return ValidationResult.Fail($"{fieldName} không được vượt quá {maxLength} ký tự.");
            }

            if (!ValidationRegex.IsAlphaNumericWithSpace(trimmed))
            {
                return ValidationResult.Fail($"{fieldName} không được chứa ký tự đặc biệt (chỉ cho phép chữ cái, số và khoảng trắng).");
            }

            return ValidationResult.Success();
        }

        public static bool ValidateAlphaNumericText(string? text, out string errorMessage, string fieldName = "Nội dung", int minLength = 1, int maxLength = 255)
        {
            var res = ValidateAlphaNumericText(text, fieldName, minLength, maxLength);
            errorMessage = res.ErrorMessage;
            return res.IsValid;
        }
    }
}
