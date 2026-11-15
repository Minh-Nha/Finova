using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using BUS.Services;
using DTO;

namespace GUI.Views
{
    public partial class ThongBaoView : UserControl
    {
        private readonly ThongBaoBUS _thongBaoBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiDigestRequest;
        private List<ThongBaoDTO> _currentNotifications = new();
        private string _currentCategory = "TAT_CA";
        private bool _onlyUnread = false;
        private bool _isLoaded = false;
        private int _loadVersion;

        public ThongBaoView()
        {
            InitializeComponent();
            _thongBaoBUS = new ThongBaoBUS();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isLoaded) return;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;

            if (userId > 0)
            {
                // Quét tự động các phân hệ để tạo thông báo nếu có sự kiện thực tế mới
                try
                {
                    _thongBaoBUS.KiemTraVaTaoThongBaoTuDong(userId);
                }
                catch { /* Tránh crash UI nếu DB bận */ }
            }

            _isLoaded = true;
            LoadNotifications();
        }

        public async void LoadNotifications()
        {
            int loadVersion = ++_loadVersion;
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                _currentNotifications.Clear();
                icNotifications.ItemsSource = null;
                borderEmptyState.Visibility = Visibility.Visible;
                UpdateBadges(new ThongBaoCountDTO());
                return;
            }

