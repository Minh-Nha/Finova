using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Helpers
{
    /// <summary>
    /// Helper xử lý tự động định dạng tiền tệ (VD: "1,000,000 đ") cho TextBox trong WPF.
    /// Đảm bảo:
    /// 1. Tự động nhóm hàng nghìn bằng dấu phẩy ',', hậu tố ' đ'.
    /// 2. Giữ nguyên vị trí con trỏ thông minh khi gõ, sửa ở giữa, xóa, paste.
    /// 3. Chặn ký tự chữ cái, khoảng trắng và ký tự lạ.
    /// 4. Hỗ trợ lấy giá trị số thuần (decimal) gửi xuống database và nạp dữ liệu khi sửa.
    /// </summary>
    public static class CurrencyInputHelper
    {
        public const string CurrencySuffix = " đ";

        #region Attached Dependency Property: IsCurrency

        public static readonly DependencyProperty IsCurrencyProperty =
            DependencyProperty.RegisterAttached(
                "IsCurrency",
                typeof(bool),
                typeof(CurrencyInputHelper),
                new PropertyMetadata(false, OnIsCurrencyChanged));

        public static bool GetIsCurrency(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsCurrencyProperty);
        }

        public static void SetIsCurrency(DependencyObject obj, bool value)
        {
            obj.SetValue(IsCurrencyProperty, value);
        }

        private static void OnIsCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                if ((bool)e.NewValue)
                {
                    Attach(textBox);
                }
                else
                {
                    Detach(textBox);
                }
            }
        }

        #endregion

        #region Private State Property

        private class CurrencyFormattingState
        {
            public bool IsFormatting { get; set; }
        }

        private static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(CurrencyFormattingState),
                typeof(CurrencyInputHelper),
                new PropertyMetadata(null));

        private static CurrencyFormattingState GetState(TextBox textBox)
        {
            var state = (CurrencyFormattingState)textBox.GetValue(StateProperty);
            if (state == null)
            {
                state = new CurrencyFormattingState();
                textBox.SetValue(StateProperty, state);
            }
            return state;
        }

        #endregion

        #region Attach & Detach

        /// <summary>
        /// Gắn cơ chế tự động định dạng tiền tệ cho TextBox.
        /// </summary>
        public static void Attach(TextBox? textBox)
        {
            if (textBox == null) return;

            // Tránh gắn trùng lặp sự kiện
            Detach(textBox);

            textBox.PreviewTextInput += TextBox_PreviewTextInput;
            textBox.PreviewKeyDown += TextBox_PreviewKeyDown;
            textBox.TextChanged += TextBox_TextChanged;
            textBox.SelectionChanged += TextBox_SelectionChanged;
            DataObject.AddPastingHandler(textBox, TextBox_Pasting);

            // Nếu ô đã có sẵn nội dung (ví dụ nạp từ database), format ngay
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                FormatTextBox(textBox);
            }
        }

        /// <summary>
        /// Gỡ bỏ cơ chế định dạng tiền tệ khỏi TextBox.
        /// </summary>
        public static void Detach(TextBox? textBox)
        {
            if (textBox == null) return;

            textBox.PreviewTextInput -= TextBox_PreviewTextInput;
            textBox.PreviewKeyDown -= TextBox_PreviewKeyDown;
            textBox.TextChanged -= TextBox_TextChanged;
            textBox.SelectionChanged -= TextBox_SelectionChanged;
            DataObject.RemovePastingHandler(textBox, TextBox_Pasting);
        }

        #endregion

        #region Event Handlers

        private static void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox) return;

            // Chỉ cho phép chữ số 0-9
            if (!e.Text.All(char.IsDigit))
            {
                e.Handled = true;
            }
        }

        private static void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            // Chặn phím cách (Space)
            if (e.Key == Key.Space)
            {
                e.Handled = true;
                return;
            }

            string text = textBox.Text;
            int caret = textBox.CaretIndex;

            // Xử lý phím Backspace thông minh
            if (e.Key == Key.Back && textBox.SelectionLength == 0)
            {
                if (caret > 0 && caret <= text.Length)
                {
                    // Nếu con trỏ đang ở ngay sau dấu phân cách nghìn ','
                    if (text[caret - 1] == ',')
                    {
                        // Nhảy lùi con trỏ về trước dấu phẩy để Backspace xóa chữ số đứng trước
                        textBox.CaretIndex = caret - 1;
                    }
                    // Nếu con trỏ đang lọt vào bên trong hậu tố " đ"
                    else if (text.EndsWith(CurrencySuffix) && caret > text.Length - CurrencySuffix.Length)
                    {
                        // Đưa con trỏ về trước hậu tố " đ"
                        textBox.CaretIndex = Math.Max(0, text.Length - CurrencySuffix.Length);
                    }
                }
            }

            // Xử lý phím Delete thông minh
            if (e.Key == Key.Delete && textBox.SelectionLength == 0)
            {
                if (caret < text.Length)
                {
                    // Nếu con trỏ đang ở ngay trước dấu phân cách nghìn ','
                    if (text[caret] == ',')
                    {
                        // Nhảy tiến con trỏ qua dấu phẩy để Delete xóa chữ số tiếp theo
                        textBox.CaretIndex = caret + 1;
                    }
                    // Nếu con trỏ đang ở ngay trước hoặc trong hậu tố " đ"
                    else if (text.EndsWith(CurrencySuffix) && caret >= text.Length - CurrencySuffix.Length)
                    {
                        // Không cho phép Delete xóa mất hậu tố " đ"
                        e.Handled = true;
                    }
                }
            }
        }

        private static void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            var state = GetState(textBox);
            if (state.IsFormatting) return;

            FormatTextBox(textBox);
        }

        private static void TextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            var state = GetState(textBox);
            if (state.IsFormatting) return;

            // Khi người dùng chỉ đặt con trỏ (không bôi đen văn bản)
            if (textBox.SelectionLength == 0 && textBox.Text.EndsWith(CurrencySuffix))
            {
                int maxCaret = textBox.Text.Length - CurrencySuffix.Length;
                // Nếu con trỏ nhảy ra sau hậu tố " đ", đưa về trước " đ"
                if (textBox.CaretIndex > maxCaret)
                {
                    textBox.CaretIndex = maxCaret;
                }
            }
        }

        private static void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox textBox) return;

            if (e.DataObject.GetDataPresent(DataFormats.Text))
            {
                string pasteRaw = (string)e.DataObject.GetData(DataFormats.Text);
                if (string.IsNullOrEmpty(pasteRaw))
                {
                    e.CancelCommand();
                    return;
                }

                // Trích xuất các chữ số từ chuỗi dán (chấp nhận cả chuỗi đã có dấu phẩy hoặc "đ")
                string digits = new string(pasteRaw.Where(char.IsDigit).ToArray());
                if (string.IsNullOrEmpty(digits))
                {
                    e.CancelCommand();
                    return;
                }

                int selStart = textBox.SelectionStart;
                int selLen = textBox.SelectionLength;
                string currentText = textBox.Text;

                string before = currentText.Substring(0, Math.Min(selStart, currentText.Length));
                string after = currentText.Substring(Math.Min(selStart + selLen, currentText.Length));

                textBox.Text = before + digits + after;
                e.CancelCommand();
                e.Handled = true;
            }
            else
            {
                e.CancelCommand();
                e.Handled = true;
            }
        }

        #endregion

        #region Core Formatting Logic

        private static void FormatTextBox(TextBox textBox)
        {
            var state = GetState(textBox);
            string text = textBox.Text;

            // Nếu rỗng hoặc chỉ có khoảng trắng, cho phép rỗng để hiển thị Placeholder
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            // 1. Đếm số lượng chữ số đứng trước con trỏ hiện tại
            int caret = textBox.CaretIndex;
            int digitsBeforeCaret = 0;
            for (int i = 0; i < Math.Min(caret, text.Length); i++)
            {
                if (char.IsDigit(text[i]))
                {
                    digitsBeforeCaret++;
                }
            }

            // 2. Trích xuất toàn bộ chữ số
            string rawDigits = new string(text.Where(char.IsDigit).ToArray());

            // Nếu người dùng vừa xóa hết tất cả chữ số
            if (string.IsNullOrEmpty(rawDigits))
            {
                state.IsFormatting = true;
                textBox.Text = string.Empty;
                state.IsFormatting = false;
                return;
            }

            // Chuẩn hóa loại bỏ số 0 dư thừa ở đầu (VD: "05" -> "5", nhưng "0" -> "0")
            rawDigits = rawDigits.TrimStart('0');
            if (string.IsNullOrEmpty(rawDigits))
            {
                rawDigits = "0";
            }

            // Giới hạn an toàn tối đa 15 chữ số (hàng triệu tỷ đồng)
            if (rawDigits.Length > 15)
            {
                rawDigits = rawDigits.Substring(0, 15);
            }

            if (!decimal.TryParse(rawDigits, NumberStyles.None, CultureInfo.InvariantCulture, out decimal number))
            {
                return;
            }

            // 3. Tạo chuỗi định dạng chuẩn: "1,000,000 đ"
            string formatted = string.Format(CultureInfo.InvariantCulture, "{0:N0}{1}", number, CurrencySuffix);

            // Nếu chuỗi hiển thị không thay đổi thì không cần cập nhật
            if (formatted == text)
            {
                return;
            }

            state.IsFormatting = true;
            textBox.Text = formatted;
            state.IsFormatting = false;

            // 4. Khôi phục vị trí con trỏ thông minh
            int newCaret = 0;
            int count = 0;

            if (digitsBeforeCaret <= 0)
            {
                newCaret = 0;
            }
            else
            {
                for (int i = 0; i < formatted.Length; i++)
                {
                    if (char.IsDigit(formatted[i]))
                    {
                        count++;
                        if (count == digitsBeforeCaret)
                        {
                            newCaret = i + 1;
                            break;
                        }
                    }
                }

                // Nếu con trỏ ở cuối hoặc vượt qua số chữ số đã có
                if (count < digitsBeforeCaret)
                {
                    newCaret = Math.Max(0, formatted.Length - CurrencySuffix.Length);
                }
            }

            // Đảm bảo con trỏ không bao giờ nằm sau hậu tố " đ"
            int maxCaret = Math.Max(0, formatted.Length - CurrencySuffix.Length);
            if (newCaret > maxCaret)
            {
                newCaret = maxCaret;
            }

            textBox.CaretIndex = newCaret;
        }

        #endregion

        #region Public Methods & Helpers

        /// <summary>
        /// Định dạng một số tiền sang chuỗi hiển thị chuẩn Finova: VD: 1000000 -> "1,000,000 đ"
        /// </summary>
        public static string Format(decimal amount)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:N0}{1}", amount, CurrencySuffix);
        }

        public static string Format(long amount)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:N0}{1}", amount, CurrencySuffix);
        }

        public static string Format(int amount)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:N0}{1}", amount, CurrencySuffix);
        }

        /// <summary>
        /// Phân tích chuỗi tiền tệ (có thể có dấu ',', '.', 'đ', '₫', khoảng trắng) về giá trị số thuần.
        /// </summary>
        public static bool TryParse(string? text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string s = text.Trim();

            // Loại bỏ các ký hiệu tiền tệ và khoảng trắng
            s = s.Replace("đ", "", StringComparison.OrdinalIgnoreCase)
                 .Replace("₫", "", StringComparison.OrdinalIgnoreCase)
                 .Replace("VND", "", StringComparison.OrdinalIgnoreCase)
                 .Replace("VNĐ", "", StringComparison.OrdinalIgnoreCase)
                 .Replace(" ", "");

            if (string.IsNullOrEmpty(s)) return false;

            // Xử lý dấu phân cách
            int lastComma = s.LastIndexOf(',');
            int lastDot = s.LastIndexOf('.');

            if (lastComma >= 0 && lastDot >= 0)
            {
                if (lastDot > lastComma)
                {
                    // Chuẩn US: 1,000,000.50 (phẩy là hàng nghìn, chấm là thập phân)
                    s = s.Replace(",", "");
                }
                else
                {
                    // Chuẩn VN: 1.000.000,50 (chấm là hàng nghìn, phẩy là thập phân)
                    s = s.Replace(".", "").Replace(",", ".");
                }
            }
            else if (lastComma >= 0)
            {
                // Dấu phẩy là phân cách hàng nghìn (1,000,000)
                s = s.Replace(",", "");
            }
            else if (lastDot >= 0)
            {
                // Nếu có nhiều hơn 1 dấu chấm (VD: 1.000.000) -> là phân cách hàng nghìn
                if (s.Count(c => c == '.') > 1)
                {
                    s = s.Replace(".", "");
                }
                else if (s.Length - lastDot == 4)
                {
                    // VD: 1.000 (đúng 3 chữ số sau chấm) -> hàng nghìn
                    s = s.Replace(".", "");
                }
            }

            // Chỉ giữ lại số và dấu chấm thập phân / dấu trừ nếu có
            s = Regex.Replace(s, @"[^\d\.\-]", "");

            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Lấy số tiền thuần từ TextBox. Nếu rỗng hoặc không hợp lệ, trả về 0.
        /// </summary>
        public static decimal GetAmount(TextBox? textBox)
        {
            if (textBox == null || string.IsNullOrWhiteSpace(textBox.Text)) return 0m;
            return TryParse(textBox.Text, out decimal val) ? val : 0m;
        }

        /// <summary>
        /// Lấy số tiền thuần từ chuỗi văn bản. Nếu rỗng hoặc không hợp lệ, trả về 0.
        /// </summary>
        public static decimal GetAmount(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return TryParse(text, out decimal val) ? val : 0m;
        }

        /// <summary>
        /// Gán giá trị số vào TextBox và tự động định dạng hiển thị.
        /// </summary>
        public static void SetAmount(TextBox? textBox, decimal amount)
        {
            if (textBox == null) return;
            textBox.Text = Format(amount);
        }

        public static void SetAmount(TextBox? textBox, long amount)
        {
            if (textBox == null) return;
            textBox.Text = Format(amount);
        }

        #endregion

        #region Extension Methods

        public static decimal GetCurrencyValue(this TextBox textBox)
        {
            return GetAmount(textBox);
        }

        public static void SetCurrencyValue(this TextBox textBox, decimal amount)
        {
            SetAmount(textBox, amount);
        }

        #endregion
    }
}
