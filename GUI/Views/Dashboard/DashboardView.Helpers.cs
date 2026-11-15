using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GUI.Controls;

namespace GUI.Views
{
    public partial class DashboardView
    {
        private LucideIcon CreateDashboardIcon(string kind, string color, double size = 16, Thickness? margin = null)
        {
            var icon = new LucideIcon
            {
                Kind = kind,
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
                Size = size,
                Margin = margin ?? new Thickness(0),
                VerticalAlignment = System.Windows.VerticalAlignment.Center
            };

            if (TryFindResource("DashboardInlineIconStyle") is System.Windows.Style style)
                icon.Style = style;

            return icon;
        }

        private void SetBadgeStyle(Border border, TextBlock textBlock, bool isPositive)
        {
            if (textBlock.Text == "—")
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0EFF4"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8A92A6"));
                return;
            }

            if (isPositive)
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8F9F3"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00C48C"));
            }
            else
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4B6E"));
            }
        }
    }
}
