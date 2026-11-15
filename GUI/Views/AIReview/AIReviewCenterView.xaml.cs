using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using BUS.Services.AI;
using DTO;

namespace GUI.Views;

public partial class AIReviewCenterView : UserControl
{
    public AIReviewCenterView() => InitializeComponent();

    private void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        AIReviewDraftStore.Changed -= Refresh;
        AIReviewDraftStore.Changed += Refresh;
        Refresh();
    }

    private void UserControl_Unloaded(object sender, RoutedEventArgs e) =>
        AIReviewDraftStore.Changed -= Refresh;

    private void Refresh()
    {
        Dispatcher.Invoke(() =>
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            var items = AIReviewDraftStore.GetPending(userId);
            draftItems.ItemsSource = items;
            draftItems.Visibility = items.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            emptyState.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            txtPendingCount.Text = $"{items.Count} bản nháp";
        });
    }

    private void Preview_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is not AIReviewDraftDTO item) return;
        string details;
        try
        {
            using JsonDocument document = JsonDocument.Parse(item.PayloadJson);
            details = JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions { WriteIndented = true });
        }
        catch { details = item.TomTat; }
        Controls.CustomMessageBox.ShowInfo(details, "Xem trước: " + item.TieuDe, Window.GetWindow(this));
    }

    private void Edit_Click(object sender, RoutedEventArgs e) => OpenDraft(sender, false);
    private void Confirm_Click(object sender, RoutedEventArgs e) => OpenDraft(sender, true);

    private void OpenDraft(object sender, bool confirming)
    {
        if ((sender as Button)?.Tag is not AIReviewDraftDTO item) return;
        Window? dialog;
        try { dialog = CreateDialog(item); }
        catch (Exception)
        {
            dialog = null;
        }
        if (dialog == null)
        {
            Controls.CustomMessageBox.ShowWarning("Không đọc được dữ liệu bản nháp.", "Bản nháp không hợp lệ", Window.GetWindow(this));
            return;
        }
        dialog.Owner = Window.GetWindow(this);
        bool saved = dialog.ShowDialog() == true;
        if (saved)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            AIReviewDraftStore.Confirm(item.Id, userId);
            Controls.CustomMessageBox.ShowSuccess("Bản nháp đã được người dùng kiểm tra và lưu thành công.", "Đã xác nhận", Window.GetWindow(this));
        }
        else if (confirming)
        {
            Controls.CustomMessageBox.ShowInfo("Chưa có dữ liệu nào được lưu. Bản nháp vẫn đang chờ duyệt.", "Chưa xác nhận", Window.GetWindow(this));
        }
    }

    private static Window? CreateDialog(AIReviewDraftDTO item)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return item.Loai switch
        {
            "GIAO_DICH" => new ThemGiaoDichWindow(JsonSerializer.Deserialize<AITransactionDraftDTO>(item.PayloadJson, options)!),
            "MUC_TIEU" => new TaoMucTieuWindow(JsonSerializer.Deserialize<AIGoalDraftDTO>(item.PayloadJson, options)!),
            "DINH_KY" => new TaoDinhKyWindow(JsonSerializer.Deserialize<AIRecurringDraftDTO>(item.PayloadJson, options)!),
            "NGAN_SACH" => new TaoNganSachWindow(JsonSerializer.Deserialize<AIBudgetReviewDTO>(item.PayloadJson, options)!),
            _ => null
        };
    }

    private void Discard_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is not AIReviewDraftDTO item) return;
        bool confirmed = Controls.CustomMessageBox.ShowConfirm(
            $"Bỏ bản nháp '{item.TieuDe}'? Dữ liệu nghiệp vụ chưa được tạo nên thao tác này chỉ xóa đề xuất AI.",
            "Bỏ qua bản nháp", "Bỏ qua", Window.GetWindow(this), isDanger: true);
        if (confirmed) AIReviewDraftStore.Discard(item.Id, UserSession.CurrentUser?.MaNguoiDung ?? 0);
    }
}
