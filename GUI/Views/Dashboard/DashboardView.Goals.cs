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
        private void UpdateGoals()
        {
            panelGoals.Children.Clear();
            var goals = _currentData.Goals;

            if (goals.Count == 0)
            {
                txtGoalsEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtGoalsEmpty.Visibility = Visibility.Collapsed;

            foreach (var g in goals.Take(3))
            {
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#80FFFFFF")),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#70FFFFFF")),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var stack = new StackPanel();

                // Header
                var gridHeader = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftStack = new StackPanel { Orientation = Orientation.Horizontal };
                leftStack.Children.Add(new TextBlock { Text = g.BieuTuong, FontSize = 15.5, Margin = new Thickness(0, 0, 6, 0) });
                leftStack.Children.Add(new TextBlock
                {
                    Text = g.TenMucTieu,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(leftStack, 0);

                var pctTb = new TextBlock
                {
                    Text = $"{g.PhanTramHoanThanh:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(g.MauSac)),
                    FontSize = 14.5,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(pctTb, 2);

                gridHeader.Children.Add(leftStack);
                gridHeader.Children.Add(pctTb);

                // Progress
                double pct = Math.Min(100.0, Math.Max(0.0, g.PhanTramHoanThanh));
                var pbBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Height = 6,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0EFF9"))
                };
                var pbGrid = new Grid();
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.1, 100.0 - pct), GridUnitType.Star) });

                var fillBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(g.MauSac))
                };
                Grid.SetColumn(fillBorder, 0);
                pbGrid.Children.Add(fillBorder);
                pbBorder.Child = pbGrid;

                // Footer
                var footerGrid = new Grid { Margin = new Thickness(0, 5, 0, 0) };
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var currentTb = new TextBlock
                {
                    Text = $"{g.TienHienTaiShort} đã tích lũy",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6464")),
                    FontSize = 12
                };
                Grid.SetColumn(currentTb, 0);

                var targetTb = new TextBlock
                {
                    Text = $"Mục tiêu {g.TienMucTieuShort}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(targetTb, 1);

                footerGrid.Children.Add(currentTb);
                footerGrid.Children.Add(targetTb);

                stack.Children.Add(gridHeader);
                stack.Children.Add(pbBorder);
                stack.Children.Add(footerGrid);

                card.Child = stack;
                panelGoals.Children.Add(card);
            }
        }

        private void BannerGoal_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }

        private void btnGoalsAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }
    }
}
