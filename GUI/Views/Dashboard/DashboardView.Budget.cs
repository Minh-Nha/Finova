using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GUI.Views
{
    public partial class DashboardView
    {
        private void UpdateBudgets()
        {
            panelBudgets.Children.Clear();
            var budgets = _currentData.Budgets;

            if (budgets.Count == 0)
            {
                txtBudgetsEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtBudgetsEmpty.Visibility = Visibility.Collapsed;

            foreach (var b in budgets.Take(4))
            {
                var container = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };

                // Header
                var gridHeader = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftStack = new StackPanel { Orientation = Orientation.Horizontal };
                leftStack.Children.Add(new TextBlock { Text = b.BieuTuong, FontSize = 15.5, Margin = new Thickness(0, 0, 6, 0) });
                leftStack.Children.Add(new TextBlock
                {
                    Text = b.TenDanhMuc,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(leftStack, 0);

                var pctTb = new TextBlock
                {
                    Text = $"{b.PhanTram:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 14.5,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(pctTb, 2);

                gridHeader.Children.Add(leftStack);
                gridHeader.Children.Add(pctTb);

                // Progress Bar
                double pct = Math.Min(100.0, Math.Max(0.0, b.PhanTram));
                var pbBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Height = 7,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0EFF4"))
                };
                var pbGrid = new Grid();
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.1, 100.0 - pct), GridUnitType.Star) });

                var fillBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac))
                };
                Grid.SetColumn(fillBorder, 0);
                pbGrid.Children.Add(fillBorder);
                pbBorder.Child = pbGrid;

                // Footer
                var footerGrid = new Grid { Margin = new Thickness(0, 4, 0, 0) };
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var spentTb = new TextBlock
                {
                    Text = $"{b.DaChiShort} đã dùng",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(spentTb, 0);

                var limitTb = new TextBlock
                {
                    Text = $"Hạn mức {b.HanMucShort}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(limitTb, 1);

                footerGrid.Children.Add(spentTb);
                footerGrid.Children.Add(limitTb);

                container.Children.Add(gridHeader);
                container.Children.Add(pbBorder);
                container.Children.Add(footerGrid);

                panelBudgets.Children.Add(container);
            }
        }

        private void btnBudgetDetail_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("NganSach");
        }
    }
}
