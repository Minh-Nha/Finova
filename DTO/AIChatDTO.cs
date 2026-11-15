using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace DTO
{
    /// <summary>
    /// Đại diện cho một tin nhắn trong phiên hội thoại AI
    /// </summary>
    public class ChatMessageDTO
    {
        public string Role { get; set; } = "user"; // "system", "user", "assistant"
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsError { get; set; } = false;

        public bool IsUser => string.Equals(Role, "user", StringComparison.OrdinalIgnoreCase);
        public bool IsAssistant => string.Equals(Role, "assistant", StringComparison.OrdinalIgnoreCase);
        public bool IsSystem => string.Equals(Role, "system", StringComparison.OrdinalIgnoreCase);

        public string FormattedTime => Timestamp.ToString("HH:mm");

        public ChatMessageDTO() { }

        public ChatMessageDTO(string role, string content, bool isError = false)
        {
            Role = role;
            Content = content;
            Timestamp = DateTime.Now;
            IsError = isError;
        }
    }

    /// <summary>
    /// Phiên hội thoại AI được lưu trữ trong bộ nhớ phiên làm việc
    /// </summary>
    public class AIChatSessionDTO : INotifyPropertyChanged
    {
        private string _title = "Cuộc trò chuyện mới";

        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public int MaNguoiDung { get; set; }
        public string Provider { get; set; } = "GPT";
        public string Model { get; set; } = "gpt-oss-120b";
        public string Title
        {
            get => _title;
            set
            {
                if (_title == value)
                    return;

                _title = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool MessagesLoaded { get; set; }
        public List<ChatMessageDTO> Messages { get; set; } = new List<ChatMessageDTO>();

        public string FormattedDate => CreatedAt.ToString("dd/MM/yyyy");
    }

    /// <summary>
    /// Kết quả trả về từ Groq AI Service
    /// </summary>
    public class GroqChatResult
    {
        public bool Success { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public string? ErrorType { get; set; }
        public int? RetryAfterSeconds { get; set; }

        public static GroqChatResult Ok(string content) => new GroqChatResult
        {
            Success = true,
            Content = content
        };

        public static GroqChatResult Fail(string errorMessage, string errorType, int? retryAfterSeconds = null) => new GroqChatResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ErrorType = errorType,
            RetryAfterSeconds = retryAfterSeconds
        };
    }
}
