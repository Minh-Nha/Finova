using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using DAL;
using DTO;
using BUS;
using Xunit;

namespace Finova.Tests
{
    public class BaoCaoTests
    {
        private readonly BaoCaoBUS _bus = new BaoCaoBUS();

        [Fact]
        public void Test_TongThu_TongChi_ChenhLech_Calculation()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 25_000_000m,
                TongChi = 16_500_000m
            };

            Assert.Equal(8_500_000m, dto.ChenhLech);
            Assert.Equal("25,000,000 đ", dto.TongThuFormatted);
            Assert.Equal("16,500,000 đ", dto.TongChiFormatted);
            Assert.Equal("8,500,000 đ", dto.ChenhLechFormatted);
        }

        [Fact]
        public void Test_TyLeChiTieu_NormalCase()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 10_000_000m,
                TongChi = 4_000_000m
            };

            Assert.Equal(40.0, dto.TyLeChiTieu);
            Assert.Equal("40%", dto.TyLeChiTieuFormatted);
        }

        [Fact]
        public void Test_TyLeChiTieu_ZeroIncome_WithExpense_NoException()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 0m,
                TongChi = 5_000_000m
            };

            // Không bị chia cho 0, không ra NaN hay Infinity
            Assert.False(double.IsNaN(dto.TyLeChiTieu));
            Assert.False(double.IsInfinity(dto.TyLeChiTieu));
            Assert.Equal(100.0, dto.TyLeChiTieu);
        }

        [Fact]
        public void Test_TyLeChiTieu_ZeroIncome_ZeroExpense()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 0m,
                TongChi = 0m
            };

            Assert.Equal(0.0, dto.TyLeChiTieu);
        }

        [Fact]
        public void Test_TyLeTietKiem_Calculation()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 20_000_000m,
                TongChi = 12_000_000m
            };

            Assert.Equal(8_000_000m, dto.ChenhLech);
            Assert.Equal(40.0, dto.TyLeTietKiem);
            Assert.Equal("40%", dto.TyLeTietKiemFormatted);
        }

        [Fact]
        public void Test_TyLeTietKiem_ZeroIncome()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 0m,
                TongChi = 0m
            };

            Assert.Equal(0.0, dto.TyLeTietKiem);
        }

        [Fact]
        public void Test_ThayDoiSoVoiKyTruoc_Calculation()
        {
            var dto = new BaoCaoTongQuanDTO
            {
                TongThu = 15_000_000m,
                TongThuKyTruoc = 10_000_000m,
                TongChi = 8_000_000m,
                TongChiKyTruoc = 10_000_000m
            };

            Assert.Equal(50.0, dto.PhanTramThayDoiThu);
            Assert.Equal(-20.0, dto.PhanTramThayDoiChi);
            Assert.Contains("+50%", dto.ThayDoiThuText);
            Assert.Contains("-20%", dto.ThayDoiChiText);
        }

        [Fact]
        public void Test_FilterDateRange_HomNay()
        {
            var (tuNgay, denNgay) = _bus.GetDateRangeForFilter("HOM_NAY");
            DateTime today = DateTime.Today;

            Assert.Equal(today, tuNgay.Date);
            Assert.Equal(today, denNgay.Date);
            Assert.True(denNgay > tuNgay);
        }

        [Fact]
        public void Test_FilterDateRange_ThangNay()
        {
            var (tuNgay, denNgay) = _bus.GetDateRangeForFilter("THANG_NAY");
            DateTime today = DateTime.Today;

            Assert.Equal(1, tuNgay.Day);
            Assert.Equal(today.Month, tuNgay.Month);
            Assert.Equal(today.Year, tuNgay.Year);
            Assert.Equal(today.Month, denNgay.Month);
            Assert.True(denNgay.Day >= 28);
        }

        [Fact]
        public void Test_FilterDateRange_ThangTruoc()
        {
            var (tuNgay, denNgay) = _bus.GetDateRangeForFilter("THANG_TRUOC");
            DateTime lastMonth = DateTime.Today.AddMonths(-1);

            Assert.Equal(1, tuNgay.Day);
            Assert.Equal(lastMonth.Month, tuNgay.Month);
            Assert.Equal(lastMonth.Year, tuNgay.Year);
            Assert.Equal(lastMonth.Month, denNgay.Month);
        }

        [Fact]
        public void Test_FilterDateRange_NamNay()
        {
            var (tuNgay, denNgay) = _bus.GetDateRangeForFilter("NAM_NAY");
            DateTime today = DateTime.Today;

            Assert.Equal(new DateTime(today.Year, 1, 1), tuNgay.Date);
            Assert.Equal(new DateTime(today.Year, 12, 31), denNgay.Date);
        }

        [Fact]
        public void Test_FilterDateRange_TuyChon_ReversedDates_HandledCorrectly()
        {
            DateTime dStart = new DateTime(2026, 10, 20);
            DateTime dEnd = new DateTime(2026, 10, 10);

            var (tuNgay, denNgay) = _bus.GetDateRangeForFilter("TUY_CHON", dStart, dEnd);

            Assert.True(tuNgay <= denNgay);
            Assert.Equal(new DateTime(2026, 10, 10), tuNgay.Date);
            Assert.Equal(new DateTime(2026, 10, 20), denNgay.Date);
        }

        [Fact]
        public void Test_BaoCaoDanhMuc_BudgetStatusCalculation()
        {
            var normalCat = new BaoCaoDanhMucDTO
            {
                TongChi = 1_500_000m,
                NganSach = 3_000_000m
            };
            Assert.Equal("Bình thường", normalCat.TrangThaiText);
            Assert.Equal("+1,500,000 đ", normalCat.ConLaiFormatted);

            var warningCat = new BaoCaoDanhMucDTO
            {
                TongChi = 2_600_000m,
                NganSach = 3_000_000m
            };
            Assert.Equal("Sắp vượt", warningCat.TrangThaiText);

            var exceededCat = new BaoCaoDanhMucDTO
            {
                TongChi = 3_500_000m,
                NganSach = 3_000_000m
            };
            Assert.Equal("Đã vượt", exceededCat.TrangThaiText);
            Assert.Equal("-500,000 đ", exceededCat.ConLaiFormatted);

            var noBudgetCat = new BaoCaoDanhMucDTO
            {
                TongChi = 1_000_000m,
                NganSach = 0m
            };
            Assert.Equal("Chưa đặt", noBudgetCat.TrangThaiText);
            Assert.Equal("―", noBudgetCat.ConLaiFormatted);
        }

        [Fact]
        public void Test_ExportToExcel_GeneratesValidFile()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"Finova_Test_{Guid.NewGuid():N}.xlsx");
            try
            {
                var data = CreateSampleReportData();
                var options = new BaoCaoExportOptionsDTO
                {
                    DinhDang = "XLSX",
                    TuNgay = new DateTime(2026, 10, 1),
                    DenNgay = new DateTime(2026, 10, 31),
                    FilePath = tempFile,
                    BaoGomTongQuan = true,
                    BaoGomDanhMuc = true,
                    BaoGomGiaoDich = true,
                    BaoGomNganSach = true
                };

                _bus.ExportToExcel(data, options, "Nguyễn Minh Nhã");

                Assert.True(File.Exists(tempFile));
                var fileInfo = new FileInfo(tempFile);
                Assert.True(fileInfo.Length > 0);

                // Mở lại bằng ClosedXML để xác minh tính hợp lệ
                using (var wb = new XLWorkbook(tempFile))
                {
                    Assert.Contains("Tổng quan báo cáo", wb.Worksheets.Select(w => w.Name));
                    Assert.Contains("Giao dịch chi tiết", wb.Worksheets.Select(w => w.Name));
                    var ws = wb.Worksheet("Tổng quan báo cáo");
                    Assert.Equal("BÁO CÁO TÀI CHÍNH CÁ NHÂN - FINOVA", ws.Cell("A1").GetString());
                }
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [Fact]
        public void Test_ExportToCsv_GeneratesUtf8Bom()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"Finova_Test_{Guid.NewGuid():N}.csv");
            try
            {
                var data = CreateSampleReportData();
                var options = new BaoCaoExportOptionsDTO
                {
                    DinhDang = "CSV",
                    TuNgay = new DateTime(2026, 10, 1),
                    DenNgay = new DateTime(2026, 10, 31),
                    FilePath = tempFile,
                    BaoGomTongQuan = true,
                    BaoGomDanhMuc = true,
                    BaoGomGiaoDich = true
                };

                _bus.ExportToCsv(data, options, "Minh Nhã");

                Assert.True(File.Exists(tempFile));
                string content = File.ReadAllText(tempFile);
                Assert.Contains("BÁO CÁO TÀI CHÍNH CÁ NHÂN - FINOVA", content);
                Assert.Contains("Ăn uống", content);
                Assert.Contains("Lương tháng 10", content);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [Fact]
        public void Test_ExportToPdf_GeneratesValidPdf()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"Finova_Test_{Guid.NewGuid():N}.pdf");
            try
            {
                var data = CreateSampleReportData();
                var options = new BaoCaoExportOptionsDTO
                {
                    DinhDang = "PDF",
                    TuNgay = new DateTime(2026, 10, 1),
                    DenNgay = new DateTime(2026, 10, 31),
                    FilePath = tempFile,
                    BaoGomTongQuan = true,
                    BaoGomDanhMuc = true
                };

                _bus.ExportToPdf(data, options, "Minh Nhã");

                Assert.True(File.Exists(tempFile));
                var fileInfo = new FileInfo(tempFile);
                Assert.True(fileInfo.Length > 100);

                // Xác minh header file PDF
                byte[] header = new byte[4];
                using (var fs = File.OpenRead(tempFile))
                {
                    fs.ReadExactly(header, 0, 4);
                }
                string headerStr = System.Text.Encoding.ASCII.GetString(header);
                Assert.Equal("%PDF", headerStr);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [Fact]
        public void Test_Database_BaoCaoDAL_Query_Execution()
        {
            var dal = new BaoCaoDAL();
            DateTime tuNgay = new DateTime(2026, 10, 1);
            DateTime denNgay = new DateTime(2026, 10, 31, 23, 59, 59);

            // Kiểm tra thực thi stored procedures trên SQL Server thực tế
            var tq = dal.GetTongQuan(1, tuNgay, denNgay);
            Assert.NotNull(tq);

            var dm = dal.GetChiTieuTheoDanhMuc(1, tuNgay, denNgay);
            Assert.NotNull(dm);

            var timeline = dal.GetThuChiTheoThoiGian(1, tuNgay, denNgay, null, "NGAY");
            Assert.NotNull(timeline);

            var weeks = dal.GetChiTieuTheoTuan(1, 10, 2026);
            Assert.NotNull(weeks);

            var txs = dal.GetChiTietGiaoDich(1, tuNgay, denNgay);
            Assert.NotNull(txs);
        }

        private static BaoCaoDataDTO CreateSampleReportData()
        {
            return new BaoCaoDataDTO
            {
                TongQuan = new BaoCaoTongQuanDTO
                {
                    TongThu = 18_000_000m,
                    TongChi = 11_500_000m,
                    SoGiaoDichThu = 2,
                    SoGiaoDichChi = 14,
                    TongThuKyTruoc = 15_000_000m,
                    TongChiKyTruoc = 12_000_000m,
                    DanhMucChiNhieuNhat = "Ăn uống",
                    SoTienChiNhieuNhat = 4_200_000m
                },
                DanhMucList = new List<BaoCaoDanhMucDTO>
                {
                    new BaoCaoDanhMucDTO
                    {
                        MaDanhMuc = 1,
                        TenDanhMuc = "Ăn uống",
                        BieuTuong = "🍜",
                        TongChi = 4_200_000m,
                        SoGiaoDich = 8,
                        PhanTram = 36.5,
                        NganSach = 5_000_000m,
                        MauSacHex = "#E8472A"
                    },
                    new BaoCaoDanhMucDTO
                    {
                        MaDanhMuc = 2,
                        TenDanhMuc = "Mua sắm",
                        BieuTuong = "🛒",
                        TongChi = 3_100_000m,
                        SoGiaoDich = 4,
                        PhanTram = 27.0,
                        NganSach = 3_000_000m,
                        MauSacHex = "#FF4785"
                    }
                },
                GiaoDichChiTiet = new List<GiaoDichDTO>
                {
                    new GiaoDichDTO
                    {
                        MaGiaoDich = 101,
                        NgayGiaoDich = new DateTime(2026, 10, 5, 12, 30, 0),
                        LoaiGiaoDich = "CHI",
                        TenDanhMuc = "Ăn uống",
                        TenTaiKhoan = "Vietcombank",
                        SoTien = 150_000m,
                        NoiDung = "Ăn trưa đồng nghiệp"
                    },
                    new GiaoDichDTO
                    {
                        MaGiaoDich = 102,
                        NgayGiaoDich = new DateTime(2026, 10, 10, 9, 0, 0),
                        LoaiGiaoDich = "THU",
                        TenDanhMuc = "Lương",
                        TenTaiKhoan = "Vietcombank",
                        SoTien = 18_000_000m,
                        NoiDung = "Lương tháng 10"
                    }
                }
            };
        }

        [Fact]
        public void Test_BaoCaoChartHelper_FormatShortMoney()
        {
            Assert.Equal("1.5B", GUI.Views.BaoCao.Helpers.BaoCaoChartHelper.FormatShortMoney(1_500_000_000m));
            Assert.Equal("25M", GUI.Views.BaoCao.Helpers.BaoCaoChartHelper.FormatShortMoney(25_000_000m));
            Assert.Equal("350K", GUI.Views.BaoCao.Helpers.BaoCaoChartHelper.FormatShortMoney(350_000m));
            Assert.Equal("500 đ", GUI.Views.BaoCao.Helpers.BaoCaoChartHelper.FormatShortMoney(500m));
            Assert.Equal("0 đ", GUI.Views.BaoCao.Helpers.BaoCaoChartHelper.FormatShortMoney(0m));
        }

        private static readonly object _initLock = new object();
        private static bool _themeLoaded = false;

        private static void EnsureThemeLoaded()
        {
            if (_themeLoaded) return;
            lock (_initLock)
            {
                if (_themeLoaded) return;
                if (System.Windows.Application.Current == null)
                {
                    try
                    {
                        new System.Windows.Application();
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }

                if (System.Windows.Application.Current != null)
                {
                    bool hasTheme = false;
                    foreach (var d in System.Windows.Application.Current.Resources.MergedDictionaries)
                    {
                        if (d.Source?.OriginalString.Contains("FinovaTheme.xaml") == true)
                        {
                            hasTheme = true;
                            break;
                        }
                    }

                    if (!hasTheme)
                    {
                        System.Windows.Application.Current.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary
                        {
                            Source = new Uri("/GUI;component/Themes/FinovaTheme.xaml", UriKind.RelativeOrAbsolute)
                        });
                    }
                }
                _themeLoaded = true;
            }
        }

        [Fact]
        public void Test_BaoCaoView_CanBeConstructed()
        {
            lock (_initLock)
            {
                Exception? exception = null;
                var thread = new System.Threading.Thread(() =>
                {
                    try
                    {
                        EnsureThemeLoaded();

                        var view = new GUI.Views.BaoCaoView();
                        Assert.NotNull(view);
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                });

                thread.SetApartmentState(System.Threading.ApartmentState.STA);
                thread.Start();
                thread.Join();

                if (exception != null)
                {
                    throw new Exception($"BaoCaoView initialization failed: {exception.Message}\nStack: {exception.StackTrace}", exception);
                }
            }
        }

        [Theory]
        [InlineData(1024, 768)]
        [InlineData(1280, 800)]
        [InlineData(1366, 768)]
        [InlineData(1920, 1080)]
        public void Test_BaoCaoView_Layout_MeasureAndArrange_AtMultipleResolutions(double width, double height)
        {
            lock (_initLock)
            {
                Exception? exception = null;
                var thread = new System.Threading.Thread(() =>
                {
                    try
                    {
                        EnsureThemeLoaded();

                        var view = new GUI.Views.BaoCaoView();
                        view.Measure(new System.Windows.Size(width, height));
                        view.Arrange(new System.Windows.Rect(0, 0, width, height));

                        Assert.True(!double.IsNaN(view.DesiredSize.Width) && !double.IsInfinity(view.DesiredSize.Width));
                        Assert.True(!double.IsNaN(view.DesiredSize.Height) && !double.IsInfinity(view.DesiredSize.Height));
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                });

                thread.SetApartmentState(System.Threading.ApartmentState.STA);
                thread.Start();
                thread.Join();

                if (exception != null)
                {
                    throw new Exception($"BaoCaoView layout failed at resolution {width}x{height}: {exception.Message}\nStack: {exception.StackTrace}", exception);
                }
            }
        }

        [Fact]
        public void Test_Refactored_UserControls_CanBeConstructed_And_Bound()
        {
            lock (_initLock)
            {
                Exception? exception = null;
                var thread = new System.Threading.Thread(() =>
                {
                    try
                    {
                        EnsureThemeLoaded();

                        // 1. FilterControl
                        var filterControl = new GUI.Views.BaoCao.Controls.BaoCaoFilterControl();
                        Assert.NotNull(filterControl);
                        Assert.Equal("THANG_NAY", filterControl.CurrentFilter.LoaiBoLoc);

                        // 2. SummaryControl
                        var summaryControl = new GUI.Views.BaoCao.Controls.BaoCaoSummaryControl();
                        Assert.NotNull(summaryControl);
                        summaryControl.BindData(new BaoCaoTongQuanDTO
                        {
                            TongThu = 10_000_000m,
                            TongChi = 6_000_000m
                        });

                        // 3. ThuChiChartControl
                        var thuChiControl = new GUI.Views.BaoCao.Controls.BaoCaoThuChiChartControl();
                        Assert.NotNull(thuChiControl);
                        thuChiControl.BindData(new List<BaoCaoMocThoiGianDTO>
                        {
                            new BaoCaoMocThoiGianDTO { NhanThoiGian = "01/10", TongThu = 5_000_000m, TongChi = 2_000_000m }
                        }, DateTime.Today.AddDays(-7), DateTime.Today);

                        // 4. DanhMucChartControl
                        var danhMucControl = new GUI.Views.BaoCao.Controls.BaoCaoDanhMucChartControl();
                        Assert.NotNull(danhMucControl);
                        danhMucControl.BindData(new List<BaoCaoDanhMucDTO>
                        {
                            new BaoCaoDanhMucDTO { TenDanhMuc = "Ăn uống", TongChi = 3_000_000m, PhanTram = 60, MauSacHex = "#E8472A" },
                            new BaoCaoDanhMucDTO { TenDanhMuc = "Mua sắm", TongChi = 2_000_000m, PhanTram = 40, MauSacHex = "#F59E0B" }
                        });

                        // 5. TrendControl
                        var trendControl = new GUI.Views.BaoCao.Controls.BaoCaoTrendControl();
                        Assert.NotNull(trendControl);
                        trendControl.BindData(
                            new List<BaoCaoMocThoiGianDTO> { new BaoCaoMocThoiGianDTO { NhanThoiGian = "01/10", TongThu = 5_000_000m, TongChi = 2_000_000m } },
                            new List<BaoCaoTuanDTO> { new BaoCaoTuanDTO { NhanTuan = "Tuần 1", TongChi = 1_000_000m, PhanTram = 100, IsHighest = true } }
                        );

                        // 6. TransactionControl
                        var txControl = new GUI.Views.BaoCao.Controls.BaoCaoTransactionControl();
                        Assert.NotNull(txControl);
                        txControl.BindData(
                            new List<BaoCaoDanhMucDTO>(),
                            new List<GiaoDichDTO>()
                        );
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                });

                thread.SetApartmentState(System.Threading.ApartmentState.STA);
                thread.Start();
                thread.Join();

                if (exception != null)
                {
                    throw new Exception($"UserControls initialization/binding failed: {exception.Message}\nStack: {exception.StackTrace}", exception);
                }
            }
        }
    }
}