            try
            {
                // Tải danh sách thông báo và số lượng badge trên background thread
                var (list, counts) = await System.Threading.Tasks.Task.Run(() => 
                    (_thongBaoBUS.GetList(userId, _currentCategory, _onlyUnread), _thongBaoBUS.GetCounts(userId)));

                if (loadVersion != _loadVersion) return;

                _currentNotifications = list;
                icNotifications.ItemsSource = list;

                // Cập nhật Empty State và Badge trên UI thread
                borderEmptyState.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                UpdateBadges(counts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách thông báo: {ex.Message}", "Lỗi tải thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AINotificationDigest_AnalyzeRequested(object sender, RoutedEventArgs e)
        {
            if (_currentNotifications.Count == 0)
            {
                aiNotificationDigest.Status = "Không có thông báo trong bộ lọc hiện tại để tóm tắt.";
                return;
            }

            _aiDigestRequest?.Cancel();
            _aiDigestRequest?.Dispose();
            _aiDigestRequest = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            aiNotificationDigest.SetBusy(true);
            aiNotificationDigest.Status = "Finova AI đang sắp xếp các việc cần chú ý...";

            try
            {
                var context = _currentNotifications.Take(30).Select(x => new
                {
                    x.TieuDe,
                    x.NoiDung,
                    Loai = x.LoaiText,
                    x.MucDoUuTien,
                    x.DaDoc,
                    NgayTao = x.NgayTao.ToString("yyyy-MM-dd HH:mm")
                });
                string systemPrompt = $$"""
                    Bạn là trợ lý thông báo của Finova. Chỉ dựa trên JSON dưới đây, viết bản tóm tắt tiếng Việt ngắn,
                    gồm: (1) tối đa 3 việc cần xử lý theo thứ tự ưu tiên, (2) các thông tin chỉ cần biết,
                    (3) một bước tiếp theo an toàn. Không tự thực hiện hành động, không bịa số liệu hoặc hạn chót.
                    Nếu không có việc khẩn cấp hãy nói rõ. Tối đa 750 ký tự.
                    Dữ liệu: {{JsonSerializer.Serialize(context)}}
                    """;
                string request = string.IsNullOrWhiteSpace(aiNotificationDigest.Prompt)
                    ? "Tóm tắt các thông báo và cho tôi biết việc nào cần xử lý trước."
                    : aiNotificationDigest.Prompt;
                string provider = aiNotificationDigest.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(systemPrompt, request, _aiDigestRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", request) }, systemPrompt, _aiDigestRequest.Token);

                aiNotificationDigest.Status = result.Success
                    ? $"{(provider == "OLLAMA" ? "Ollama" : "GPT")}: {result.Content.Trim()}"
                    : result.ErrorMessage ?? "Không thể kết nối tới AI.";
            }
            catch (OperationCanceledException)
            {
                aiNotificationDigest.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiNotificationDigest.Status = "Không thể tóm tắt thông báo: " + ex.Message;
            }
            finally
            {
                aiNotificationDigest.SetBusy(false);
            }
        }

        private void UpdateBadges(ThongBaoCountDTO counts)
        {
            // Toolbar tổng chưa đọc
            txtTotalUnread.Text = $"{counts.TongChuaDoc} chưa đọc";
            borderTotalUnread.Visibility = counts.TongChuaDoc > 0 ? Visibility.Visible : Visibility.Collapsed;

            // Badge trên các card phân loại
            SetCardBadge(badgeCardAll, txtBadgeCardAll, counts.TongChuaDoc);
            SetCardBadge(badgeCardNganSach, txtBadgeCardNganSach, counts.ChuaDocNganSach);
            SetCardBadge(badgeCardMucTieu, txtBadgeCardMucTieu, counts.ChuaDocMucTieu);
            SetCardBadge(badgeCardDinhKy, txtBadgeCardDinhKy, counts.ChuaDocDinhKy);
            SetCardBadge(badgeCardGoiYAI, txtBadgeCardGoiYAI, counts.ChuaDocGoiYAI);
            SetCardBadge(badgeCardCanhBao, txtBadgeCardCanhBao, counts.ChuaDocCanhBao);
            SetCardBadge(badgeCardGiaoDich, txtBadgeCardGiaoDich, counts.ChuaDocGiaoDich);
        }

        private static void SetCardBadge(Border badgeBorder, TextBlock badgeText, int count)
        {
            if (badgeBorder == null || badgeText == null) return;
            if (count > 0)
            {
                badgeText.Text = count > 99 ? "99+ mới" : $"{count} mới";
                badgeBorder.Visibility = Visibility.Visible;
            }
            else
            {
                badgeBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void CategoryFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag == null) return;

            _currentCategory = btn.Tag.ToString() ?? "TAT_CA";

            // Highlight card đang chọn
            ResetCategoryCardBorders();
            btn.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8472A"));
            btn.BorderThickness = new Thickness(2);

            LoadNotifications();
        }

        private void ResetCategoryCardBorders()
        {
            var defaultBorderBrush = (Brush)FindResource("GlassBorderBrush");
            btnFilterAll.BorderBrush = defaultBorderBrush;
            btnFilterAll.BorderThickness = new Thickness(1.5);
            btnFilterNganSach.BorderBrush = defaultBorderBrush;
            btnFilterNganSach.BorderThickness = new Thickness(1.5);
            btnFilterMucTieu.BorderBrush = defaultBorderBrush;
            btnFilterMucTieu.BorderThickness = new Thickness(1.5);
            btnFilterDinhKy.BorderBrush = defaultBorderBrush;
            btnFilterDinhKy.BorderThickness = new Thickness(1.5);
            btnFilterGoiYAI.BorderBrush = defaultBorderBrush;
            btnFilterGoiYAI.BorderThickness = new Thickness(1.5);
            btnFilterCanhBao.BorderBrush = defaultBorderBrush;
            btnFilterCanhBao.BorderThickness = new Thickness(1.5);
            btnFilterGiaoDich.BorderBrush = defaultBorderBrush;
            btnFilterGiaoDich.BorderThickness = new Thickness(1.5);
        }

        private void ViewMode_Checked(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;
            _onlyUnread = rbUnread.IsChecked == true;
            LoadNotifications();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            try
            {
                int newItems = _thongBaoBUS.KiemTraVaTaoThongBaoTuDong(userId);
                LoadNotifications();
                if (newItems > 0)
                {
                    MessageBox.Show($"Đã tạo mới {newItems} thông báo từ các sự kiện hệ thống.", "Làm mới thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi quét sự kiện: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnMarkAllRead_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            string? cat = _currentCategory == "TAT_CA" ? null : _currentCategory;

            int updated = _thongBaoBUS.MarkAllAsRead(userId, cat);
            LoadNotifications();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag == null) return;
            long notifId = Convert.ToInt64(btn.Tag);
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thông báo này?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                bool deleted = _thongBaoBUS.Delete(notifId, userId);
                if (deleted)
                {
                    LoadNotifications();
                }
                else
                {
                    MessageBox.Show("Không thể xóa thông báo hoặc thông báo không tồn tại.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void NotificationItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Kiểm tra nếu click từ nút Delete thì không xử lý click card
            if (e.OriginalSource is DependencyObject dep)
            {
                var parentButton = FindParent<Button>(dep);
                if (parentButton != null && parentButton.Tag != null)
                {
                    return; // Đang bấm nút xóa
                }
            }

            if (sender is not FrameworkElement el || el.DataContext is not ThongBaoDTO dto) return;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            // Đánh dấu đã đọc nếu chưa đọc
            if (!dto.DaDoc)
            {
                if (_thongBaoBUS.MarkAsRead(dto.MaThongBao, userId))
                {
                    dto.DaDoc = true;
                    LoadNotifications();
                }
            }

            // Điều hướng sang phân hệ liên quan nếu có
            if (dto.NavigationTarget != null)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.NavigateTo(dto.NavigationTarget);
            }
        }

        private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject? parent = VisualTreeHelper.GetParent(child);
            while (parent != null && parent is not T)
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as T;
        }
    }
}
