using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using BUS.Services;
using BUS.Services.AI;
using BUS;
using DTO;
using GUI.Controls;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class AIChatView : UserControl
    {
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private readonly AIChatBUS _chatHistoryBUS = new();
        private readonly UserPreferencesBUS _preferencesBUS = new();
        private CancellationTokenSource? _activeRequest;
        private readonly List<AIChatSessionDTO> _sessions = new List<AIChatSessionDTO>();
        private AIChatSessionDTO _currentSession = new AIChatSessionDTO();
        private bool _isSending = false;
        private bool _hasLoaded;
        private string _selectedProvider = "GPT";
        private bool _suppressProviderChange;
        private bool IsOllama => _selectedProvider == "OLLAMA";
        private string ProviderDisplayName => IsOllama ? "Ollama" : "GPT";

        public AIChatView()
        {
            InitializeComponent();
            Loaded += AIChatView_Loaded;
            Unloaded += (_, _) => _activeRequest?.Cancel();
            UpdateProviderDisplay();
        }

        private async void AIChatView_Loaded(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            SuggestionsPanel.Visibility = _preferencesBUS.GetPreferences(userId).GoiYTuAI
                ? Visibility.Visible
                : Visibility.Collapsed;
            if (_hasLoaded) return;
            _hasLoaded = true;
            try
            {
                var saved = await Task.Run(() => _chatHistoryBUS.GetSessions(userId));
                _sessions.AddRange(saved.OrderBy(session => session.UpdatedAt));
                if (_sessions.Count > 0)
                    await SwitchSessionAsync(_sessions[^1]);
                else
                    await StartNewSessionAsync();
            }
            catch (Exception ex)
            {
                CustomMessageBox.ShowError($"Không thể tải lịch sử chat: {ex.Message}", "Lỗi lịch sử", Window.GetWindow(this));
                await StartNewSessionAsync(persist: false);
            }
        }

        private async void AIProvider_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressProviderChange) return;
            if (cbAIProvider?.SelectedItem is not ComboBoxItem item || item.Tag is not string provider)
                return;

            string normalized = provider.Trim().ToUpperInvariant();
            if (normalized is not ("GPT" or "OLLAMA") || normalized == _selectedProvider)
                return;
            if (_isSending)
            {
                cbAIProvider.SelectedIndex = IsOllama ? 1 : 0;
                return;
            }

            string previousProvider = _selectedProvider;
            _selectedProvider = normalized;
            string model = IsOllama ? _ollamaSettings.DisplayModel : "gpt-oss-120b";

            if (_hasLoaded && _sessions.Contains(_currentSession))
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                bool updated;
                try
                {
                    updated = await Task.Run(() =>
                        _chatHistoryBUS.UpdateProvider(userId, _currentSession.Id, normalized, model));
                }
                catch
                {
                    updated = false;
                }

                if (!updated)
                {
                    _selectedProvider = previousProvider;
                    _suppressProviderChange = true;
                    cbAIProvider.SelectedIndex = IsOllama ? 1 : 0;
                    _suppressProviderChange = false;
                    UpdateProviderDisplay();
                    CustomMessageBox.ShowError("Không thể cập nhật model cho cuộc trò chuyện này.", "Lỗi đổi model", Window.GetWindow(this));
                    return;
                }

                _currentSession.Provider = normalized;
                _currentSession.Model = model;
                _currentSession.UpdatedAt = DateTime.Now;
            }
            UpdateProviderDisplay();
        }

        private void UpdateProviderDisplay()
        {
            if (ProviderName == null || ProviderModel == null) return;
            ProviderName.Text = $"Finova AI ({ProviderDisplayName})";
            ProviderModel.Text = IsOllama ? _ollamaSettings.DisplayModel : "gpt-oss-120b";
        }

        #region Session & History Management

        private async Task StartNewSessionAsync(bool persist = true)
        {
            string? userName = UserSession.CurrentUser?.HoTen;
            if (string.IsNullOrWhiteSpace(userName))
                userName = "bạn";

            _currentSession = new AIChatSessionDTO
            {
                MaNguoiDung = UserSession.CurrentUser?.MaNguoiDung ?? 0,
                Title = "Cuộc trò chuyện mới",
                Provider = _selectedProvider,
                Model = IsOllama ? _ollamaSettings.DisplayModel : "gpt-oss-120b",
                MessagesLoaded = true
            };

            // Tin nhắn chào mừng ban đầu
            var welcomeMessage = new ChatMessageDTO(
                "assistant",
                $"Xin chào **{userName}**! Tôi là **Finova AI Assistant** - Trợ lý tài chính cá nhân thông minh của bạn.\n\n" +
                "Tôi có thể hỗ trợ bạn trực tiếp:\n" +
                "- **Phân tích tài chính:** Thu nhập, chi tiêu, số dư và tỷ lệ tiết kiệm tháng này.\n" +
                "- **Kiểm soát ngân sách:** Cảnh báo nguy cơ chi tiêu chạm trần hoặc vượt hạn mức.\n" +
                "- **Mục tiêu & Tiết kiệm:** Tính thời gian hoàn thành mục tiêu, lập kế hoạch tích lũy 50/30/20.\n" +
                "- **Chuẩn mức sống:** Ước tính mức thu nhập đủ sống tại TP.HCM, Hà Nội và các tỉnh thành.\n\n" +
                "> *Bạn có thể chọn nhanh một câu hỏi gợi ý bên dưới hoặc nhập câu hỏi trực tiếp để bắt đầu!*");

            _currentSession.Messages.Add(welcomeMessage);
            if (persist && !await Task.Run(() => _chatHistoryBUS.CreateSession(_currentSession, welcomeMessage.Content)))
                throw new InvalidOperationException("Không thể tạo phiên chat trong cơ sở dữ liệu.");
            _sessions.Add(_currentSession);

            RefreshHistoryList();
            RenderAllMessages();
        }

        private void RefreshHistoryList()
        {
            panelHistoryList.Children.Clear();

            if (_sessions.Count == 0)
            {
                var emptyNotice = new TextBlock
                {
                    Text = "Chưa có cuộc trò chuyện nào",
                    Foreground = (Brush)FindResource("TextSecondaryBrush"),
                    FontSize = 12,
                    Margin = new Thickness(16, 8, 16, 8)
                };
                panelHistoryList.Children.Add(emptyNotice);
                return;
            }

            foreach (var session in _sessions.AsEnumerable().Reverse())
            {
                bool isActive = session.Id == _currentSession.Id;
                var style = (Style)FindResource(isActive ? "HistoryItemActiveStyle" : "HistoryItemStyle");

                var btn = new Button
                {
                    Style = style,
                    Tag = session
                };

                var itemGrid = new Grid();
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var sp = new StackPanel();
                var tbTitle = new TextBlock
                {
                    Text = session.Title,
                    FontSize = 13.5,
                    FontWeight = FontWeights.Bold,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Foreground = isActive
                        ? (Brush)FindResource("PrimaryAccentBrush")
                        : (Brush)FindResource("TextPrimaryBrush"),
                    Margin = new Thickness(0, 0, 0, 3)
                };

                var tbDate = new TextBlock
                {
                    Text = session.FormattedDate,
                    FontSize = 11.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = (Brush)FindResource("TextSecondaryBrush")
                };

                sp.Children.Add(tbTitle);
                sp.Children.Add(tbDate);
                Grid.SetColumn(sp, 0);
                itemGrid.Children.Add(sp);

                var deleteButton = new Button
                {
                    Content = "×",
                    Tag = session,
                    ToolTip = "Xóa cuộc trò chuyện",
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Foreground = (Brush)FindResource("TextSecondaryBrush"),
                    FontSize = 18,
                    Padding = new Thickness(8, 0, 2, 0),
                    Cursor = Cursors.Hand
                };
                deleteButton.Click += async (_, args) =>
                {
                    args.Handled = true;
                    await DeleteSessionAsync(session);
                };
                Grid.SetColumn(deleteButton, 1);
                itemGrid.Children.Add(deleteButton);
                btn.Content = itemGrid;

                btn.Click += async (s, e) =>
                {
                    if (btn.Tag is AIChatSessionDTO targetSession && targetSession.Id != _currentSession.Id)
                    {
                        await SwitchSessionAsync(targetSession);
                    }
                };

                panelHistoryList.Children.Add(btn);
            }
        }

        private async Task SwitchSessionAsync(AIChatSessionDTO session)
        {
            if (_isSending)
                return;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (!session.MessagesLoaded)
            {
                session.Messages = await Task.Run(() => _chatHistoryBUS.GetMessages(userId, session.Id));
                session.MessagesLoaded = true;
            }

            _currentSession = session;
            _selectedProvider = session.Provider == "OLLAMA" ? "OLLAMA" : "GPT";
            _suppressProviderChange = true;
            cbAIProvider.SelectedIndex = IsOllama ? 1 : 0;
            _suppressProviderChange = false;
            UpdateProviderDisplay();
            RefreshHistoryList();
            RenderAllMessages();
        }

        private async void btnNewChat_Click(object sender, RoutedEventArgs e)
        {
            if (_isSending) return;
            await StartNewSessionAsync();
        }

        private async Task DeleteSessionAsync(AIChatSessionDTO session)
        {
            if (_isSending) return;
            if (!CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc muốn xóa cuộc trò chuyện '{session.Title}' không?",
                    "Xóa lịch sử chat", "Xóa", Window.GetWindow(this))) return;
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (!await Task.Run(() => _chatHistoryBUS.DeleteSession(userId, session.Id))) return;
            _sessions.Remove(session);
            if (_currentSession.Id == session.Id)
            {
                if (_sessions.Count > 0) await SwitchSessionAsync(_sessions[^1]);
                else await StartNewSessionAsync();
            }
            else RefreshHistoryList();
        }

        #endregion

        #region Render Messages

        private void RenderAllMessages()
        {
            panelChatMessages.Children.Clear();
            foreach (var msg in _currentSession.Messages)
            {
                AppendMessageToUI(msg);
            }
            ScrollChatToEnd();
        }

        private void AppendMessageToUI(ChatMessageDTO msg)
        {
            if (msg.IsUser)
            {
                // Tin nhắn người dùng
                var userContainer = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(64, 0, 0, 22)
                };

                // User Header
                var userHeader = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 0, 4, 6)
                };

                userHeader.Children.Add(new TextBlock
                {
                    Text = "Bạn",
                    FontSize = 12.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = (Brush)FindResource("PrimaryAccentBrush")
                });

                userHeader.Children.Add(new TextBlock
                {
                    Text = " · " + msg.FormattedTime,
                    FontSize = 11.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = (Brush)FindResource("TextSecondaryBrush")
                });

                userContainer.Children.Add(userHeader);

                // Bubble
                var bubble = new Border
                {
                    Background = (Brush)FindResource("PrimaryGradient"),
                    CornerRadius = new CornerRadius(18, 18, 4, 18),
                    Padding = new Thickness(18, 13, 18, 13),
                    MaxWidth = 720,
                    Effect = new DropShadowEffect
                    {
                        BlurRadius = 14,
                        ShadowDepth = 2,
                        Opacity = 0.16,
                        Color = (Color)ColorConverter.ConvertFromString("#E8472A")
                    }
                };

                var txtContent = new TextBlock
                {
                    Text = msg.Content,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = Brushes.White,
                    FontSize = 14,
                    FontWeight = FontWeights.Medium,
                    LineHeight = 22
                };
                bubble.Child = txtContent;

                userContainer.Children.Add(bubble);
                panelChatMessages.Children.Add(userContainer);
            }
            else
            {
                // Tin nhắn phản hồi từ AI hoặc thông báo lỗi
                var aiGrid = new Grid
                {
                    Margin = new Thickness(0, 0, 24, 26)
                };
                aiGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                aiGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                // Avatar Icon with gradient & soft shadow
                var avatarBorder = new Border
                {
                    Width = 38,
                    Height = 38,
                    CornerRadius = new CornerRadius(19),
                    Background = msg.IsError
                        ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F43F5E"))
                        : (Brush)FindResource("PrimaryGradient"),
                    Margin = new Thickness(0, 0, 14, 0),
                    VerticalAlignment = VerticalAlignment.Top,
                    Effect = new DropShadowEffect
                    {
                        BlurRadius = 10,
                        ShadowDepth = 2,
                        Opacity = 0.14,
                        Color = msg.IsError
                            ? (Color)ColorConverter.ConvertFromString("#F43F5E")
                            : (Color)ColorConverter.ConvertFromString("#E8472A")
                    }
                };

                var icon = new LucideIcon
                {
                    Kind = msg.IsError ? "CircleAlert" : "Bot",
                    Size = 19,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                avatarBorder.Child = icon;
                Grid.SetColumn(avatarBorder, 0);
                aiGrid.Children.Add(avatarBorder);

                // Content Panel
                var contentPanel = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    MaxWidth = 880
                };

                // AI Header (Name, Badge, Time)
                var aiHeader = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(2, 0, 0, 6)
                };

                aiHeader.Children.Add(new TextBlock
                {
                    Text = "Finova AI",
                    FontSize = 13.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = (Brush)FindResource("TextPrimaryBrush")
                });

                var roleBadge = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED")),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD5CC")),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(7, 2, 7, 2),
                    Margin = new Thickness(8, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                roleBadge.Child = new TextBlock
                {
                    Text = "Trợ lý tài chính",
                    FontSize = 10.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = (Brush)FindResource("PrimaryAccentBrush")
                };
                aiHeader.Children.Add(roleBadge);

                aiHeader.Children.Add(new TextBlock
                {
                    Text = "· " + msg.FormattedTime,
                    FontSize = 11.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = (Brush)FindResource("TextSecondaryBrush"),
                    VerticalAlignment = VerticalAlignment.Center
                });

                contentPanel.Children.Add(aiHeader);

                // Bubble Card
                var bubble = new Border
                {
                    Background = msg.IsError
                        ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF5F5"))
                        : Brushes.White,
                    BorderBrush = msg.IsError
                        ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FECDD3"))
                        : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(4, 18, 18, 18),
                    Padding = new Thickness(22, 18, 22, 18),
                    Effect = new DropShadowEffect
                    {
                        BlurRadius = 18,
                        ShadowDepth = 2,
                        Opacity = 0.05,
                        Color = Colors.Black
                    }
                };

                var bubbleStack = new StackPanel();

                // Chỉ lời chào đầu tiên mới dùng visual AI để giữ các câu trả lời sau gọn và dễ đọc.
                bool isWelcomeMessage = !msg.IsError &&
                    _currentSession.Messages.Count > 0 &&
                    ReferenceEquals(_currentSession.Messages[0], msg);
                if (isWelcomeMessage)
                {
                    bubbleStack.Children.Add(new Image
                    {
                        Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Illustrations/finova-ai-orb.png", UriKind.Absolute)),
                        Width = 210,
                        Height = 142,
                        Stretch = Stretch.Uniform,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Margin = new Thickness(0, -10, 0, 10),
                        IsHitTestVisible = false
                    });
                }

                // Render Markdown trực quan (hỗ trợ bảng, callout, công thức, đề mục)
                var visualContent = RichMarkdownRenderer.RenderMarkdownToVisual(msg.Content, msg.IsError, scrollWideTables: IsOllama);
                bubbleStack.Children.Add(visualContent);

                // Footer thao tác (Nút sao chép / Nút thử lại)
                if (!msg.IsError)
                {
                    var footerPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Margin = new Thickness(0, 14, 0, 0),
                        HorizontalAlignment = HorizontalAlignment.Right
                    };

                    var btnCopy = new Button
                    {
                        Cursor = Cursors.Hand,
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(8, 4, 8, 4)
                    };

                    var copyStack = new StackPanel { Orientation = Orientation.Horizontal };
                    var copyIcon = new LucideIcon
                    {
                        Kind = "Copy",
                        Size = 13,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8")),
                        Margin = new Thickness(0, 0, 5, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    var copyText = new TextBlock
                    {
                        Text = "Sao chép câu trả lời",
                        FontSize = 11.5,
                        FontWeight = FontWeights.Medium,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B")),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    copyStack.Children.Add(copyIcon);
                    copyStack.Children.Add(copyText);
                    btnCopy.Content = copyStack;

                    btnCopy.Click += (s, e) =>
                    {
                        try
                        {
                            Clipboard.SetText(msg.Content);
                            copyText.Text = "Đã sao chép ✓";
                            copyIcon.Kind = "Check";
                            copyIcon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
                            copyText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
                        }
                        catch { }
                    };

                    footerPanel.Children.Add(btnCopy);
                    bubbleStack.Children.Add(footerPanel);
                }
                else
                {
                    var btnRetry = new Button
                    {
                        Content = "Thử lại tin nhắn gần nhất",
                        Cursor = Cursors.Hand,
                        Margin = new Thickness(0, 12, 0, 0),
                        Padding = new Thickness(14, 7, 14, 7),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE4E6")),
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E11D48")),
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDA4AF")),
                        BorderThickness = new Thickness(1),
                        FontSize = 12,
                        FontWeight = FontWeights.Bold,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    btnRetry.Click += async (s, e) =>
                    {
                        var lastUserMsg = _currentSession.Messages.LastOrDefault(m => m.IsUser);
                        if (lastUserMsg != null && !_isSending)
                        {
                            await SendChatRequestAsync(lastUserMsg.Content, isRetry: true);
                        }
                    };

                    bubbleStack.Children.Add(btnRetry);
                }

                bubble.Child = bubbleStack;
                contentPanel.Children.Add(bubble);

                Grid.SetColumn(contentPanel, 1);
                aiGrid.Children.Add(contentPanel);

                panelChatMessages.Children.Add(aiGrid);
            }
        }

        private void ScrollChatToEnd()
        {
            Dispatcher.InvokeAsync(() =>
            {
                scrollViewerChat.ScrollToEnd();
            });
        }

        #endregion

        #region Send Message & API Handling

        private async void btnSendMessage_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserSendMessageAsync();
        }

        private async void txtMessageInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                {
                    // Shift + Enter -> xuống dòng (cho phép xử lý bình thường)
                    return;
                }

                // Enter thuần túy -> gửi tin nhắn
                e.Handled = true;
                await ProcessUserSendMessageAsync();
            }
        }

        private async Task ProcessUserSendMessageAsync()
        {
            if (_isSending) return;

            string messageText = txtMessageInput.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(messageText))
            {
                return;
            }

            txtMessageInput.Clear();
            await SendChatRequestAsync(messageText, isRetry: false);
        }

        private async Task SendChatRequestAsync(string messageText, bool isRetry)
        {
            if (_isSending) return;
            _isSending = true;
            btnSendMessage.IsEnabled = false;
            cbAIProvider.IsEnabled = false;
            using var cancellation = new CancellationTokenSource();
            _activeRequest = cancellation;

            try
            {
                if (isRetry)
                {
                    var messages = _currentSession.Messages;
                    int lastUserIndex = messages.FindLastIndex(message => message.IsUser);
                    for (int index = messages.Count - 1; index > lastUserIndex; index--)
                    {
                        if (messages[index].IsError)
                            messages.RemoveAt(index);
                    }
                    RenderAllMessages();
                }

                // Nếu không phải thử lại, thêm tin nhắn người dùng vào danh sách
                if (!isRetry)
                {
                    var userMsg = new ChatMessageDTO("user", messageText);
                    _currentSession.Messages.Add(userMsg);
                    AppendMessageToUI(userMsg);
                    int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                    if (!await Task.Run(() => _chatHistoryBUS.AddMessage(userId, _currentSession.Id, userMsg)))
                        throw new InvalidOperationException("Không thể lưu câu hỏi vào lịch sử chat.");

                    // Cập nhật tiêu đề phiên hội thoại nếu đây là câu hỏi đầu tiên
                    if (_currentSession.Title == "Cuộc trò chuyện mới")
                    {
                        string shortTitle = messageText.Length > 28
                            ? messageText.Substring(0, 28) + "..."
                            : messageText;
                        _currentSession.Title = shortTitle;
                        await Task.Run(() => _chatHistoryBUS.UpdateTitle(userId, _currentSession.Id, shortTitle));
                        RefreshHistoryList();
                    }
                }

                ScrollChatToEnd();
                panelLoadingIndicator.Visibility = Visibility.Visible;

                // Gọi Groq AI API thông qua service nghiệp vụ
                var contextMessages = _currentSession.Messages
                    .Where(message => !message.IsError)
                    .TakeLast(50)
                    .ToList();
                var result = IsOllama
                    ? await _ollamaSettings.SendMessageAsync(contextMessages, cancellation.Token)
                    : await _groqService.SendMessageAsync(contextMessages, cancellationToken: cancellation.Token);
                if (cancellation.IsCancellationRequested)
                    return;

                panelLoadingIndicator.Visibility = Visibility.Collapsed;

                if (result.Success)
                {
                    int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                    int capturedDrafts = AIReviewDraftStore.CaptureFromAssistantResponse(
                        userId, IsOllama ? "OLLAMA" : "GPT", result.Content);
                    string assistantContent = capturedDrafts > 0
                        ? AIReviewDraftStore.RemoveEmbeddedPayload(result.Content) + $"\n\n> Đã đưa **{capturedDrafts} bản nháp** vào Trung tâm duyệt AI. Chưa có dữ liệu nào được tự động lưu."
                        : result.Content;
                    var aiMsg = new ChatMessageDTO("assistant", assistantContent);
                    if (!await Task.Run(() => _chatHistoryBUS.AddMessage(userId, _currentSession.Id, aiMsg)))
                        throw new InvalidOperationException("AI đã trả lời nhưng không thể lưu vào lịch sử chat.");
                    _currentSession.Messages.Add(aiMsg);
                    AppendMessageToUI(aiMsg);
                    _currentSession.UpdatedAt = DateTime.Now;
                    _sessions.Remove(_currentSession);
                    _sessions.Add(_currentSession);
                    RefreshHistoryList();
                }
                else
                {
                    var errorMsg = new ChatMessageDTO(
                        "assistant",
                        result.ErrorMessage ?? "Đã xảy ra lỗi không thể kết nối đến Finova AI.",
                        isError: true);
                    _currentSession.Messages.Add(errorMsg);
                    AppendMessageToUI(errorMsg);
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                panelLoadingIndicator.Visibility = Visibility.Collapsed;
                var unexpectedErrorMsg = new ChatMessageDTO(
                    "assistant",
                    $"Đã xảy ra lỗi xử lý: {ex.Message}",
                    isError: true);
                _currentSession.Messages.Add(unexpectedErrorMsg);
                AppendMessageToUI(unexpectedErrorMsg);
            }
            finally
            {
                _isSending = false;
                _activeRequest = null;
                panelLoadingIndicator.Visibility = Visibility.Collapsed;
                btnSendMessage.IsEnabled = true;
                cbAIProvider.IsEnabled = true;
                txtMessageInput.Focus();
                ScrollChatToEnd();
            }
        }

        private async void SuggestionPill_Click(object sender, RoutedEventArgs e)
        {
            if (_isSending) return;

            if (sender is Button btn)
            {
                string? suggestionText = btn.Tag as string;
                if (string.IsNullOrWhiteSpace(suggestionText) && btn.Content is TextBlock tb)
                {
                    suggestionText = tb.Text;
                }

                if (!string.IsNullOrWhiteSpace(suggestionText))
                {
                    txtMessageInput.Clear();
                    await SendChatRequestAsync(suggestionText.Trim(), isRetry: false);
                }
            }
        }

        private void txtMessageInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtPlaceholder.Visibility = string.IsNullOrEmpty(txtMessageInput.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        #endregion
    }
}
