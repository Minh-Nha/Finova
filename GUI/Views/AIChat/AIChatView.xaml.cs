using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using BUS.Services;
using DTO;
using GUI.Controls;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class AIChatView : UserControl
    {
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings? _ollamaSettings;
        private CancellationTokenSource? _ollamaRequest;
        private readonly List<AIChatSessionDTO> _sessions = new List<AIChatSessionDTO>();
        private AIChatSessionDTO _currentSession = new AIChatSessionDTO();
        private bool _isSending = false;

        public AIChatView() : this(null)
        {
        }

        internal AIChatView(OllamaGatewaySettings? ollamaSettings)
        {
            _ollamaSettings = ollamaSettings;
            InitializeComponent();
            Loaded += AIChatView_Loaded;
            if (_ollamaSettings != null)
            {
                ProviderName.Text = "Finova AI (Ollama)";
                ProviderModel.Text = _ollamaSettings.DisplayModel;
                GatewaySettingsButton.Visibility = Visibility.Visible;
                Unloaded += (_, _) => _ollamaRequest?.Cancel();
            }
        }

        private void GatewaySettings_Click(object sender, RoutedEventArgs e)
        {
            if (_ollamaSettings?.Edit(Window.GetWindow(this)) == true)
                ProviderModel.Text = _ollamaSettings.DisplayModel;
        }

        private void AIChatView_Loaded(object sender, RoutedEventArgs e)
        {
            if (_sessions.Count == 0)
            {
                StartNewSession();
            }
        }

        #region Session & History Management

        private void StartNewSession()
        {
            string? userName = UserSession.CurrentUser?.HoTen;
            if (string.IsNullOrWhiteSpace(userName))
                userName = "bạn";

            _currentSession = new AIChatSessionDTO
            {
                Title = "Cuộc trò chuyện mới"
            };

            // Tin nhắn chào mừng ban đầu
            var welcomeMessage = new ChatMessageDTO(
                "assistant",
                $"Xin chào **{userName}**! Tôi là **Finova AI Assistant** - Trợ lý tài chính cá nhân thông minh của bạn (vận hành bởi {(_ollamaSettings == null ? "Groq" : "Ollama")}).\n\n" +
                "Tôi có thể hỗ trợ bạn trực tiếp:\n" +
                "- **Phân tích tài chính:** Thu nhập, chi tiêu, số dư và tỷ lệ tiết kiệm tháng này.\n" +
                "- **Kiểm soát ngân sách:** Cảnh báo nguy cơ chi tiêu chạm trần hoặc vượt hạn mức.\n" +
                "- **Mục tiêu & Tiết kiệm:** Tính thời gian hoàn thành mục tiêu, lập kế hoạch tích lũy 50/30/20.\n" +
                "- **Chuẩn mức sống:** Ước tính mức thu nhập đủ sống tại TP.HCM, Hà Nội và các tỉnh thành.\n\n" +
                "> *Bạn có thể chọn nhanh một câu hỏi gợi ý bên dưới hoặc nhập câu hỏi trực tiếp để bắt đầu!*");

            _currentSession.Messages.Add(welcomeMessage);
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
                btn.Content = sp;

                btn.Click += (s, e) =>
                {
                    if (btn.Tag is AIChatSessionDTO targetSession && targetSession.Id != _currentSession.Id)
                    {
                        SwitchSession(targetSession);
                    }
                };

                panelHistoryList.Children.Add(btn);
            }
        }

        private void SwitchSession(AIChatSessionDTO session)
        {
            if (_ollamaSettings != null && _isSending)
                return;

            _currentSession = session;
            RefreshHistoryList();
            RenderAllMessages();
        }

        private void btnNewChat_Click(object sender, RoutedEventArgs e)
        {
            if (_isSending) return;
            StartNewSession();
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

                // Render Markdown trực quan (hỗ trợ bảng, callout, công thức, đề mục)
                var visualContent = RichMarkdownRenderer.RenderMarkdownToVisual(msg.Content, msg.IsError, scrollWideTables: _ollamaSettings != null);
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
            using var cancellation = _ollamaSettings != null ? new CancellationTokenSource() : null;
            _ollamaRequest = cancellation;
            GatewaySettingsButton.IsEnabled = false;

            try
            {
                if (isRetry && _ollamaSettings != null)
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

                    // Cập nhật tiêu đề phiên hội thoại nếu đây là câu hỏi đầu tiên
                    if (_currentSession.Title == "Cuộc trò chuyện mới")
                    {
                        string shortTitle = messageText.Length > 28
                            ? messageText.Substring(0, 28) + "..."
                            : messageText;
                        _currentSession.Title = shortTitle;
                        RefreshHistoryList();
                    }
                }

                ScrollChatToEnd();
                panelLoadingIndicator.Visibility = Visibility.Visible;

                // Gọi Groq AI API thông qua service nghiệp vụ
                var result = _ollamaSettings == null
                    ? await _groqService.SendMessageAsync(_currentSession.Messages)
                    : await _ollamaSettings.SendMessageAsync(_currentSession.Messages, cancellation!.Token);
                if (cancellation?.IsCancellationRequested == true)
                    return;

                panelLoadingIndicator.Visibility = Visibility.Collapsed;

                if (result.Success)
                {
                    var aiMsg = new ChatMessageDTO("assistant", result.Content);
                    _currentSession.Messages.Add(aiMsg);
                    AppendMessageToUI(aiMsg);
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
            catch (OperationCanceledException) when (cancellation?.IsCancellationRequested == true)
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
                _ollamaRequest = null;
                panelLoadingIndicator.Visibility = Visibility.Collapsed;
                GatewaySettingsButton.IsEnabled = true;
                btnSendMessage.IsEnabled = true;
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
