using DAL;
using DTO;

namespace BUS;

public sealed class AIChatBUS
{
    private readonly AIChatDAL _dal = new();

    public List<AIChatSessionDTO> GetSessions(int userId) => userId > 0 ? _dal.GetSessions(userId) : new();

    public List<ChatMessageDTO> GetMessages(int userId, string sessionId) =>
        userId > 0 && IsValidId(sessionId) ? _dal.GetMessages(userId, sessionId) : new();

    public bool CreateSession(AIChatSessionDTO session, string welcome)
    {
        if (session.MaNguoiDung <= 0 || !IsValidId(session.Id) || string.IsNullOrWhiteSpace(welcome)) return false;
        session.Provider = NormalizeProvider(session.Provider);
        session.Title = NormalizeTitle(session.Title);
        return _dal.CreateSession(session, welcome);
    }

    public bool AddMessage(int userId, string sessionId, ChatMessageDTO message)
    {
        if (userId <= 0 || !IsValidId(sessionId) || message == null ||
            message.Role is not ("user" or "assistant") || string.IsNullOrWhiteSpace(message.Content)) return false;
        return _dal.AddMessage(userId, sessionId, message);
    }

    public bool UpdateTitle(int userId, string sessionId, string title) =>
        userId > 0 && IsValidId(sessionId) && _dal.UpdateTitle(userId, sessionId, NormalizeTitle(title));

    public bool UpdateProvider(int userId, string sessionId, string provider, string model)
    {
        if (userId <= 0 || !IsValidId(sessionId) || string.IsNullOrWhiteSpace(model)) return false;
        string normalized = NormalizeProvider(provider);
        string normalizedModel = model.Trim();
        if (normalizedModel.Length > 100) normalizedModel = normalizedModel[..100];
        return _dal.UpdateProvider(userId, sessionId, normalized, normalizedModel);
    }

    public bool DeleteSession(int userId, string sessionId) =>
        userId > 0 && IsValidId(sessionId) && _dal.DeleteSession(userId, sessionId);

    private static bool IsValidId(string? id) => id?.Length == 32 && id.All(Uri.IsHexDigit);
    private static string NormalizeProvider(string? provider) =>
        string.Equals(provider, "OLLAMA", StringComparison.OrdinalIgnoreCase) ? "OLLAMA" : "GPT";
    private static string NormalizeTitle(string? title)
    {
        string value = string.IsNullOrWhiteSpace(title) ? "Cuộc trò chuyện mới" : title.Trim();
        return value.Length <= 100 ? value : value[..100];
    }
}
