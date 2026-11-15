using System.IO;
using System.Text.Json;
using BUS.Services;
using DTO;

namespace GUI.Views;

internal sealed class OllamaGatewaySettings
{
    private const string Model = "qwen3.5:9b";
    private static readonly Uri ChatEndpoint = new("https://pyrex.myvnc.com/v1/chat/completions");

    private readonly int _userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
    private readonly OllamaChatService _service = new();

    public string DisplayModel => Model;

    public Task<GroqChatResult> SendMessageAsync(IEnumerable<ChatMessageDTO> messages, CancellationToken cancellationToken)
    {
        if (_userId <= 0 || UserSession.CurrentUser?.MaNguoiDung != _userId)
            return Task.FromResult(GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded"));

        string apiKey;
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var file = File.OpenRead(path);
            using var config = JsonDocument.Parse(file);
            apiKey = config.RootElement.ValueKind == JsonValueKind.Object &&
                config.RootElement.TryGetProperty("Ollama", out var ollama) && ollama.ValueKind == JsonValueKind.Object &&
                ollama.TryGetProperty("ApiKey", out var key) && key.ValueKind == JsonValueKind.String
                ? key.GetString()!.Trim()
                : string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return Task.FromResult(GroqChatResult.Fail(
                "Không đọc được appsettings.json cạnh Finova. Hãy kiểm tra tệp và cú pháp JSON.", "InvalidGatewaySettings"));
        }

        if (!OllamaChatService.IsValidApiKey(apiKey))
            return Task.FromResult(GroqChatResult.Fail(
                "Hãy nhập API key vào mục Ollama.ApiKey trong appsettings.json.", "MissingGatewaySettings"));

        return _service.SendMessageAsync(ChatEndpoint, apiKey, Model, messages, _userId, cancellationToken);
    }

    public Task<GroqChatResult> SendStructuredMessageAsync(
        string systemPrompt, string userMessage, CancellationToken cancellationToken)
    {
        if (_userId <= 0 || UserSession.CurrentUser?.MaNguoiDung != _userId)
            return Task.FromResult(GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded"));

        string apiKey;
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var file = File.OpenRead(path);
            using var config = JsonDocument.Parse(file);
            apiKey = config.RootElement.ValueKind == JsonValueKind.Object &&
                config.RootElement.TryGetProperty("Ollama", out var ollama) && ollama.ValueKind == JsonValueKind.Object &&
                ollama.TryGetProperty("ApiKey", out var key) && key.ValueKind == JsonValueKind.String
                ? key.GetString()!.Trim() : string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return Task.FromResult(GroqChatResult.Fail("Không đọc được cấu hình Ollama trong appsettings.json.", "InvalidGatewaySettings"));
        }

        if (!OllamaChatService.IsValidApiKey(apiKey))
            return Task.FromResult(GroqChatResult.Fail("Hãy cấu hình Ollama.ApiKey trong appsettings.json.", "MissingGatewaySettings"));

        return _service.SendStructuredMessageAsync(
            ChatEndpoint, apiKey, Model, systemPrompt, userMessage, _userId, cancellationToken);
    }
}
