using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BUS.Services.AI;
using DTO;

namespace BUS.Services;

public class OllamaChatService
{
    private const int MaxToolCalls = 10;

    private static readonly JsonElement ToolSchema = JsonSerializer.SerializeToElement(AIToolDefinitions.GetGroqToolsSchema());
    private static readonly HashSet<string> ToolNames = ToolSchema.EnumerateArray()
        .Select(tool => tool.GetProperty("function").GetProperty("name").GetString()!)
        .ToHashSet(StringComparer.Ordinal);

    private static readonly HttpClient HttpClient = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    })
    {
        Timeout = Timeout.InfiniteTimeSpan
    };

    public static Uri? GetChatEndpoint(string gatewayUrl)
    {
        if (!Uri.TryCreate(gatewayUrl.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)) ||
            uri.UserInfo.Length > 0 || uri.Query.Length > 0 || uri.Fragment.Length > 0)
        {
            return null;
        }

        string path = uri.AbsolutePath.TrimEnd('/');
        if (!path.EndsWith("/chat/completions", StringComparison.Ordinal))
        {
            if (!path.EndsWith("/v1", StringComparison.Ordinal))
                path += "/v1";
            path += "/chat/completions";
        }

        return new UriBuilder(uri) { Path = path }.Uri;
    }

    public static bool IsValidApiKey(string apiKey)
    {
        return apiKey.Length > 0 && apiKey.All(character => character is >= '!' and <= '~');
    }

    public async Task<GroqChatResult> SendMessageAsync(
        Uri endpoint, string apiKey, string model,
        IEnumerable<ChatMessageDTO> conversation, int userId, CancellationToken cancellationToken)
    {
        if (!IsCurrentUser(userId))
            return GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded");

        var context = new AIFinancialContextService();
        string today = DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm (zzz)", CultureInfo.GetCultureInfo("vi-VN"));
        string currentDate = $"Ngày giờ hiện tại: {today}.";
        string systemPrompt = FinancialAISystemPrompt.BuildSystemPrompt(context.CurrentUserName, currentDate);
        var messages = conversation
            .Where(message => !message.IsError && !string.IsNullOrWhiteSpace(message.Content) &&
                              (message.IsUser || message.IsAssistant))
            .Select(message => (object)new { role = message.IsUser ? "user" : "assistant", content = message.Content })
            .ToList();
        string originalUserRequest = conversation.LastOrDefault(message => message.IsUser)?.Content ?? string.Empty;

        try
        {
            messages.Insert(0, new
            {
                role = "system",
                content = $$"""
                    Bạn chọn công cụ tài chính cho Finova. {{currentDate}}
                    Chọn công cụ Finova cần thiết để trả lời câu hỏi cuối. Trả về duy nhất một đối tượng JSON:
                    {"calls":[{"name":"get_financial_summary","arguments":{} }]}
                    Điền tham số từ hội thoại. Với câu hỏi về dữ liệu cá nhân, luôn chọn công cụ phù hợp.
                    Gọi nhiều công cụ nếu cần tra cứu nhiều loại dữ liệu hoặc nhiều kỳ.
                    Với câu hỏi không cần dữ liệu hay tính toán của Finova, trả về {"calls":[]}.
                    Dùng tối đa {{MaxToolCalls}} công cụ, lấy tên và tham số từ danh sách sau:
                    {{ToolSchema.GetRawText()}}
                    """
            });
            var calls = new List<(string Name, JsonElement Arguments)>();
            bool planningFailed = false;
            try
            {
                var plan = await RequestTextAsync(endpoint, apiKey, model, messages, cancellationToken);
                if (!plan.ReachedLengthLimit)
                    calls = ParseToolCalls(plan.Text);
            }
            catch (JsonException)
            {
                planningFailed = true;
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (!IsCurrentUser(userId))
                return GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded");

            // Execute synchronously on the caller's UI context so the active Finova session cannot
            // change during a database call. See the await of the planning request above.
            var results = new List<object>();
            foreach (var call in calls)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string json = context.ExecuteTool(call.Name, call.Arguments.GetRawText());
                results.Add(new { name = call.Name, arguments = call.Arguments, result = JsonSerializer.Deserialize<JsonElement>(json) });
            }

            string answerContext = planningFailed || results.Count == 0
                ? "Chưa tra cứu dữ liệu tài chính cá nhân. Nếu câu hỏi cần số liệu trong tài khoản, hãy nói chưa xác minh được. " +
                  "Với câu hỏi tư vấn, dùng dữ kiện người dùng cung cấp và ghi rõ giả định. " +
                  "Trong câu hỏi về địa điểm, 'SG' và 'Sài Gòn' chỉ TP.HCM.\n\n" +
                  VietnamLivingCostData.GetDatasetSummaryForAI()
                : "Chỉ sử dụng JSON sau làm dữ liệu tra cứu. " +
                  "Nếu kết quả thiếu hoặc báo lỗi, hãy nói rõ và không tự suy đoán số liệu.\n" +
                  JsonSerializer.Serialize(results);

            messages[0] = new
            {
                role = "system",
                content = systemPrompt + "\n\nTrả lời đầy đủ câu hỏi cuối. Mặc định dùng đoạn văn ngắn và bullet; không tạo bảng hoặc HTML nếu người dùng không yêu cầu. " + answerContext
            };
            var part = await RequestTextAsync(endpoint, apiKey, model, messages, cancellationToken).ConfigureAwait(false);
            var answer = new StringBuilder(part.Text);
            var receivedParts = new HashSet<string>(StringComparer.Ordinal) { part.Text.Trim() };
            while (part.ReachedLengthLimit && IsCurrentUser(userId))
            {
                string answerTail = answer.Length <= 12000
                    ? answer.ToString()
                    : answer.ToString(answer.Length - 12000, 12000);
                var continuationMessages = new List<object>
                {
                    messages[0],
                    new { role = "user", content = "Câu hỏi ban đầu: " + originalUserRequest },
                    new { role = "assistant", content = answerTail },
                    new
                    {
                        role = "user",
                        content = "Tiếp tục chính xác từ chỗ bị ngắt. Chỉ viết phần còn thiếu, không lặp lại nội dung đã có."
                    }
                };

                try
                {
                    part = await RequestTextAsync(endpoint, apiKey, model, continuationMessages, cancellationToken).ConfigureAwait(false);
                    string nextText = part.Text.Trim();
                    if (nextText.Length == 0 || !receivedParts.Add(nextText))
                    {
                        answer.Append("\n\n> Model đã lặp lại nội dung nên Finova dừng nối tiếp để tránh vòng lặp.");
                        break;
                    }
                    answer.Append("\n");
                    answer.Append(part.Text);
                }
                catch (Exception ex) when (!cancellationToken.IsCancellationRequested &&
                    ex is HttpRequestException or JsonException or OperationCanceledException)
                {
                    answer.Append("\n\n> Gateway không trả được phần nối tiếp hợp lệ. Nội dung đã nhận vẫn được giữ lại; bạn có thể gửi **Tiếp tục** để thử lại.");
                    break;
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
            return IsCurrentUser(userId)
                ? GroqChatResult.Ok(answer.ToString())
                : GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return GroqChatResult.Fail("Hết thời gian chờ phản hồi từ gateway Ollama.", "Timeout");
        }
        catch (HttpRequestException ex)
        {
            return ex.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    GroqChatResult.Fail("Gateway từ chối truy cập. Hãy kiểm tra API key và quyền sử dụng.", "AuthError"),
                null => GroqChatResult.Fail("Không kết nối được tới gateway Ollama.", "NetworkError"),
                _ => GroqChatResult.Fail($"Gateway trả về lỗi HTTP {(int)ex.StatusCode.Value}. Hãy kiểm tra URL và model.", "ApiError")
            };
        }
        catch (JsonException)
        {
            return GroqChatResult.Fail("Gateway Ollama không trả về câu trả lời văn bản hợp lệ. Hãy thử lại.", "InvalidResponse");
        }
    }

    public async Task<GroqChatResult> SendStructuredMessageAsync(
        Uri endpoint, string apiKey, string model, string systemPrompt, string userMessage,
        int userId, CancellationToken cancellationToken)
    {
        if (!IsCurrentUser(userId))
            return GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded");

        try
        {
            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userMessage }
            };
            var result = await RequestTextAsync(endpoint, apiKey, model, messages, cancellationToken)
                .ConfigureAwait(false);
            return IsCurrentUser(userId)
                ? GroqChatResult.Ok(result.Text)
                : GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return GroqChatResult.Fail("Hết thời gian chờ phản hồi từ gateway Ollama.", "Timeout");
        }
        catch (HttpRequestException)
        {
            return GroqChatResult.Fail("Không kết nối được tới gateway Ollama.", "NetworkError");
        }
        catch (JsonException)
        {
            return GroqChatResult.Fail("Gateway Ollama không trả về dữ liệu hợp lệ.", "InvalidResponse");
        }
    }

    private static bool IsCurrentUser(int userId) => userId > 0 && UserSession.CurrentUser?.MaNguoiDung == userId;

    private static List<(string Name, JsonElement Arguments)> ParseToolCalls(string plan)
    {
        plan = Regex.Replace(plan, @"\A\s*(?:<think>.*?</think>\s*)+", "",
            RegexOptions.Singleline | RegexOptions.IgnoreCase).Trim();
        var fencedPlan = Regex.Match(plan, @"(?im)^\s*```(?:json)?[ \t]*\r?\n([\s\S]*?)^\s*```[ \t]*\r?$");
        if (fencedPlan.Success)
        {
            plan = fencedPlan.Groups[1].Value.Trim();
        }

        using var document = JsonDocument.Parse(plan);
        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.TryGetProperty("calls", out var calls) ||
            calls.ValueKind != JsonValueKind.Array || calls.GetArrayLength() > MaxToolCalls)
            throw new JsonException();

        var parsed = new List<(string Name, JsonElement Arguments)>();
        foreach (var call in calls.EnumerateArray())
        {
            if (call.ValueKind != JsonValueKind.Object ||
                !call.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.String ||
                name.GetString() is not { } toolName || !ToolNames.Contains(toolName) ||
                !call.TryGetProperty("arguments", out var arguments) || arguments.ValueKind != JsonValueKind.Object)
                throw new JsonException();

            parsed.Add((toolName, arguments.Clone()));
        }

        return parsed;
    }

    private static async Task<(string Text, bool ReachedLengthLimit)> RequestTextAsync(
        Uri endpoint, string apiKey, string model, List<object> messages, CancellationToken cancellationToken)
    {
        var payload = new Dictionary<string, object>
        {
            ["model"] = model,
            ["messages"] = messages,
            ["stream"] = false
        };
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var response = await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException("Ollama gateway returned an HTTP error.", null, response.StatusCode);
        }

        using var body = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        if (body.RootElement.ValueKind == JsonValueKind.Object &&
            body.RootElement.TryGetProperty("choices", out var choices) &&
            choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0 &&
            choices[0] is { ValueKind: JsonValueKind.Object } choice &&
            choice.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.Object &&
            message.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.String &&
            content.GetString() is { } text && !string.IsNullOrWhiteSpace(text))
        {
            bool reachedLengthLimit = choice.TryGetProperty("finish_reason", out var reason) &&
                reason.ValueKind == JsonValueKind.String && reason.GetString() == "length";
            return (text, reachedLengthLimit);
        }

        throw new JsonException("The Ollama gateway response did not contain a chat message.");
    }
}
