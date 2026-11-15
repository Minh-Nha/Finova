using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace GUI.Helpers
{
    /// <summary>
    /// Bộ chuyển đổi Markdown sang giao diện WPF phong cách Finova Luxury.
    /// Hỗ trợ hiển thị bảng tài chính, callout, đề mục, công thức, danh sách và in đậm.
    /// </summary>
    public static class RichMarkdownRenderer
    {
        private static readonly Brush BrandPrimaryBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8472A"));
        private static readonly Brush DarkTextBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E293B"));
        private static readonly Brush SubtleTextBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64748B"));
        private static readonly Brush TableHeaderBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF5F2"));
        private static readonly Brush TableBorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0"));
        private static readonly Brush TableZebraBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FAFAFA"));
        private static readonly Brush CalloutBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8F5"));
        private static readonly Brush CodeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F1F5F9"));

        public static UIElement RenderMarkdownToVisual(string markdownText, bool isError = false, bool scrollWideTables = false)
        {
            var rootPanel = new StackPanel
            {
                Orientation = Orientation.Vertical
            };

            if (string.IsNullOrWhiteSpace(markdownText))
            {
                return rootPanel;
            }

            if (isError)
            {
                var errorBlock = new TextBlock
                {
                    Text = markdownText,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9F1239")),
                    FontSize = 13.5,
                    FontWeight = FontWeights.Medium,
                    LineHeight = 22
                };
                rootPanel.Children.Add(errorBlock);
                return rootPanel;
            }

            // Tiền xử lý: chuẩn hóa xuống dòng
            string normalized = markdownText.Replace("\r\n", "\n").Replace("\r", "\n");

            // Model đôi khi dùng thẻ HTML xuống dòng bên trong ô bảng. Không tách dòng thật
            // vì sẽ làm hỏng cấu trúc Markdown table; hiển thị bằng dấu phân cách dễ đọc hơn.
            normalized = Regex.Replace(normalized, @"<br\s*/?>", " • ", RegexOptions.IgnoreCase);

            // Làm sạch công thức LaTeX dạng \[ \text{...} \] thành văn bản dễ đọc
            normalized = CleanLatexFormulas(normalized);

            string[] lines = normalized.Split('\n');
            int i = 0;

            while (i < lines.Length)
            {
                string line = lines[i].TrimEnd();
                string trimmed = line.Trim();

                if (string.IsNullOrEmpty(trimmed))
                {
                    i++;
                    continue;
                }

                // 1. Phân tích Bảng Markdown (| ... |)
                if (trimmed.StartsWith("|") && trimmed.EndsWith("|") && trimmed.Count(c => c == '|') >= 2)
                {
                    var tableLines = new List<string>();
                    while (i < lines.Length && lines[i].Trim().StartsWith("|") && lines[i].Trim().EndsWith("|"))
                    {
                        tableLines.Add(lines[i].Trim());
                        i++;
                    }

                    var tableElement = RenderMarkdownTable(tableLines);
                    if (tableElement != null)
                    {
                        rootPanel.Children.Add(scrollWideTables
                            ? new ScrollViewer
                            {
                                Content = tableElement,
                                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
                            }
                            : tableElement);
                    }
                    continue;
                }

                // 2. Phân tích Đường phân cách (--- hoặc ***)
                if (trimmed == "---" || trimmed == "***" || trimmed == "___")
                {
                    var divider = new Border
                    {
                        Height = 1,
                        Background = TableBorderBrush,
                        Margin = new Thickness(0, 10, 0, 10)
                    };
                    rootPanel.Children.Add(divider);
                    i++;
                    continue;
                }

                // 3. Phân tích Trích dẫn / Callout (> ...)
                if (trimmed.StartsWith(">"))
                {
                    var quoteLines = new List<string>();
                    while (i < lines.Length && lines[i].Trim().StartsWith(">"))
                    {
                        string qLine = lines[i].Trim().Substring(1).Trim();
                        quoteLines.Add(qLine);
                        i++;
                    }

                    string quoteContent = string.Join(" ", quoteLines);
                    var callout = CreateCallout(quoteContent);
                    rootPanel.Children.Add(callout);
                    continue;
                }

                // 4. Phân tích Tiêu đề (#, ##, ###, ####)
                if (trimmed.StartsWith("#### "))
                {
                    rootPanel.Children.Add(CreateHeading(trimmed.Substring(5).Trim(), 13.5, FontWeights.Bold, BrandPrimaryBrush, new Thickness(0, 8, 0, 4)));
                    i++;
                    continue;
                }
                if (trimmed.StartsWith("### "))
                {
                    rootPanel.Children.Add(CreateHeading(trimmed.Substring(4).Trim(), 14.5, FontWeights.Bold, DarkTextBrush, new Thickness(0, 10, 0, 4)));
                    i++;
                    continue;
                }
                if (trimmed.StartsWith("## "))
                {
                    rootPanel.Children.Add(CreateHeading(trimmed.Substring(3).Trim(), 16, FontWeights.Bold, BrandPrimaryBrush, new Thickness(0, 12, 0, 6)));
                    i++;
                    continue;
                }
                if (trimmed.StartsWith("# "))
                {
                    rootPanel.Children.Add(CreateHeading(trimmed.Substring(2).Trim(), 17.5, FontWeights.Heavy, BrandPrimaryBrush, new Thickness(0, 14, 0, 6)));
                    i++;
                    continue;
                }

                // 5. Phân tích Danh sách gạch đầu dòng (- , * , 1. )
                if (trimmed.StartsWith("- ") || trimmed.StartsWith("* ") || Regex.IsMatch(trimmed, @"^\d+\.\s"))
                {
                    string bulletText = Regex.Replace(trimmed, @"^(\-|\*|\d+\.)\s+", "");
                    var listItem = CreateListItem(bulletText);
                    rootPanel.Children.Add(listItem);
                    i++;
                    continue;
                }

                // 6. Khối công thức nổi bật
                if (trimmed.StartsWith("Công thức:") || trimmed.StartsWith("Công thức tính:"))
                {
                    var formulaBox = CreateFormulaCard(trimmed);
                    rootPanel.Children.Add(formulaBox);
                    i++;
                    continue;
                }

                // 7. Đoạn văn thông thường
                var paragraph = CreateParagraph(trimmed);
                rootPanel.Children.Add(paragraph);
                i++;
            }

            return rootPanel;
        }

        private static string CleanLatexFormulas(string text)
        {
            // 1. Khối công thức LaTeX nhiều dòng hoặc cùng dòng giữa \[ và \]
            string res = Regex.Replace(text, @"\\\[\s*(.*?)\s*\\\]", m =>
            {
                string inner = m.Groups[1].Value.Trim();
                inner = Regex.Replace(inner, @"\\text\{(.*?)\}", "$1");
                inner = inner.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
                inner = Regex.Replace(inner, @"\s+", " ");
                return $"\nCông thức: {inner}\n";
            }, RegexOptions.Singleline);

            // 2. Biểu thức nội tuyến \( ... \)
            res = Regex.Replace(res, @"\\\(\s*(.*?)\s*\\\)", m =>
            {
                string inner = m.Groups[1].Value.Trim();
                inner = Regex.Replace(inner, @"\\text\{(.*?)\}", "$1");
                return inner;
            }, RegexOptions.Singleline);

            // 3. Xóa các thẻ \text{...} độc lập nếu còn
            res = Regex.Replace(res, @"\\text\{(.*?)\}", "$1");

            // 4. Loại bỏ các dấu \[ hoặc \] đơn lẻ trên từng dòng nếu có
            res = Regex.Replace(res, @"^\s*\\\[\s*$", "", RegexOptions.Multiline);
            res = Regex.Replace(res, @"^\s*\\\]\s*$", "", RegexOptions.Multiline);

            return res;
        }

        private static UIElement CreateHeading(string text, double fontSize, FontWeight weight, Brush foreground, Thickness margin)
        {
            var tb = new TextBlock
            {
                FontSize = fontSize,
                FontWeight = weight,
                Foreground = foreground,
                TextWrapping = TextWrapping.Wrap,
                Margin = margin,
                LineHeight = fontSize * 1.35
            };

            FormatInlineText(tb, text);
            return tb;
        }

        private static UIElement CreateParagraph(string text)
        {
            var tb = new TextBlock
            {
                FontSize = 13.5,
                FontWeight = FontWeights.Normal,
                Foreground = DarkTextBrush,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 22,
                Margin = new Thickness(0, 0, 0, 6)
            };

            FormatInlineText(tb, text);
            return tb;
        }

        private static UIElement CreateListItem(string text)
        {
            var grid = new Grid
            {
                Margin = new Thickness(4, 2, 0, 5)
            };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var dot = new EllipseGeometry(new Point(4, 10), 2.5, 2.5);
            var path = new System.Windows.Shapes.Path
            {
                Data = dot,
                Fill = BrandPrimaryBrush,
                VerticalAlignment = VerticalAlignment.Top
            };
            Grid.SetColumn(path, 0);
            grid.Children.Add(path);

            var tb = new TextBlock
            {
                FontSize = 13.5,
                FontWeight = FontWeights.Normal,
                Foreground = DarkTextBrush,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 21
            };
            FormatInlineText(tb, text);
            Grid.SetColumn(tb, 1);
            grid.Children.Add(tb);

            return grid;
        }

        private static UIElement CreateCallout(string text)
        {
            var border = new Border
            {
                Background = CalloutBg,
                BorderBrush = BrandPrimaryBrush,
                BorderThickness = new Thickness(3, 0, 0, 0),
                CornerRadius = new CornerRadius(0, 8, 8, 0),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 6, 0, 10)
            };

            var tb = new TextBlock
            {
                FontSize = 13,
                FontStyle = FontStyles.Italic,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9A3412")),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 21
            };

            // Loại bỏ dấu * bọc quanh nếu có
            string cleaned = text.Trim();
            if (cleaned.StartsWith("*") && cleaned.EndsWith("*") && cleaned.Length > 2)
            {
                cleaned = cleaned.Substring(1, cleaned.Length - 2);
            }

            FormatInlineText(tb, cleaned);
            border.Child = tb;
            return border;
        }

        private static UIElement CreateFormulaCard(string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF8F5")),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD5CC")),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 10, 16, 10),
                Margin = new Thickness(0, 8, 0, 12),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var sp = new StackPanel { Orientation = Orientation.Horizontal };

            var badge = new Border
            {
                Background = BrandPrimaryBrush,
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            badge.Child = new TextBlock
            {
                Text = "CÔNG THỨC",
                FontSize = 10,
                FontWeight = FontWeights.Heavy,
                Foreground = Brushes.White
            };
            sp.Children.Add(badge);

            string formulaText = text.StartsWith("Công thức:")
                ? text.Substring(10).Trim()
                : (text.StartsWith("Công thức tính:") ? text.Substring(15).Trim() : text);

            var tb = new TextBlock
            {
                Text = formulaText,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9A3412")),
                VerticalAlignment = VerticalAlignment.Center
            };
            sp.Children.Add(tb);

            border.Child = sp;
            return border;
        }

        private static UIElement? RenderMarkdownTable(List<string> tableLines)
        {
            if (tableLines.Count < 2) return null;

            // Tách các cột
            var rows = new List<List<string>>();
            foreach (var line in tableLines)
            {
                string raw = line.Trim();
                if (raw.StartsWith("|")) raw = raw.Substring(1);
                if (raw.EndsWith("|")) raw = raw.Substring(0, raw.Length - 1);

                var cols = raw.Split('|').Select(c => c.Trim()).ToList();

                // Bỏ qua dòng phân cách header (chứa ---)
                if (cols.All(c => c.All(ch => ch == '-' || ch == ':' || char.IsWhiteSpace(ch))))
                {
                    continue;
                }

                rows.Add(cols);
            }

            if (rows.Count == 0) return null;

            int colCount = rows.Max(r => r.Count);
            if (colCount == 0) return null;

            var tableBorder = new Border
            {
                Background = Brushes.White,
                BorderBrush = TableBorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Margin = new Thickness(0, 10, 0, 14),
                ClipToBounds = true,
                MaxWidth = 840,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var grid = new Grid();
            for (int c = 0; c < colCount; c++)
            {
                if (c == 0)
                {
                    // Cột đầu tiên tự co giãn theo nội dung với giới hạn đẹp mắt
                    grid.ColumnDefinitions.Add(new ColumnDefinition
                    {
                        Width = GridLength.Auto,
                        MinWidth = 160,
                        MaxWidth = 340
                    });
                }
                else
                {
                    grid.ColumnDefinitions.Add(new ColumnDefinition
                    {
                        Width = new GridLength(1, GridUnitType.Star),
                        MinWidth = 120
                    });
                }
            }

            for (int r = 0; r < rows.Count; r++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            for (int r = 0; r < rows.Count; r++)
            {
                bool isHeader = (r == 0);
                var rowData = rows[r];

                for (int c = 0; c < colCount; c++)
                {
                    string cellText = (c < rowData.Count) ? rowData[c] : "";

                    var cellBorder = new Border
                    {
                        Background = isHeader
                            ? TableHeaderBg
                            : (r % 2 == 1 ? TableZebraBg : Brushes.White),
                        BorderBrush = TableBorderBrush,
                        BorderThickness = new Thickness(0, 0, c < colCount - 1 ? 1 : 0, r < rows.Count - 1 ? 1 : 0),
                        Padding = new Thickness(12, 8, 12, 8)
                    };

                    var tb = new TextBlock
                    {
                        FontSize = isHeader ? 12.5 : 13,
                        FontWeight = isHeader ? FontWeights.Bold : FontWeights.Normal,
                        Foreground = isHeader ? BrandPrimaryBrush : DarkTextBrush,
                        TextWrapping = TextWrapping.Wrap,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    FormatInlineText(tb, cellText);
                    cellBorder.Child = tb;

                    Grid.SetRow(cellBorder, r);
                    Grid.SetColumn(cellBorder, c);
                    grid.Children.Add(cellBorder);
                }
            }

            tableBorder.Child = grid;
            return tableBorder;
        }

        private static void FormatInlineText(TextBlock textBlock, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            // Xử lý regex cho **bold** và `code`
            var pattern = @"(\*\*.*?\*\*|`.*?`|\*.*?\*)";
            var parts = Regex.Split(text, pattern);

            foreach (var part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;

                if (part.StartsWith("**") && part.EndsWith("**") && part.Length >= 4)
                {
                    string boldContent = part.Substring(2, part.Length - 4);
                    var run = new Run(boldContent)
                    {
                        FontWeight = FontWeights.Bold
                    };

                    // Nếu là số tiền có đ hoặc dấu phẩy thì tô màu thương hiệu nổi bật
                    if (boldContent.Contains("đ") || boldContent.Contains("₫") || Regex.IsMatch(boldContent, @"\d+[\.,]\d+"))
                    {
                        run.Foreground = BrandPrimaryBrush;
                    }

                    textBlock.Inlines.Add(run);
                }
                else if (part.StartsWith("`") && part.EndsWith("`") && part.Length >= 2)
                {
                    string codeContent = part.Substring(1, part.Length - 2);
                    var run = new Run(codeContent)
                    {
                        FontFamily = new FontFamily("Consolas, Segoe UI, sans-serif"),
                        Background = CodeBg,
                        Foreground = BrandPrimaryBrush
                    };
                    textBlock.Inlines.Add(run);
                }
                else if (part.StartsWith("*") && part.EndsWith("*") && part.Length >= 2)
                {
                    string italicContent = part.Substring(1, part.Length - 2);
                    var run = new Run(italicContent)
                    {
                        FontStyle = FontStyles.Italic
                    };
                    textBlock.Inlines.Add(run);
                }
                else
                {
                    textBlock.Inlines.Add(new Run(part));
                }
            }
        }
    }
}
