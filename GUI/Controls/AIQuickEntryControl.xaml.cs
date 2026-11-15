using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Controls;

/// <summary>Khối nhập AI dùng chung cho các form tạo dữ liệu của Finova.</summary>
public partial class AIQuickEntryControl : UserControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(AIQuickEntryControl),
        new PropertyMetadata("Hỗ trợ bằng AI"));

    public static readonly DependencyProperty HintProperty = DependencyProperty.Register(
        nameof(Hint), typeof(string), typeof(AIQuickEntryControl),
        new PropertyMetadata("Mô tả điều bạn muốn AI hỗ trợ."));

    public static readonly DependencyProperty ActionTextProperty = DependencyProperty.Register(
        nameof(ActionText), typeof(string), typeof(AIQuickEntryControl),
        new PropertyMetadata("Phân tích"));

    public AIQuickEntryControl()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Hint
    {
        get => (string)GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }

    public string ActionText
    {
        get => (string)GetValue(ActionTextProperty);
        set => SetValue(ActionTextProperty, value);
    }

    public string Prompt => promptTextBox.Text?.Trim() ?? string.Empty;

    public string SelectedProvider =>
        (providerCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "GPT";

    public string Status
    {
        get => statusTextBlock.Text;
        set => statusTextBlock.Text = value;
    }

    public event RoutedEventHandler? AnalyzeRequested;

    public void SetBusy(bool isBusy)
    {
        actionButton.IsEnabled = !isBusy;
        providerCombo.IsEnabled = !isBusy;
        promptTextBox.IsEnabled = !isBusy;
    }

    public void FocusPrompt() => promptTextBox.Focus();

    private void ActionButton_Click(object sender, RoutedEventArgs e) =>
        AnalyzeRequested?.Invoke(this, e);

    private void PromptTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        AnalyzeRequested?.Invoke(this, new RoutedEventArgs());
    }
}
