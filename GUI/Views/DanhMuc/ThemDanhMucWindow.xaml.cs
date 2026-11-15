using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using BUS.Services;
using BUS.Services.AI;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ thêm mới danh mục thu chi cá nhân:
    /// Thu thập tên, loại (Thu/Chi), nhóm (Cố định/Khác) và biểu tượng danh mục,
    /// xác thực tính hợp lệ và gọi DanhMucBUS để thêm vào cơ sở dữ liệu.
    /// </summary>
    public partial class ThemDanhMucWindow : Window
    {
        private readonly DanhMucBUS _danhMucBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiRequest;

        /// <summary>
        /// Đánh dấu danh mục đã được thêm thành công để View cha biết và nạp lại dữ liệu.
        /// </summary>
        public bool IsAdded { get; private set; } = false;

        public ThemDanhMucWindow()
        {
            InitializeComponent();
            _danhMucBUS = new DanhMucBUS();

            // Gắn realtime validation: chặn ký tự đặc biệt, cho phép chữ cái, số và khoảng trắng
            InputValidationHelper.AttachEntityName(txtTenDanhMuc, 100);

            Loaded += (s, e) =>
            {
                txtTenDanhMuc.Focus();
            };

            txtTenDanhMuc.TextChanged += (s, e) =>
            {
                if (lblError.Visibility == Visibility.Visible)
                {
                    lblError.Visibility = Visibility.Collapsed;
                    lblError.Text = string.Empty;
                }
            };

            this.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    BtnClose_Click(this, new RoutedEventArgs());
                }
            };
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            _aiRequest?.Cancel();
            this.DialogResult = false;
            this.Close();
        }

        private async void BtnAISuggest_Click(object sender, RoutedEventArgs e)
        {
            await SuggestCategoryAsync();
        }

        private async void TxtAIPrompt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            await SuggestCategoryAsync();
        }

        private async Task SuggestCategoryAsync()
        {
            string input = txtAIPrompt.Text?.Trim() ?? string.Empty;
            if (input.Length < 3)
            {
                txtAIStatus.Text = "Hãy mô tả khoản tiền bạn muốn phân loại.";
                txtAIPrompt.Focus();
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                txtAIStatus.Text = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return;
            }

            var icons = cboBieuTuong.Items.Cast<ComboBoxItem>()
                .Where(x => x.Tag != null)
                .Select(x => (Tag: x.Tag!.ToString()!, Label: x.Content?.ToString() ?? string.Empty))
                .ToList();
            var existingNames = _danhMucBUS.GetByUser(userId).Select(x => x.TenDanhMuc).ToList();
            string prompt = AICategoryDraftParser.BuildSystemPrompt(existingNames, icons);

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(65));
            btnAISuggest.IsEnabled = false;
            cboAIProvider.IsEnabled = false;
            txtAIStatus.Text = "AI đang đề xuất danh mục phù hợp...";

            try
            {
                string provider = (cboAIProvider.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "GPT";
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(prompt, input, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", input) }, prompt, _aiRequest.Token);

                if (!result.Success)
                {
                    txtAIStatus.Text = result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
                    return;
                }

                var allowedIcons = icons.Select(x => x.Tag).ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (!AICategoryDraftParser.TryParse(result.Content, allowedIcons, out var draft, out string error))
                {
                    txtAIStatus.Text = error;
                    return;
                }

                ApplyAICategoryDraft(draft);
                bool duplicate = existingNames.Any(x =>
                    string.Equals(x.Trim(), draft.TenDanhMuc, StringComparison.CurrentCultureIgnoreCase));
                txtAIStatus.Text = duplicate
                    ? "Tên này đã có trong danh mục. Bạn có thể đổi tên trước khi lưu."
                    : $"Đã điền gợi ý bằng {(provider == "OLLAMA" ? "Ollama" : "GPT")}. Hãy kiểm tra trước khi lưu.";
            }
            catch (OperationCanceledException)
            {
                txtAIStatus.Text = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                txtAIStatus.Text = "Không thể tạo gợi ý: " + ex.Message;
            }
            finally
            {
                btnAISuggest.IsEnabled = true;
                cboAIProvider.IsEnabled = true;
            }
        }

        private void ApplyAICategoryDraft(AICategoryDraftDTO draft)
        {
            txtTenDanhMuc.Text = draft.TenDanhMuc;
            rbNhomCoDinh.IsChecked = draft.NhomDanhMuc == "CO_DINH";
            rbNhomKhac.IsChecked = draft.NhomDanhMuc != "CO_DINH";
            chkApDungNganSach.IsChecked = draft.ApDungNganSach;

            foreach (ComboBoxItem item in cboBieuTuong.Items)
            {
                if (string.Equals(item.Tag?.ToString(), draft.BieuTuong, StringComparison.OrdinalIgnoreCase))
                {
                    cboBieuTuong.SelectedItem = item;
                    break;
                }
            }
        }

        /// <summary>
        /// Xử lý sự kiện lưu danh mục mới: xác thực đầu vào, tạo đối tượng DanhMucDTO và gọi BUS.
        /// </summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            lblError.Visibility = Visibility.Collapsed;
            lblError.Text = string.Empty;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                lblError.Text = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // 1. Validate Tên danh mục (bắt buộc, không được chứa ký tự đặc biệt, 2-100 ký tự)
            string tenDanhMuc = txtTenDanhMuc.Text?.Trim() ?? string.Empty;
            if (!InputValidationHelper.ValidateEntityName(tenDanhMuc, out string err, "Tên danh mục") || tenDanhMuc.Length < 2)
            {
                if (tenDanhMuc.Length < 2) err = "Tên danh mục phải có ít nhất 2 ký tự.";
                lblError.Text = err;
                lblError.Visibility = Visibility.Visible;
                txtTenDanhMuc.Focus();
                return;
            }

            // 2. Lấy Nhóm danh mục (CỐ ĐỊNH / KHÁC)
            string nhom = (rbNhomCoDinh.IsChecked == true) ? "CO_DINH" : "KHAC";

            // 3. Lấy Biểu tượng đã chọn
            string bieuTuong = "KHAC";
            if (cboBieuTuong.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                bieuTuong = item.Tag.ToString()!;
            }

            var dto = new DanhMucDTO
            {
                MaNguoiDung = userId,
                TenDanhMuc = tenDanhMuc,
                NhomDanhMuc = nhom,
                BieuTuong = bieuTuong,
                ApDungNganSach = chkApDungNganSach.IsChecked == true,
                TrangThai = true
            };

            bool success = _danhMucBUS.Insert(dto, out string busError);
            if (!success)
            {
                lblError.Text = busError;
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning(busError, "Cảnh báo", this);
                return;
            }

            IsAdded = true;
            Controls.CustomMessageBox.ShowSuccess("Thêm danh mục mới thành công!", "Thông báo", this);
            this.DialogResult = true;
            this.Close();
        }
    }
}
