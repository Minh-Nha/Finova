using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using BUS.Services.AI;
using DTO;

namespace BUS.Services
{
    public class GroqAIService : IGroqAIService
    {
        private const string GroqEndpoint = "https://api.groq.com/openai/v1/chat/completions";
        private const string ModelId = "openai/gpt-oss-120b";
        private const int MaxTokens = 4096;
        private const int MaxHistoryMessages = 10;

        // Tái sử dụng HttpClient để tối ưu kết nối và tránh cạn kiệt socket
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(3)
        };

        private readonly AIFinancialContextService _contextService = new AIFinancialContextService();

        /// <summary>
        /// Đọc khóa API từ file cấu hình (appsettings.local.json, appsettings.json) hoặc biến môi trường Windows
        /// </summary>
        public static string? GetApiKey()
        {
            // 1. Ưu tiên khóa đã mã hoá trong cấu hình database của tài khoản Finova.
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId > 0)
            {
                try
                {
                    var preferences = new UserPreferencesBUS().GetPreferences(userId);
                    string? databaseKey = DecryptApiKey(preferences.GroqApiKeyEncrypted, userId);
                    if (!string.IsNullOrWhiteSpace(databaseKey)) return databaseKey;
                }
                catch
                {
                    // Tiếp tục dùng các nguồn cấu hình cũ nếu database tạm thời không truy cập được.
                }
            }

            // 2. Hỗ trợ cấu hình cũ qua biến môi trường.
            string? environmentKey = Environment.GetEnvironmentVariable("GROQ_API_KEY", EnvironmentVariableTarget.Process)
                ?? Environment.GetEnvironmentVariable("GROQ_API_KEY", EnvironmentVariableTarget.User)
                ?? Environment.GetEnvironmentVariable("GROQ_API_KEY", EnvironmentVariableTarget.Machine);
            if (!string.IsNullOrWhiteSpace(environmentKey))
                return environmentKey.Trim();

            // 3. Dùng file cấu hình làm phương án dự phòng khi phát triển.
            string? fileKey = TryReadApiKeyFromConfigFiles();
            if (!string.IsNullOrWhiteSpace(fileKey))
                return fileKey;

