using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GUI.Controls;
using System.Windows.Shapes;
using DTO;
using GUI.Views.BaoCao.Helpers;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoDanhMucChartControl : UserControl
    {
        public BaoCaoDanhMucChartControl()
        {
            InitializeComponent();
        }

        public void BindData(List<BaoCaoDanhMucDTO>? categories)
        {
            panelCategoryLegend.Children.Clear();

            // Xóa các cung tròn động cũ (giữ lại background ring và center hole)
            while (canvasDonut.Children.Count > 2)
            {
                canvasDonut.Children.RemoveAt(1);
            }

            var cats = categories ?? new List<BaoCaoDanhMucDTO>();
            decimal totalChi = cats.Sum(c => c.TongChi);
            txtCategoryTotal.Text = BaoCaoChartHelper.FormatShortMoney(totalChi);

            if (cats.Count == 0 || totalChi <= 0)
            {
                txtCategoryEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtCategoryEmpty.Visibility = Visibility.Collapsed;

            // Tâm 75, 75, bán kính 55, độ dày 24
            double currentAngle = -90; // Bắt đầu từ 12 giờ
            double centerX = 75, centerY = 75, radius = 55;
            int insertIndex = 1;

            foreach (var cat in cats)
            {
                double sweepAngle = (cat.PhanTram / 100.0) * 360.0;
                if (sweepAngle <= 0.5) continue;

                if (sweepAngle >= 359.5)
                {
                    var fullCircle = new Ellipse
                    {
                        Width = 110,
                        Height = 110,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                        StrokeThickness = 24,
                        Fill = Brushes.Transparent
                    };
                    Canvas.SetLeft(fullCircle, 20);
                    Canvas.SetTop(fullCircle, 20);
                    canvasDonut.Children.Insert(insertIndex++, fullCircle);
                    break;
                }

                double startRad = currentAngle * Math.PI / 180.0;
                double endRad = (currentAngle + sweepAngle) * Math.PI / 180.0;

                Point p1 = new Point(centerX + radius * Math.Cos(startRad), centerY + radius * Math.Sin(startRad));
                Point p2 = new Point(centerX + radius * Math.Cos(endRad), centerY + radius * Math.Sin(endRad));

                var arcFigure = new PathFigure { StartPoint = p1, IsClosed = false };
                arcFigure.Segments.Add(new ArcSegment(p2, new Size(radius, radius), 0, sweepAngle > 180, SweepDirection.Clockwise, true));

                var arcGeom = new PathGeometry();
                arcGeom.Figures.Add(arcFigure);

                var arcPath = new Path
                {
                    Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    StrokeThickness = 24,
                    Data = arcGeom
                };

                canvasDonut.Children.Insert(insertIndex++, arcPath);
                currentAngle += sweepAngle;
            }

            // Cập nhật Legend (Top 5 danh mục)
            foreach (var cat in cats.Take(5))
            {
                var grid = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42) });

                var dot = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 6, 0)
                };
                Grid.SetColumn(dot, 0);

                var icon = new LucideIcon
                {
                    Kind = cat.LucideIconKind,
                    Size = 12,
                    Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    Margin = new Thickness(0, 0, 5, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };

                var nameTb = new TextBlock
                {
                    Text = cat.TenDanhMuc,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")),
                    FontSize = 11.5,
                    FontWeight = FontWeights.SemiBold,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    VerticalAlignment = VerticalAlignment.Center
                };
                var namePanel = new StackPanel { Orientation = Orientation.Horizontal };
                namePanel.Children.Add(icon);
                namePanel.Children.Add(nameTb);
                Grid.SetColumn(namePanel, 1);

                var amountTb = new TextBlock
                {
                    Text = BaoCaoChartHelper.FormatShortMoney(cat.TongChi),
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#666666")),
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(4, 0, 4, 0)
                };
                Grid.SetColumn(amountTb, 2);

                var pctTb = new TextBlock
                {
                    Text = $"{cat.PhanTram:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    FontSize = 11,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(pctTb, 3);

                grid.Children.Add(dot);
                grid.Children.Add(namePanel);
                grid.Children.Add(amountTb);
                grid.Children.Add(pctTb);

                panelCategoryLegend.Children.Add(grid);
            }
        }
    }
}
