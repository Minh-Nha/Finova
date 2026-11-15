using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace GUI.Controls
{
    /// <summary>
    /// ItemsControl dành cho các danh sách card thay đổi nhanh khi lọc.
    /// Dùng peer cấp container thay vì ItemsControlAutomationPeer để WPF không giữ
    /// ItemAutomationPeer trỏ tới container đã bị hủy sau khi thay ItemsSource.
    /// </summary>
    public class StableItemsControl : ItemsControl
    {
        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new FrameworkElementAutomationPeer(this);
        }
    }
}
