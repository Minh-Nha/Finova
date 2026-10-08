using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GUI.Views
{
    public partial class DashboardView
    {
        private void UpdateRecurringBills()
        {
            gridRecurringBills.Children.Clear();
            gridRecurringBills.ColumnDefinitions.Clear();

            var bills = _currentData.RecurringBills;
            if (bills.Count == 0)
            {
                txtRecurringEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtRecurringEmpty.Visibility = Visibility.Collapsed;

            // Setup columns
            for (int i = 0; i < bills.Count; i++)
            {
                gridRecurringBills.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < bills.Count - 1)
                {
                    gridRecurringBills.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
                }
            }

            int col = 0;
            for (int i = 0; i < bills.Count; i++)
            {
                var b = bills[i];
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#80FFFFFF")),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#70FFFFFF")),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(16),
                    Padding = new Thickness(14, 12, 14, 12)
                };

                var stack = new StackPanel();

                // Top row with icon & badge
                var topGrid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var iconBd = new Border
                {
                    Width = 34,
                    Height = 34,
                    CornerRadius = new CornerRadius(9),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED")),
                    HorizontalAlignment = HorizontalAlignment.Left
                };
                iconBd.Child = new TextBlock
                {
                    Text = b.BieuTuong,
                    FontSize = 17.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(iconBd, 0);

                var badgeBd = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.NenBadge)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(6, 3, 6, 3)
                };
                badgeBd.Child = new TextBlock
                {
                    Text = b.DaysBadge,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold
                };
                Grid.SetColumn(badgeBd, 1);

                topGrid.Children.Add(iconBd);
                topGrid.Children.Add(badgeBd);

                // Title
                var titleTb = new TextBlock
                {
                    Text = b.TenGiaoDich,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6464")),
                    FontSize = 13.5,
                    Margin = new Thickness(0, 0, 0, 2),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };

                // Amount
                var amountTb = new TextBlock
                {
                    Text = b.SoTienShort,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 19.5,
                    FontWeight = FontWeights.Bold
                };

                // Due date
                var dueTb = new TextBlock
                {
                    Text = b.HanFormatted,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12.5,
                    Margin = new Thickness(0, 2, 0, 0)
                };

                stack.Children.Add(topGrid);
                stack.Children.Add(titleTb);
                stack.Children.Add(amountTb);
                stack.Children.Add(dueTb);

                card.Child = stack;
                Grid.SetColumn(card, col);
                gridRecurringBills.Children.Add(card);

                col += 2; // skip gap column
            }
        }

        private void btnRecurringAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DinhKy");
        }
    }
}