            return null;
        }

        /// <summary>
        /// Lưu khóa Groq cho tài khoản Windows hiện tại và áp dụng ngay cho tiến trình đang chạy.
        /// </summary>
        public static void SaveApiKey(int userId, string apiKey)
        {
            string normalizedKey = apiKey?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedKey))
                throw new ArgumentException("Khóa API Groq không được để trống.", nameof(apiKey));
            if (userId <= 0)
                throw new ArgumentException("Không xác định được tài khoản Finova.", nameof(userId));

            var preferencesBus = new UserPreferencesBUS();
            var preferences = preferencesBus.GetPreferences(userId);
            preferences.MaNguoiDung = userId;
            preferences.GroqApiKeyEncrypted = EncryptApiKey(normalizedKey, userId);
            if (!preferencesBus.SavePreferences(preferences, out string errorMessage))
                throw new InvalidOperationException(errorMessage);

            // Xóa cấu hình kiểu cũ để key của tài khoản này không bị dùng nhầm cho tài khoản khác.
            Environment.SetEnvironmentVariable("GROQ_API_KEY", null, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable("GROQ_API_KEY", null, EnvironmentVariableTarget.Process);
        }

        private static string EncryptApiKey(string apiKey, int userId)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("Mã hoá Groq API key chỉ được hỗ trợ trên Windows.");

            byte[] plainBytes = Encoding.UTF8.GetBytes(apiKey);
            byte[] entropy = Encoding.UTF8.GetBytes($"Finova.Groq.{userId}");
            byte[] encryptedBytes = ProtectedData.Protect(plainBytes, entropy, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encryptedBytes);
        }

        private static string? DecryptApiKey(string? encryptedApiKey, int userId)
        {
            if (string.IsNullOrWhiteSpace(encryptedApiKey)) return null;
            if (!OperatingSystem.IsWindows()) return null;
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedApiKey);
                byte[] entropy = Encoding.UTF8.GetBytes($"Finova.Groq.{userId}");
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch
            {
                return null;
            }
        }

        private static string? TryReadApiKeyFromConfigFiles()
        {
            string[] fileNames = new[] { "appsettings.local.json", "appsettings.json" };
            var searchDirs = new List<string>
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            try
            {
                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                for (int i = 0; i < 4 && dir != null; i++)
                {
                    searchDirs.Add(dir.FullName);
                    string guiDir = Path.Combine(dir.FullName, "GUI");
                    if (Directory.Exists(guiDir)) searchDirs.Add(guiDir);
                    dir = dir.Parent;
                }
            }
            catch { }

            foreach (var baseDir in searchDirs.Distinct())
            {
                foreach (var fileName in fileNames)
                {
                    string filePath = Path.Combine(baseDir, fileName);
                    if (File.Exists(filePath))
                    {
                        try
                        {
                            string json = File.ReadAllText(filePath);
                            using var doc = JsonDocument.Parse(json);
                            var root = doc.RootElement;

                            if (root.TryGetProperty("Groq", out var groqObj) &&
                                groqObj.TryGetProperty("ApiKey", out var keyProp))
                            {
                                string? k = keyProp.GetString();
                                if (!string.IsNullOrWhiteSpace(k)) return k.Trim();
                            }

                            if (root.TryGetProperty("GROQ_API_KEY", out var directKey) && directKey.ValueKind == JsonValueKind.String)
                            {
                                string? k = directKey.GetString();
                                if (!string.IsNullOrWhiteSpace(k)) return k.Trim();
                            }

                            if (root.TryGetProperty("ApiKey", out var simpleKey) && simpleKey.ValueKind == JsonValueKind.String)
                            {
                                string? k = simpleKey.GetString();
                                if (!string.IsNullOrWhiteSpace(k)) return k.Trim();
                            }
                        }
                        catch { }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Gửi hội thoại đến Groq API và nhận câu trả lời từ model openai/gpt-oss-120b
        /// Hỗ trợ OpenAI-compatible Function Calling (Tools) tự động truy vấn dữ liệu tài chính từ C# BUS/DAL
        /// </summary>
        public async Task<GroqChatResult> SendMessageAsync(
            IEnumerable<ChatMessageDTO> conversationHistory,
            string? customSystemPrompt = null,
            CancellationToken cancellationToken = default)
        {
            // 1. Kiểm tra API Key
            string? apiKey = GetApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return GroqChatResult.Fail(
                    "Chưa tìm thấy Groq API Key trên hệ thống.\n\n" +
                    "Vào Cài đặt → Tuỳ chọn ứng dụng → Groq AI, nhập key rồi chọn Lưu tất cả thay đổi.",
                    "MissingApiKey");
            }

            // 2. Chuẩn bị prompt với dữ liệu tài chính hiện tại
            string currentSnapshot = _contextService.BuildFinancialContextSnapshot();
            string effectiveSystemPrompt = customSystemPrompt ??
                FinancialAISystemPrompt.BuildSystemPrompt(_contextService.CurrentUserName, currentSnapshot);

            var messagesPayload = new List<object>
            {
                new { role = "system", content = effectiveSystemPrompt }
            };

            // Lấy tối đa N tin nhắn gần nhất để tối ưu token
            var recentMessages = conversationHistory
                .Where(m => !m.IsError && !string.IsNullOrWhiteSpace(m.Content) && !m.IsSystem)
                .TakeLast(MaxHistoryMessages)
                .ToList();

            foreach (var msg in recentMessages)
            {
                messagesPayload.Add(new
                {
                    role = msg.Role.ToLowerInvariant(),
                    content = msg.Content.Trim()
                });
            }

            // 3. Thực hiện gọi Groq API kèm Tools (Function Calling)
            try
            {
                var requestBody = new Dictionary<string, object>
                {
                    { "model", ModelId },
                    { "messages", messagesPayload },
                    { "tools", AIToolDefinitions.GetGroqToolsSchema() },
                    { "tool_choice", "auto" },
                    { "max_tokens", MaxTokens },
                    { "temperature", 0.6 },
                    { "stream", false }
                };

                var initialResult = await ExecuteGroqRequestAsync(requestBody, apiKey, cancellationToken).ConfigureAwait(false);
                if (!initialResult.IsSuccess)
                {
                    return initialResult.Result!;
                }

                using var doc = JsonDocument.Parse(initialResult.ResponseBody!);
                var root = doc.RootElement;
                if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
                {
                    return GroqChatResult.Fail("API trả về phản hồi rỗng hoặc định dạng không đúng kỳ vọng.", "InvalidResponse");
                }

                var firstChoice = choices[0];
                var messageElem = firstChoice.GetProperty("message");

                // Kiểm tra xem model có yêu cầu gọi Tool (Function Calling) không
                if (messageElem.TryGetProperty("tool_calls", out var toolCalls) &&
                    toolCalls.ValueKind == JsonValueKind.Array &&
                    toolCalls.GetArrayLength() > 0)
                {
                    // Model muốn gọi một hoặc nhiều công cụ C# để lấy dữ liệu thực tế
                    var mutableMessages = new List<object>(messagesPayload);

                    // Thêm tin nhắn của assistant chứa tool_calls vào lịch sử
                    var rawMessageObj = JsonSerializer.Deserialize<object>(messageElem.GetRawText());
                    if (rawMessageObj != null)
                    {
                        mutableMessages.Add(rawMessageObj);
                    }

                    // Thực thi từng công cụ và thêm kết quả dạng role: tool
                    foreach (var tc in toolCalls.EnumerateArray())
                    {
                        string toolCallId = tc.GetProperty("id").GetString() ?? Guid.NewGuid().ToString();
                        var funcElem = tc.GetProperty("function");
                        string funcName = funcElem.GetProperty("name").GetString() ?? "";
                        string argsJson = funcElem.TryGetProperty("arguments", out var pArgs) ? pArgs.GetString() ?? "{}" : "{}";

                        // Thực thi nghiệp vụ C# có kiểm soát
                        string toolResultJson = _contextService.ExecuteTool(funcName, argsJson);

                        mutableMessages.Add(new
                        {
                            role = "tool",
                            tool_call_id = toolCallId,
                            name = funcName,
                            content = toolResultJson
                        });
                    }

                    // Gửi vòng 2 lên Groq để nhận câu trả lời tổng hợp cuối cùng
                    var followUpRequestBody = new Dictionary<string, object>
                    {
                        { "model", ModelId },
                        { "messages", mutableMessages },
                        { "max_tokens", MaxTokens },
                        { "temperature", 0.6 },
                        { "stream", false }
                    };

                    var followUpResult = await ExecuteGroqRequestAsync(followUpRequestBody, apiKey, cancellationToken).ConfigureAwait(false);
                    if (!followUpResult.IsSuccess)
                    {
                        return followUpResult.Result!;
                    }

                    return await CompleteTextResponseAsync(
                        mutableMessages, followUpResult.ResponseBody!, apiKey, cancellationToken).ConfigureAwait(false);
                }

                // Nếu model trả lời trực tiếp bằng text không gọi tool
                if (messageElem.TryGetProperty("content", out var contentElem) && contentElem.ValueKind == JsonValueKind.String)
                {
                    string content = contentElem.GetString() ?? "";
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        return await CompleteTextResponseAsync(
                            messagesPayload, initialResult.ResponseBody!, apiKey, cancellationToken).ConfigureAwait(false);
                    }
                }

                return GroqChatResult.Fail("API trả về phản hồi rỗng hoặc định dạng không đúng kỳ vọng.", "InvalidResponse");
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return GroqChatResult.Fail("Yêu cầu đến Groq API đã hết thời gian chờ (Timeout). Vui lòng kiểm tra đường truyền và thử lại.", "Timeout");
            }
            catch (HttpRequestException)
            {
                return GroqChatResult.Fail("Không thể kết nối đến máy chủ Groq. Vui lòng kiểm tra lại kết nối mạng Internet của bạn.", "NetworkError");
            }
            catch (Exception ex)
            {
                return GroqChatResult.Fail($"Đã xảy ra lỗi khi gửi tin nhắn: {ex.Message}", "Unknown");
            }
        }

        private async Task<GroqChatResult> CompleteTextResponseAsync(
            List<object> messages, string firstResponseBody, string apiKey, CancellationToken cancellationToken)
        {
            var answer = new StringBuilder();
            var receivedParts = new HashSet<string>(StringComparer.Ordinal);
            string responseBody = firstResponseBody;

            while (true)
            {
                using var document = JsonDocument.Parse(responseBody);
                if (!document.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
                    return GroqChatResult.Fail("Groq trả về phản hồi rỗng hoặc sai định dạng.", "InvalidResponse");

                JsonElement choice = choices[0];
                string part = choice.TryGetProperty("message", out var message) &&
                              message.TryGetProperty("content", out var content) &&
                              content.ValueKind == JsonValueKind.String
                    ? content.GetString() ?? string.Empty : string.Empty;
                if (string.IsNullOrWhiteSpace(part))
                    return answer.Length > 0
                        ? GroqChatResult.Ok(answer.ToString())
                        : GroqChatResult.Fail("Groq không trả về nội dung văn bản.", "InvalidResponse");

                string normalized = part.Trim();
                if (!receivedParts.Add(normalized))
                {
                    answer.Append("\n\n> Model đã lặp lại nội dung nên Finova dừng nối tiếp để tránh vòng lặp.");
                    return GroqChatResult.Ok(answer.ToString());
                }
                if (answer.Length > 0) answer.Append('\n');
                answer.Append(part);

                bool reachedLengthLimit = choice.TryGetProperty("finish_reason", out var reason) &&
                    reason.ValueKind == JsonValueKind.String && reason.GetString() == "length";
                if (!reachedLengthLimit) return GroqChatResult.Ok(answer.ToString());

                messages.Add(new { role = "assistant", content = part });
                messages.Add(new
                {
                    role = "user",
                    content = "Tiếp tục chính xác từ chỗ bị ngắt. Chỉ viết phần còn thiếu, không lặp lại phần đã trả lời."
                });
                var continuationBody = new Dictionary<string, object>
                {
                    { "model", ModelId },
                    { "messages", messages },
                    { "max_tokens", MaxTokens },
                    { "temperature", 0.6 },
                    { "stream", false }
                };
                var next = await ExecuteGroqRequestAsync(continuationBody, apiKey, cancellationToken).ConfigureAwait(false);
                if (!next.IsSuccess)
                {
                    answer.Append("\n\n> Groq không trả được phần nối tiếp. Nội dung đã nhận vẫn được giữ lại.");
                    return GroqChatResult.Ok(answer.ToString());
                }
                responseBody = next.ResponseBody!;
            }
        }

        private class HttpRequestExecResult
        {
            public bool IsSuccess { get; set; }
            public string? ResponseBody { get; set; }
            public GroqChatResult? Result { get; set; }
        }

        private async Task<HttpRequestExecResult> ExecuteGroqRequestAsync(
            object requestBody,
            string apiKey,
            CancellationToken cancellationToken)
        {
            string jsonContent = JsonSerializer.Serialize(requestBody);

            using var request = new HttpRequestMessage(HttpMethod.Post, GroqEndpoint)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());

            using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                string responseBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                return new HttpRequestExecResult
                {
                    IsSuccess = true,
                    ResponseBody = responseBody
                };
            }

            // Xử lý các mã lỗi cụ thể
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return new HttpRequestExecResult
                {
                    IsSuccess = false,
                    Result = GroqChatResult.Fail("Khóa API Groq (GROQ_API_KEY) không hợp lệ hoặc đã bị vô hiệu hóa. Vui lòng kiểm tra lại key tại console.groq.com.", "AuthError")
                };
            }

            if ((int)response.StatusCode == 429)
            {
                int? retryAfter = null;
                if (response.Headers.RetryAfter != null && response.Headers.RetryAfter.Delta.HasValue)
                {
                    retryAfter = (int)response.Headers.RetryAfter.Delta.Value.TotalSeconds;
                }

                string waitHint = retryAfter.HasValue ? $" Vui lòng thử lại sau khoảng {retryAfter.Value} giây." : " Vui lòng thử lại sau giây lát.";
                return new HttpRequestExecResult
                {
                    IsSuccess = false,
                    Result = GroqChatResult.Fail($"Đã vượt quá giới hạn lượt yêu cầu của Groq API (Rate Limit 429).{waitHint}", "RateLimit", retryAfter)
                };
            }

            if (response.StatusCode >= HttpStatusCode.InternalServerError)
            {
                return new HttpRequestExecResult
                {
                    IsSuccess = false,
                    Result = GroqChatResult.Fail($"Máy chủ Groq đang gặp sự cố tạm thời (Mã lỗi {(int)response.StatusCode}). Vui lòng thử lại sau giây lát.", "ServerError")
                };
            }

            string errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            string? parsedErrorMessage = ExtractErrorMessage(errorBody);

            string detail = !string.IsNullOrWhiteSpace(parsedErrorMessage)
                ? parsedErrorMessage
                : $"Mã lỗi {(int)response.StatusCode} ({response.ReasonPhrase})";

            return new HttpRequestExecResult
            {
                IsSuccess = false,
                Result = GroqChatResult.Fail($"Lỗi từ Groq API: {detail}", "ApiError")
            };
        }

        private static string? ExtractErrorMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("error", out var errorObj) &&
                    errorObj.TryGetProperty("message", out var msg))
                {
                    return msg.GetString();
                }
            }
            catch
            {
                // Bỏ qua nếu body không phải JSON
            }
            return null;
        }
    }
}
