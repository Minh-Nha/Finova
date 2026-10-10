using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DTO;

namespace BUS.Services
{
    public interface IGroqAIService
    {
        /// <summary>
        /// Gửi hội thoại đến Groq API và nhận phản hồi từ model openai/gpt-oss-120b
        /// </summary>
        Task<GroqChatResult> SendMessageAsync(
            IEnumerable<ChatMessageDTO> conversationHistory,
            string? customSystemPrompt = null,
            CancellationToken cancellationToken = default);
    }
}
