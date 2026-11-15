using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ClosedXML.Excel;
using DAL;
using DTO;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace BUS
{
    public class BaoCaoBUS
    {
        private readonly BaoCaoDAL _baoCaoDAL;
        private readonly TaiKhoanDAL _taiKhoanDAL;
        private static readonly HashSet<string> ValidFilters = new(StringComparer.OrdinalIgnoreCase)
        { "HOM_NAY", "TUAN_NAY", "THANG_NAY", "THANG_TRUOC", "QUY_NAY", "NAM_NAY", "TUY_CHON" };
        private static readonly string[] PaletteColors = new[]
        {
            "#E8472A", // Finova Orange-Red
            "#FF4785", // Pink
            "#F59E0B", // Amber
            "#3B82F6", // Blue
            "#10B981", // Emerald
            "#8B5CF6", // Purple
            "#06B6D4", // Cyan
            "#EC4899", // Rose
            "#6366F1", // Indigo
            "#84CC16", // Lime
            "#14B8A6", // Teal
            "#A855F7"  // Violet
        };

        public BaoCaoBUS()
        {
            _baoCaoDAL = new BaoCaoDAL();
            _taiKhoanDAL = new TaiKhoanDAL();
        }

        public BaoCaoBUS(BaoCaoDAL baoCaoDAL)
        {
            _baoCaoDAL = baoCaoDAL;
            _taiKhoanDAL = new TaiKhoanDAL();
        }

        /// <summary>
        /// Tính toán khoảng ngày [TuNgay, DenNgay] dựa trên loại bộ lọc
        /// </summary>
        public (DateTime TuNgay, DateTime DenNgay) GetDateRangeForFilter(
            string loaiBoLoc,
            DateTime? customTuNgay = null,
            DateTime? customDenNgay = null)
        {
            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            DateTime endOfToday = today.AddDays(1).AddMilliseconds(-3);

            switch (loaiBoLoc?.ToUpperInvariant())
            {
                case "HOM_NAY":
                    return (today, endOfToday);

                case "TUAN_NAY":
                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    DateTime startOfWeek = today.AddDays(-1 * diff);
                    DateTime endOfWeek = endOfToday;
                    return (startOfWeek, endOfWeek);

                case "THANG_NAY":
                    DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endOfMonth = endOfToday;
                    return (startOfMonth, endOfMonth);

                case "THANG_TRUOC":
                    DateTime lastMonth = today.AddMonths(-1);
                    DateTime startOfLastMonth = new DateTime(lastMonth.Year, lastMonth.Month, 1);
                    DateTime endOfLastMonth = startOfLastMonth.AddMonths(1).AddMilliseconds(-3);
                    return (startOfLastMonth, endOfLastMonth);

                case "QUY_NAY":
                    int quarter = (today.Month - 1) / 3 + 1;
                    DateTime startOfQuarter = new DateTime(today.Year, (quarter - 1) * 3 + 1, 1);
                    DateTime endOfQuarter = endOfToday;
                    return (startOfQuarter, endOfQuarter);

                case "NAM_NAY":
                    DateTime startOfYear = new DateTime(today.Year, 1, 1);
                    DateTime endOfYear = endOfToday;
                    return (startOfYear, endOfYear);

                case "TUY_CHON":
                default:
                    DateTime start = customTuNgay?.Date ?? today.AddMonths(-1);
                    DateTime end = customDenNgay?.Date ?? today;
                    if (start > end)
                    {
                        (start, end) = (end, start);
                    }
                    return (start, end.AddDays(1).AddMilliseconds(-3));
            }
        }

        /// <summary>
        /// Lấy toàn bộ dữ liệu báo cáo gồm Tổng quan, Danh mục, Chuỗi thời gian, Tuần và Giao dịch chi tiết
        /// </summary>
        public BaoCaoDataDTO GetBaoCaoData(int maNguoiDung, BaoCaoFilterDTO filter)
        {
            if (maNguoiDung <= 0)
            {
                throw new ArgumentException("Mã người dùng không hợp lệ.", nameof(maNguoiDung));
            }
            if (filter == null) throw new ArgumentNullException(nameof(filter));
            string filterType = string.IsNullOrWhiteSpace(filter.LoaiBoLoc) ? "THANG_NAY" : filter.LoaiBoLoc.Trim().ToUpperInvariant();
            if (!ValidFilters.Contains(filterType))
                throw new ArgumentException("Loại bộ lọc báo cáo không hợp lệ.", nameof(filter));
            if (filter.MaTaiKhoan.HasValue && filter.MaTaiKhoan.Value > 0 &&
                _taiKhoanDAL.GetById(maNguoiDung, filter.MaTaiKhoan.Value) == null)
                throw new ArgumentException("Tài khoản lọc không tồn tại hoặc không thuộc người dùng.", nameof(filter));

            var range = GetDateRangeForFilter(filterType, filter.TuNgay, filter.DenNgay);
            DateTime tuNgay = range.TuNgay;
            DateTime denNgay = range.DenNgay;
            if (denNgay < tuNgay || denNgay - tuNgay > TimeSpan.FromDays(3660))
                throw new ArgumentException("Khoảng thời gian báo cáo không hợp lệ hoặc vượt quá 10 năm.", nameof(filter));

            var result = new BaoCaoDataDTO();

            // 1. Thống kê tổng quan
            result.TongQuan = _baoCaoDAL.GetTongQuan(maNguoiDung, tuNgay, denNgay, filter.MaTaiKhoan);

            // 2. Chi tiêu theo danh mục
            var danhMucList = _baoCaoDAL.GetChiTieuTheoDanhMuc(maNguoiDung, tuNgay, denNgay, filter.MaTaiKhoan);
            for (int i = 0; i < danhMucList.Count; i++)
            {
                danhMucList[i].MauSacHex = PaletteColors[i % PaletteColors.Length];
            }
            result.DanhMucList = danhMucList;

            // 3. Chuỗi thời gian thu chi
            string groupBy = (denNgay - tuNgay).TotalDays <= 35 ? "NGAY" : "THANG";
            result.ThuChiTheoThoiGian = _baoCaoDAL.GetThuChiTheoThoiGian(maNguoiDung, tuNgay, denNgay, filter.MaTaiKhoan, groupBy);

            // 4. Chi tiêu theo tuần (nếu xem tháng này hoặc tháng trước)
            int targetMonth = denNgay.Month;
            int targetYear = denNgay.Year;
            var tuanList = _baoCaoDAL.GetChiTieuTheoTuan(maNguoiDung, targetMonth, targetYear, filter.MaTaiKhoan);
            if (tuanList.Count > 0)
            {
                decimal maxWeek = tuanList.Max(t => t.TongChi);
                if (maxWeek > 0)
                {
                    foreach (var w in tuanList)
                    {
                        if (w.TongChi == maxWeek)
                        {
                            w.IsHighest = true;
                            break;
                        }
                    }
                }
            }
            result.ChiTieuTheoTuan = tuanList;

            // 5. Danh sách giao dịch chi tiết
            result.GiaoDichChiTiet = _baoCaoDAL.GetChiTietGiaoDich(maNguoiDung, tuNgay, denNgay, filter.MaTaiKhoan);

            return result;
        }

        #region Export Logic

        /// <summary>
        /// Thực thi xuất file báo cáo theo định dạng yêu cầu (Excel, PDF hoặc CSV)
        /// </summary>
        public void ExportReport(BaoCaoDataDTO data, BaoCaoExportOptionsDTO options, string userFullName)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(options.FilePath))
            {
                throw new ArgumentException("Đường dẫn tệp xuất không được để trống.", nameof(options.FilePath));
            }

            string ext = Path.GetExtension(options.FilePath).ToLowerInvariant();
            switch (ext)
            {
                case ".xlsx":
                    ExportToExcel(data, options, userFullName);
                    break;
                case ".pdf":
                    ExportToPdf(data, options, userFullName);
                    break;
                case ".csv":
                    ExportToCsv(data, options, userFullName);
                    break;
                default:
                    // Theo định dạng thiết lập
                    if (options.DinhDang == "PDF")
                        ExportToPdf(data, options, userFullName);
                    else if (options.DinhDang == "CSV")
                        ExportToCsv(data, options, userFullName);
                    else
                        ExportToExcel(data, options, userFullName);
                    break;
            }
        }

        /// <summary>
        /// Xuất báo cáo chuẩn Excel (.xlsx) với ClosedXML
        /// </summary>
        public void ExportToExcel(BaoCaoDataDTO data, BaoCaoExportOptionsDTO options, string userFullName)
        {
            using (var wb = new XLWorkbook())
            {
                // Sheet 1: Tổng quan & Danh mục
                var ws = wb.Worksheets.Add("Tổng quan báo cáo");
                ws.ShowGridLines = true;

                // Header Banner
                ws.Range("A1:G1").Merge();
                ws.Cell("A1").Value = "BÁO CÁO TÀI CHÍNH CÁ NHÂN - FINOVA";
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 16;
                ws.Cell("A1").Style.Font.FontColor = XLColor.White;
                ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#E8472A");
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(1).Height = 35;

                // Metadata Info
                ws.Cell("A3").Value = "Người dùng:";
                ws.Cell("B3").Value = string.IsNullOrWhiteSpace(userFullName) ? "Người dùng Finova" : userFullName;
                ws.Cell("A4").Value = "Khoảng thời gian:";
                ws.Cell("B4").Value = $"{options.TuNgay:dd/MM/yyyy} - {options.DenNgay:dd/MM/yyyy}";
                ws.Cell("A5").Value = "Tài khoản lọc:";
                ws.Cell("B5").Value = options.TenTaiKhoan;
                ws.Cell("A6").Value = "Ngày xuất:";
                ws.Cell("B6").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                ws.Range("A3:A6").Style.Font.Bold = true;
                ws.Range("A3:A6").Style.Font.FontColor = XLColor.FromHtml("#555555");

                int currentRow = 8;

                // 1. Khối KPI Tổng quan
                if (options.BaoGomTongQuan)
                {
                    ws.Range($"A{currentRow}:D{currentRow}").Merge();
                    ws.Cell($"A{currentRow}").Value = "1. CHỈ SỐ TÀI CHÍNH TỔNG QUAN";
                    ws.Cell($"A{currentRow}").Style.Font.Bold = true;
                    ws.Cell($"A{currentRow}").Style.Font.FontSize = 13;
                    ws.Cell($"A{currentRow}").Style.Font.FontColor = XLColor.FromHtml("#E8472A");
                    currentRow++;

                    ws.Cell(currentRow, 1).Value = "Chỉ số";
                    ws.Cell(currentRow, 2).Value = "Giá trị";
                    ws.Cell(currentRow, 3).Value = "Kỳ trước";
                    ws.Cell(currentRow, 4).Value = "Thay đổi";
                    var headerRange = ws.Range(currentRow, 1, currentRow, 4);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF0ED");
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    currentRow++;

                    // Row Tong thu
                    ws.Cell(currentRow, 1).Value = "Tổng thu nhập";
                    ws.Cell(currentRow, 2).Value = data.TongQuan.TongThu;
                    ws.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 3).Value = data.TongQuan.TongThuKyTruoc;
                    ws.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 4).Value = data.TongQuan.ThayDoiThuText;
                    currentRow++;

                    // Row Tong chi
                    ws.Cell(currentRow, 1).Value = "Tổng chi tiêu";
                    ws.Cell(currentRow, 2).Value = data.TongQuan.TongChi;
                    ws.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 3).Value = data.TongQuan.TongChiKyTruoc;
                    ws.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 4).Value = data.TongQuan.ThayDoiChiText;
                    currentRow++;

                    // Row Chenh lech
                    ws.Cell(currentRow, 1).Value = "Tiết kiệm / Chênh lệch";
                    ws.Cell(currentRow, 2).Value = data.TongQuan.ChenhLech;
                    ws.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 3).Value = data.TongQuan.ChenhLechKyTruoc;
                    ws.Cell(currentRow, 3).Style.NumberFormat.Format = "#,##0 \"đ\"";
                    ws.Cell(currentRow, 4).Value = data.TongQuan.ThayDoiTietKiemText;
                    currentRow++;

                    // Row Ty le chi tieu
                    ws.Cell(currentRow, 1).Value = "Tỷ lệ chi tiêu";
                    ws.Cell(currentRow, 2).Value = $"{data.TongQuan.TyLeChiTieu:0.#}%";
                    ws.Cell(currentRow, 3).Value = "―";
                    ws.Cell(currentRow, 4).Value = "―";
                    currentRow++;

                    // Row So luong giao dich
                    ws.Cell(currentRow, 1).Value = "Tổng số giao dịch";
                    ws.Cell(currentRow, 2).Value = data.TongQuan.TongSoGiaoDich;
                    ws.Cell(currentRow, 3).Value = "―";
                    ws.Cell(currentRow, 4).Value = $"Thu: {data.TongQuan.SoGiaoDichThu} | Chi: {data.TongQuan.SoGiaoDichChi}";
                    currentRow++;

                    currentRow += 2; // khoảng cách
                }

                // 2. Khối Phân bổ theo danh mục & Ngân sách
                if ((options.BaoGomDanhMuc || options.BaoGomNganSach) && data.DanhMucList.Count > 0)
                {
                    ws.Range($"A{currentRow}:F{currentRow}").Merge();
                    ws.Cell($"A{currentRow}").Value = "2. CHI TIÊU THEO DANH MỤC & NGÂN SÁCH";
                    ws.Cell($"A{currentRow}").Style.Font.Bold = true;
                    ws.Cell($"A{currentRow}").Style.Font.FontSize = 13;
                    ws.Cell($"A{currentRow}").Style.Font.FontColor = XLColor.FromHtml("#E8472A");
                    currentRow++;

                    ws.Cell(currentRow, 1).Value = "Danh mục";
                    ws.Cell(currentRow, 2).Value = "Tổng chi (VNĐ)";
                    ws.Cell(currentRow, 3).Value = "% Chi tiêu";
                    ws.Cell(currentRow, 4).Value = "Số giao dịch";
                    if (options.BaoGomNganSach)
                    {
                        ws.Cell(currentRow, 5).Value = "Ngân sách";
                        ws.Cell(currentRow, 6).Value = "Trạng thái";
                    }

                    int categoryColumnCount = options.BaoGomNganSach ? 6 : 4;
                    var catHeaderRange = ws.Range(currentRow, 1, currentRow, categoryColumnCount);
                    catHeaderRange.Style.Font.Bold = true;
                    catHeaderRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF0ED");
                    catHeaderRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    currentRow++;

                    int startCatRow = currentRow;
                    foreach (var cat in data.DanhMucList)
                    {
                        ws.Cell(currentRow, 1).Value = $"{cat.BieuTuong} {cat.TenDanhMuc}";
                        ws.Cell(currentRow, 2).Value = cat.TongChi;
                        ws.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0 \"đ\"";
                        ws.Cell(currentRow, 3).Value = $"{cat.PhanTram:0.#}%";
                        ws.Cell(currentRow, 4).Value = cat.SoGiaoDich;
                        if (options.BaoGomNganSach)
                        {
                            ws.Cell(currentRow, 5).Value = cat.NganSach > 0 ? cat.NganSach : 0;
                            ws.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0 \"đ\"";
                            ws.Cell(currentRow, 6).Value = cat.TrangThaiText;
                        }
                        currentRow++;
                    }

                    ws.Range(startCatRow, 1, currentRow - 1, categoryColumnCount).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(startCatRow, 1, currentRow - 1, categoryColumnCount).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    currentRow += 2;
                }

                ws.Columns().AdjustToContents(10.0, 50.0);

                // Sheet 2: Danh sách giao dịch chi tiết (nếu người dùng chọn)
                if (options.BaoGomGiaoDich && data.GiaoDichChiTiet.Count > 0)
                {
                    var wsTx = wb.Worksheets.Add("Giao dịch chi tiết");
                    wsTx.ShowGridLines = true;

                    wsTx.Range("A1:G1").Merge();
                    wsTx.Cell("A1").Value = "DANH SÁCH GIAO DỊCH CHI TIẾT TRONG KỲ";
                    wsTx.Cell("A1").Style.Font.Bold = true;
                    wsTx.Cell("A1").Style.Font.FontSize = 14;
                    wsTx.Cell("A1").Style.Font.FontColor = XLColor.White;
                    wsTx.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#E8472A");
                    wsTx.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    wsTx.Row(1).Height = 30;

                    int txRow = 3;
                    wsTx.Cell(txRow, 1).Value = "STT";
                    wsTx.Cell(txRow, 2).Value = "Ngày giao dịch";
                    wsTx.Cell(txRow, 3).Value = "Loại";
                    wsTx.Cell(txRow, 4).Value = "Danh mục";
                    wsTx.Cell(txRow, 5).Value = "Tài khoản";
                    wsTx.Cell(txRow, 6).Value = "Số tiền";
                    wsTx.Cell(txRow, 7).Value = "Ghi chú / Nội dung";

                    var txHeaderRange = wsTx.Range(txRow, 1, txRow, 7);
                    txHeaderRange.Style.Font.Bold = true;
                    txHeaderRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF0ED");
                    txHeaderRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    txRow++;

                    int stt = 1;
                    foreach (var tx in data.GiaoDichChiTiet)
                    {
                        wsTx.Cell(txRow, 1).Value = stt++;
                        wsTx.Cell(txRow, 2).Value = tx.NgayGiaoDich.ToString("dd/MM/yyyy HH:mm");
                        wsTx.Cell(txRow, 3).Value = tx.LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu";
                        wsTx.Cell(txRow, 3).Style.Font.FontColor = tx.LoaiGiaoDich == "THU" ? XLColor.FromHtml("#16A34A") : XLColor.FromHtml("#DC2626");
                        wsTx.Cell(txRow, 4).Value = tx.TenDanhMuc;
                        wsTx.Cell(txRow, 5).Value = tx.TenTaiKhoan;
                        wsTx.Cell(txRow, 6).Value = tx.SoTien;
                        wsTx.Cell(txRow, 6).Style.NumberFormat.Format = "#,##0 \"đ\"";
                        wsTx.Cell(txRow, 7).Value = tx.NoiDung ?? "";
                        txRow++;
                    }

                    wsTx.Range(4, 1, txRow - 1, 7).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    wsTx.Range(4, 1, txRow - 1, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    wsTx.Columns().AdjustToContents(8.0, 50.0);
                }

                // Ghi file ra ổ đĩa
                string dir = Path.GetDirectoryName(options.FilePath) ?? "";
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                wb.SaveAs(options.FilePath);
            }
        }

        /// <summary>
        /// Xuất báo cáo dạng CSV với UTF-8 BOM
        /// </summary>
        public void ExportToCsv(BaoCaoDataDTO data, BaoCaoExportOptionsDTO options, string userFullName)
        {
            var sb = new StringBuilder();

            // Header info
            sb.AppendLine("BÁO CÁO TÀI CHÍNH CÁ NHÂN - FINOVA");
            sb.AppendLine($"Người lập:,\"{EscapeCsv(userFullName)}\"");
            sb.AppendLine($"Khoảng thời gian:,\"{options.TuNgay:dd/MM/yyyy} - {options.DenNgay:dd/MM/yyyy}\"");
            sb.AppendLine($"Tài khoản:,\"{EscapeCsv(options.TenTaiKhoan)}\"");
            sb.AppendLine($"Ngày xuất:,\"{DateTime.Now:dd/MM/yyyy HH:mm:ss}\"");
            sb.AppendLine();

            // KPI
            if (options.BaoGomTongQuan)
            {
                sb.AppendLine("--- 1. CHỈ SỐ TỔNG QUAN ---");
                sb.AppendLine("Chỉ số,Giá trị (VNĐ),Kỳ trước (VNĐ),Thay đổi");
                sb.AppendLine($"Tổng thu nhập,{data.TongQuan.TongThu:0},{data.TongQuan.TongThuKyTruoc:0},\"{data.TongQuan.ThayDoiThuText}\"");
                sb.AppendLine($"Tổng chi tiêu,{data.TongQuan.TongChi:0},{data.TongQuan.TongChiKyTruoc:0},\"{data.TongQuan.ThayDoiChiText}\"");
                sb.AppendLine($"Tiết kiệm / Chênh lệch,{data.TongQuan.ChenhLech:0},{data.TongQuan.ChenhLechKyTruoc:0},\"{data.TongQuan.ThayDoiTietKiemText}\"");
                sb.AppendLine($"Tỷ lệ chi tiêu,\"{data.TongQuan.TyLeChiTieu:0.#}%\",―,―");
                sb.AppendLine($"Tổng số giao dịch,{data.TongQuan.TongSoGiaoDich},―,\"Thu: {data.TongQuan.SoGiaoDichThu} | Chi: {data.TongQuan.SoGiaoDichChi}\"");
                sb.AppendLine();
            }

            // Categories
            if ((options.BaoGomDanhMuc || options.BaoGomNganSach) && data.DanhMucList.Count > 0)
            {
                sb.AppendLine("--- 2. PHÂN BỔ CHI TIÊU THEO DANH MỤC ---");
                sb.AppendLine(options.BaoGomNganSach
                    ? "Danh mục,Tổng chi (VNĐ),Tỷ lệ (%),Số giao dịch,Ngân sách (VNĐ),Trạng thái"
                    : "Danh mục,Tổng chi (VNĐ),Tỷ lệ (%),Số giao dịch");
                foreach (var cat in data.DanhMucList)
                {
                    string row = $"\"{EscapeCsv(cat.TenDanhMuc)}\",{cat.TongChi:0},{cat.PhanTram:0.#},{cat.SoGiaoDich}";
                    if (options.BaoGomNganSach) row += $",{cat.NganSach:0},\"{cat.TrangThaiText}\"";
                    sb.AppendLine(row);
                }
                sb.AppendLine();
            }

            // Transactions
            if (options.BaoGomGiaoDich && data.GiaoDichChiTiet.Count > 0)
            {
                sb.AppendLine("--- 3. DANH SÁCH GIAO DỊCH CHI TIẾT ---");
                sb.AppendLine("STT,Ngày giao dịch,Loại,Danh mục,Tài khoản,Số tiền (VNĐ),Ghi chú");
                int stt = 1;
                foreach (var tx in data.GiaoDichChiTiet)
                {
                    string loai = tx.LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu";
                    sb.AppendLine($"{stt++},\"{tx.NgayGiaoDich:dd/MM/yyyy HH:mm}\",\"{loai}\",\"{EscapeCsv(tx.TenDanhMuc)}\",\"{EscapeCsv(tx.TenTaiKhoan)}\",{tx.SoTien:0},\"{EscapeCsv(tx.NoiDung ?? "")}\"");
                }
            }

            string dir = Path.GetDirectoryName(options.FilePath) ?? "";
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // UTF-8 with BOM
            File.WriteAllText(options.FilePath, sb.ToString(), new UTF8Encoding(true));
        }

        private static string EscapeCsv(string val)
        {
            if (string.IsNullOrEmpty(val)) return "";
            if (val[0] is '=' or '+' or '-' or '@') val = "'" + val;
            return val.Replace("\"", "\"\"");
        }

        /// <summary>
        /// Xuất báo cáo định dạng PDF với PdfSharpCore
        /// </summary>
        public void ExportToPdf(BaoCaoDataDTO data, BaoCaoExportOptionsDTO options, string userFullName)
        {
            var doc = new PdfDocument();
            doc.Info.Title = "Báo cáo tài chính cá nhân - Finova";
            doc.Info.Author = "Finova Financial Assistant";

            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);

            var titleFont = new XFont("Arial", 16, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 12, XFontStyle.Bold);
            var subFont = new XFont("Arial", 10, XFontStyle.Regular);
            var boldFont = new XFont("Arial", 10, XFontStyle.Bold);
            var smallFont = new XFont("Arial", 8.5, XFontStyle.Regular);

            var brandBrush = new XSolidBrush(XColor.FromArgb(232, 71, 42)); // #E8472A
            var darkBrush = new XSolidBrush(XColor.FromArgb(40, 40, 40));
            var grayBrush = new XSolidBrush(XColor.FromArgb(120, 120, 120));
            var greenBrush = new XSolidBrush(XColor.FromArgb(22, 163, 74));
            var redBrush = new XSolidBrush(XColor.FromArgb(220, 38, 38));

            double margin = 40;
            double y = 40;
            double pageWidth = page.Width.Point;
            double contentWidth = pageWidth - (margin * 2);

            // Title Box
            gfx.DrawRectangle(brandBrush, margin, y, contentWidth, 40);
            gfx.DrawString("BÁO CÁO TÀI CHÍNH CÁ NHÂN - FINOVA", titleFont, XBrushes.White,
                new XRect(margin, y, contentWidth, 40), XStringFormats.Center);
            y += 55;

            // Metadata
            gfx.DrawString($"Người dùng: {userFullName}", boldFont, darkBrush, margin, y);
            gfx.DrawString($"Khoảng thời gian: {options.TuNgay:dd/MM/yyyy} - {options.DenNgay:dd/MM/yyyy}", subFont, darkBrush, margin + 250, y);
            y += 18;
            gfx.DrawString($"Tài khoản: {options.TenTaiKhoan}", subFont, grayBrush, margin, y);
            gfx.DrawString($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", subFont, grayBrush, margin + 250, y);
            y += 25;

            // Separator
            gfx.DrawLine(new XPen(XColor.FromArgb(220, 220, 220), 1), margin, y, margin + contentWidth, y);
            y += 15;

            // 1. KPI Summary
            if (options.BaoGomTongQuan)
            {
                gfx.DrawString("1. TỔNG QUAN TÀI CHÍNH", headerFont, brandBrush, margin, y);
                y += 18;

                // KPI Table Headers
                double col1 = 160, col2 = 120, col3 = 120;
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(255, 240, 237)), margin, y, contentWidth, 20);
                gfx.DrawString("Chỉ số", boldFont, darkBrush, margin + 5, y + 14);
                gfx.DrawString("Kỳ này", boldFont, darkBrush, margin + col1, y + 14);
                gfx.DrawString("Kỳ trước", boldFont, darkBrush, margin + col1 + col2, y + 14);
                gfx.DrawString("Thay đổi", boldFont, darkBrush, margin + col1 + col2 + col3, y + 14);
                y += 24;

                // Rows
                void DrawKpiRow(string label, string curVal, string prevVal, string change, XBrush curBrush)
                {
                    gfx.DrawString(label, subFont, darkBrush, margin + 5, y + 12);
                    gfx.DrawString(curVal, boldFont, curBrush, margin + col1, y + 12);
                    gfx.DrawString(prevVal, subFont, grayBrush, margin + col1 + col2, y + 12);
                    gfx.DrawString(change, smallFont, darkBrush, margin + col1 + col2 + col3, y + 12);
                    gfx.DrawLine(new XPen(XColor.FromArgb(240, 240, 240), 0.5), margin, y + 16, margin + contentWidth, y + 16);
                    y += 18;
                }

                DrawKpiRow("Tổng thu nhập", $"{data.TongQuan.TongThu:N0} đ", $"{data.TongQuan.TongThuKyTruoc:N0} đ", data.TongQuan.ThayDoiThuText, greenBrush);
                DrawKpiRow("Tổng chi tiêu", $"{data.TongQuan.TongChi:N0} đ", $"{data.TongQuan.TongChiKyTruoc:N0} đ", data.TongQuan.ThayDoiChiText, redBrush);
                DrawKpiRow("Tiết kiệm / Chênh lệch", $"{data.TongQuan.ChenhLech:N0} đ", $"{data.TongQuan.ChenhLechKyTruoc:N0} đ", data.TongQuan.ThayDoiTietKiemText, brandBrush);
                DrawKpiRow("Tỷ lệ chi tiêu", $"{data.TongQuan.TyLeChiTieu:0.#}%", "―", "―", darkBrush);
                DrawKpiRow("Số lượng giao dịch", $"{data.TongQuan.TongSoGiaoDich}", "―", $"Thu: {data.TongQuan.SoGiaoDichThu} | Chi: {data.TongQuan.SoGiaoDichChi}", darkBrush);

                y += 15;
            }

            // 2. Categories
            if ((options.BaoGomDanhMuc || options.BaoGomNganSach) && data.DanhMucList.Count > 0)
            {
                gfx.DrawString("2. CHI TIÊU THEO DANH MỤC", headerFont, brandBrush, margin, y);
                y += 18;

                double c1 = 140, c2 = 90, c3 = 60, c4 = 60, c5 = 90;
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(255, 240, 237)), margin, y, contentWidth, 20);
                gfx.DrawString("Danh mục", boldFont, darkBrush, margin + 5, y + 14);
                gfx.DrawString("Tổng chi", boldFont, darkBrush, margin + c1, y + 14);
                gfx.DrawString("Tỷ lệ", boldFont, darkBrush, margin + c1 + c2, y + 14);
                gfx.DrawString("Số GD", boldFont, darkBrush, margin + c1 + c2 + c3, y + 14);
                if (options.BaoGomNganSach)
                {
                    gfx.DrawString("Ngân sách", boldFont, darkBrush, margin + c1 + c2 + c3 + c4, y + 14);
                    gfx.DrawString("Trạng thái", boldFont, darkBrush, margin + c1 + c2 + c3 + c4 + c5, y + 14);
                }
                y += 24;

                foreach (var cat in data.DanhMucList)
                {
                    if (y > page.Height.Point - 60)
                    {
                        page = doc.AddPage();
                        page.Size = PdfSharpCore.PageSize.A4;
                        gfx = XGraphics.FromPdfPage(page);
                        y = 40;
                    }

                    gfx.DrawString(cat.TenDanhMuc, subFont, darkBrush, margin + 5, y + 12);
                    gfx.DrawString($"{cat.TongChi:N0} đ", boldFont, darkBrush, margin + c1, y + 12);
                    gfx.DrawString($"{cat.PhanTram:0.#}%", subFont, darkBrush, margin + c1 + c2, y + 12);
                    gfx.DrawString($"{cat.SoGiaoDich}", subFont, darkBrush, margin + c1 + c2 + c3, y + 12);
                    if (options.BaoGomNganSach)
                    {
                        gfx.DrawString(cat.NganSach > 0 ? $"{cat.NganSach:N0} đ" : "―", subFont, grayBrush, margin + c1 + c2 + c3 + c4, y + 12);
                        gfx.DrawString(cat.TrangThaiText, smallFont, darkBrush, margin + c1 + c2 + c3 + c4 + c5, y + 12);
                    }
                    gfx.DrawLine(new XPen(XColor.FromArgb(240, 240, 240), 0.5), margin, y + 16, margin + contentWidth, y + 16);
                    y += 18;
                }

                y += 15;
            }

            if (options.BaoGomGiaoDich && data.GiaoDichChiTiet.Count > 0)
            {
                page = doc.AddPage();
                page.Size = PdfSharpCore.PageSize.A4;
                gfx = XGraphics.FromPdfPage(page);
                y = 40;
                gfx.DrawString("3. DANH SÁCH GIAO DỊCH CHI TIẾT", headerFont, brandBrush, margin, y);
                y += 22;
                foreach (var tx in data.GiaoDichChiTiet)
                {
                    if (y > page.Height.Point - 45)
                    {
                        page = doc.AddPage();
                        page.Size = PdfSharpCore.PageSize.A4;
                        gfx = XGraphics.FromPdfPage(page);
                        y = 35;
                    }
                    string line = $"{tx.NgayGiaoDich:dd/MM/yyyy} | {(tx.LoaiGiaoDich == "THU" ? "Thu" : "Chi")} | {tx.TenDanhMuc} | {tx.SoTien:N0} đ";
                    gfx.DrawString(line, smallFont, darkBrush, margin, y);
                    y += 14;
                }
            }

            // Footer
            gfx.DrawString("Tạo tự động bởi Finova - Ứng dụng quản lý tài chính cá nhân", smallFont, grayBrush,
                new XRect(margin, page.Height.Point - 30, contentWidth, 20), XStringFormats.Center);

            string dir = Path.GetDirectoryName(options.FilePath) ?? "";
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            doc.Save(options.FilePath);
        }

        #endregion
    }
}
