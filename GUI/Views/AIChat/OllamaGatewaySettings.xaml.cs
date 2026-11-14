using System.Security.Cryptography;
using System.Text;
using System.Windows;
using BUS;
using BUS.Services;
using DTO;

namespace GUI.Views;

internal sealed class OllamaGatewaySettings
{
    private readonly int _userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
    private readonly UserPreferencesBUS _preferences = new();
    private readonly OllamaChatService _service = new();

    private byte[] KeyEntropy => Encoding.UTF8.GetBytes($"Finova.Ollama.{_userId}");
    private bool IsCurrentUser => _userId > 0 && UserSession.CurrentUser?.MaNguoiDung == _userId;

    public string DisplayModel
    {
        get
        {
            var model = _preferences.GetPreferences(_userId).OllamaModel;
            return string.IsNullOrWhiteSpace(model) ? "Chưa chọn model" : model;
        }
    }

    public bool Edit(Window? owner)
    {
        var preferences = _preferences.GetPreferences(_userId);
        return new OllamaGatewaySettingsDialog(this, preferences, ReadApiKey(preferences)) { Owner = owner }
            .ShowDialog() == true;
    }

    public Task<GroqChatResult> SendMessageAsync(IEnumerable<ChatMessageDTO> messages, CancellationToken cancellationToken)
    {
        if (!IsCurrentUser)
            return Task.FromResult(GroqChatResult.Fail("Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.", "SessionEnded"));

        var preferences = _preferences.GetPreferences(_userId);
        string apiKey = ReadApiKey(preferences);
        var endpoint = OllamaChatService.GetChatEndpoint(preferences.OllamaGatewayUrl ?? string.Empty);
        if (endpoint == null || string.IsNullOrWhiteSpace(preferences.OllamaModel) || !OllamaChatService.IsValidApiKey(apiKey))
        {
            return Task.FromResult(GroqChatResult.Fail(
                "Mở **Cấu hình gateway**, nhập URL, model và API key rồi lưu cấu hình.", "MissingGatewaySettings"));
        }

        return _service.SendMessageAsync(endpoint, apiKey, preferences.OllamaModel, messages, _userId, cancellationToken);
    }

    public string? Save(string url, string model, string apiKey)
    {
        if (!IsCurrentUser)
            return "Phiên đăng nhập đã kết thúc. Vui lòng đăng nhập lại.";
        if (OllamaChatService.GetChatEndpoint(url) == null)
            return "Hãy nhập URL HTTPS hợp lệ hoặc URL HTTP trên localhost.";
        if (model.Length == 0)
            return "Hãy nhập tên model trên gateway.";
        if (!OllamaChatService.IsValidApiKey(apiKey))
            return "Hãy nhập API key hợp lệ.";

        var preferences = _preferences.GetPreferences(_userId);
        try
        {
            preferences.OllamaProtectedApiKey = Convert.ToBase64String(ProtectedData.Protect(
                Encoding.UTF8.GetBytes(apiKey), KeyEntropy, DataProtectionScope.CurrentUser));
        }
        catch (CryptographicException)
        {
            return "Windows không thể bảo vệ API key để lưu cấu hình.";
        }

        preferences.OllamaGatewayUrl = url;
        preferences.OllamaModel = model;
        return _preferences.SavePreferences(preferences, out var error) ? null : error;
    }

    private string ReadApiKey(UserPreferencesDTO preferences)
    {
        if (string.IsNullOrEmpty(preferences.OllamaProtectedApiKey))
            return string.Empty;

        try
        {
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(
                Convert.FromBase64String(preferences.OllamaProtectedApiKey), KeyEntropy, DataProtectionScope.CurrentUser));
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            return string.Empty;
        }
    }
}

public partial class OllamaGatewaySettingsDialog : Window
{
    private readonly OllamaGatewaySettings _settings;

    internal OllamaGatewaySettingsDialog(OllamaGatewaySettings settings, UserPreferencesDTO preferences, string apiKey)
    {
        _settings = settings;
        InitializeComponent();
        GatewayUrl.Text = preferences.OllamaGatewayUrl;
        Model.Text = preferences.OllamaModel;
        ApiKey.Password = apiKey;
    }

    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        string? error = _settings.Save(GatewayUrl.Text.Trim(), Model.Text.Trim(), ApiKey.Password.Trim());
        if (error == null)
            DialogResult = true;
        else
            Status.Text = error;
    }
}
