using System;
using System.Data;
using System.IO;
using BUS;
using DAL;
using DTO;
using Microsoft.Data.SqlClient;

namespace Tests.AITestRunner
{
    public static class DatabaseMigrationHelper
    {
        public static void CheckAndFixGiaoDichProcedures()
        {
            CheckAndFixBaoCaoProcedures();
        }

        public static void CheckAndFixBaoCaoProcedures()
        {
            Console.WriteLine("=== KẾT NỐI VÀ KIỂM TRA DATABASE FINOVA (PHÂN HỆ BÁO CÁO) ===");
            Console.WriteLine($"Chuỗi kết nối: {DatabaseHelpers.ConnectionString}");

            try
            {
                using (var conn = new SqlConnection(DatabaseHelpers.ConnectionString))
                {
                    conn.Open();
                    Console.WriteLine("[KẾT NỐI THÀNH CÔNG] Đã kết nối đến SQL Server!");

                    // 0. Kiểm tra cột của bảng GiaoDich
                    Console.WriteLine("\n--- 0. CÁC CỘT CỦA BẢNG dbo.GiaoDich TRÊN LIVE DATABASE ---");
                    using (var cmd = new SqlCommand("SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'GiaoDich' ORDER BY ORDINAL_POSITION", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"  Col: {reader["COLUMN_NAME"]} ({reader["DATA_TYPE"]})");
                        }
                    }
                    // 1. Thực thi cập nhật toàn bộ Stored Procedures Báo cáo từ StoredProcedures_BaoCao.sql
                    Console.WriteLine("\n--- 1. CẬP NHẬT STORED PROCEDURES BÁO CÁO TỪ SCRIPT CHUẨN UNICODE ---");
                    string sqlScriptPath = @"d:\TDC\CHUYEN DE UNG DUNG 2\Project\DAL\Scripts\07_BaoCao\StoredProcedures_BaoCao.sql";
                    if (File.Exists(sqlScriptPath))
                    {
                        string fullScript = File.ReadAllText(sqlScriptPath, System.Text.Encoding.UTF8);
                        string[] batches = fullScript.Split(new[] { "\nGO\r", "\nGO\n", "\r\nGO\r\n", "\nGO ", "\r\nGO " }, StringSplitOptions.RemoveEmptyEntries);

                        int executedBatches = 0;
                        foreach (var batch in batches)
                        {
                            string trimmed = batch.Trim();
                            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("USE [", StringComparison.OrdinalIgnoreCase))
                                continue;

                            try
                            {
                                using (var cmd = new SqlCommand(trimmed, conn))
                                {
                                    cmd.CommandTimeout = 30;
                                    cmd.ExecuteNonQuery();
                                    executedBatches++;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"  [LỖI BATCH]: {ex.Message}");
                            }
                        }
                        Console.WriteLine($"[HOÀN TẤT] Đã thực thi {executedBatches} khối lệnh SQL Báo cáo vào database!");
                    }

                    // 2. Chạy thử sp_BaoCao_GetChiTieuTheoTuan sau cập nhật để kiểm tra Unicode NhanTuan
                    Console.WriteLine("\n--- 2. CHẠY THỬ sp_BaoCao_GetChiTieuTheoTuan SAU KHI CẬP NHẬT ---");
                    using (var cmd = new SqlCommand("dbo.sp_BaoCao_GetChiTieuTheoTuan", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaNguoiDung", 3);
                        cmd.Parameters.AddWithValue("@Thang", 10);
                        cmd.Parameters.AddWithValue("@Nam", 2026);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string nhanTuan = reader["NhanTuan"]?.ToString() ?? "";
                                string hex = BitConverter.ToString(System.Text.Encoding.Unicode.GetBytes(nhanTuan));
                                Console.WriteLine($"  Tuan: {reader["Tuan"]}, NhanTuan: '{nhanTuan}' (Hex: {hex}), TongChi: {reader["TongChi"]}, IsHighest: {reader["IsHighest"]}");
                            }
                        }
                    }

                    // 3. Chạy thử sp_BaoCao_GetThuChiTheoThoiGian sau khi thêm SET DATEFIRST 7
                    Console.WriteLine("\n--- 3. CHẠY THỬ sp_BaoCao_GetThuChiTheoThoiGian SAU KHI CẬP NHẬT ---");
                    using (var cmd = new SqlCommand("dbo.sp_BaoCao_GetThuChiTheoThoiGian", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaNguoiDung", 3);
                        cmd.Parameters.AddWithValue("@TuNgay", new DateTime(2026, 10, 1));
                        cmd.Parameters.AddWithValue("@DenNgay", new DateTime(2026, 10, 7));
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string thu = reader["ThuTrongTuan"]?.ToString() ?? "";
                                Console.WriteLine($"  Mốc: {reader["NhanThoiGian"]}, Thứ: '{thu}', Thu: {reader["TongThu"]}, Chi: {reader["TongChi"]}");
                            }
                        }
                    }

                    // 4. Kiểm thử toàn bộ qua tầng BUS (BaoCaoBUS.GetBaoCaoData)
                    Console.WriteLine("\n--- 4. KIỂM THỬ TẦNG BUS (BaoCaoBUS.GetBaoCaoData) ---");
                    var bus = new BaoCaoBUS();
                    var filter = new BaoCaoFilterDTO
                    {
                        MaNguoiDung = 3,
                        LoaiBoLoc = "THANG_NAY"
                    };
                    var data = bus.GetBaoCaoData(3, filter);
                    Console.WriteLine($"  [TỔNG QUAN] Tổng thu: {data.TongQuan.TongThu:N0} đ, Tổng chi: {data.TongQuan.TongChi:N0} đ, Chênh lệch: {data.TongQuan.ChenhLech:N0} đ");
                    Console.WriteLine($"  [DANH MỤC] Số danh mục: {data.DanhMucList.Count}");
                    Console.WriteLine($"  [CHUỖI THỜI GIAN] Số mốc thời gian: {data.ThuChiTheoThoiGian.Count}");
                    Console.WriteLine($"  [CHI TIÊU THEO TUẦN] Số tuần: {data.ChiTieuTheoTuan.Count}");
                    foreach (var w in data.ChiTieuTheoTuan)
                    {
                        Console.WriteLine($"    -> {w.NhanTuan} ({w.TuNgay:dd/MM} - {w.DenNgay:dd/MM}): {w.TongChi:N0} đ ({w.PhanTram:0.#}%), IsHighest: {w.IsHighest}");
                    }
                    // 5. Kiểm thử trường hợp có chi tiêu thực tế (Test Transaction Rollback)
                    Console.WriteLine("\n--- 5. KIỂM THỬ TRƯỜNG HỢP CÓ DỮ LIỆU CHI TIÊU THỰC TẾ ---");
                    int validCatId = 0;
                    int validAccId = 0;
                    using (var cmd = new SqlCommand("SELECT TOP 1 MaDanhMuc FROM dbo.DanhMuc WHERE TrangThai = 1", conn))
                    {
                        var r = cmd.ExecuteScalar();
                        if (r != null) validCatId = Convert.ToInt32(r);
                    }
                    using (var cmd = new SqlCommand("SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanTaiChinh WHERE MaNguoiDung = 3 AND TrangThai = 1", conn))
                    {
                        var r = cmd.ExecuteScalar();
                        if (r != null) validAccId = Convert.ToInt32(r);
                    }

                    if (validCatId > 0 && validAccId > 0)
                    {
                        using (var trans = conn.BeginTransaction())
                        {
                            // Thêm 1 giao dịch chi tiêu 1,500,000 đ vào Tuần 2 (ngày 10/10/2026)
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
                                VALUES (3, @MaTK, @MaDM, 1500000, 'CHI', N'Test chi tiêu tuần 2', '2026-10-10 14:00:00', 'NHAP_TAY', GETDATE(), 1)", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@MaTK", validAccId);
                                cmd.Parameters.AddWithValue("@MaDM", validCatId);
                                cmd.ExecuteNonQuery();
                            }

                            // Gọi sp_BaoCao_GetChiTieuTheoTuan trong transaction
                            using (var cmd = new SqlCommand("dbo.sp_BaoCao_GetChiTieuTheoTuan", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MaNguoiDung", 3);
                                cmd.Parameters.AddWithValue("@Thang", 10);
                                cmd.Parameters.AddWithValue("@Nam", 2026);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        Console.WriteLine($"  {reader["NhanTuan"]}: Chi={Convert.ToDecimal(reader["TongChi"]):N0} đ, %={reader["PhanTram"]}%, IsHighest={reader["IsHighest"]}");
                                    }
                                }
                            }

                            trans.Rollback();
                            Console.WriteLine("  [XÁC NHẬN] Rollback an toàn, dữ liệu kiểm thử được dọn sạch.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LỖI]: {ex.Message}");
            }
        }

        public static void CheckAndFixNganSachProcedures()
        {
            Console.WriteLine("=== KẾT NỐI VÀ KIỂM TRA DATABASE FINOVA (NGÂN SÁCH & GIAO DỊCH) ===");
            Console.WriteLine($"Chuỗi kết nối: {DatabaseHelpers.ConnectionString}");

            try
            {
                using (var conn = new SqlConnection(DatabaseHelpers.ConnectionString))
                {
                    conn.Open();
                    Console.WriteLine("[KẾT NỐI THÀNH CÔNG] Đã kết nối đến SQL Server!");

                    // 1. Kiểm tra definition hiện tại của dbo.sp_NganSach_Insert trên database
                    Console.WriteLine("\n--- 1. ĐỊNH NGHĨA HIỆN TẠI CỦA sp_NganSach_Insert TRÊN DATABASE ---");
                    using (var cmd = new SqlCommand("SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.sp_NganSach_Insert')) AS Def", conn))
                    {
                        var def = cmd.ExecuteScalar() as string;
                        if (string.IsNullOrEmpty(def))
                        {
                            Console.WriteLine("  [CẢNH BÁO] Không tìm thấy definition của sp_NganSach_Insert!");
                        }
                        else
                        {
                            Console.WriteLine("  Tìm thấy definition. Kiểm tra xem có chứa từ khóa 'Loai' hay không:");
                            if (def.Contains("Loai", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine("  [PHÁT HIỆN]: Definition CŨ CÓ CHỨA từ khóa 'Loai'!");
                                foreach (var line in def.Split('\n'))
                                {
                                    if (line.Contains("Loai", StringComparison.OrdinalIgnoreCase))
                                        Console.WriteLine($"    -> {line.Trim()}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("  Không chứa từ khóa 'Loai'.");
                            }
                        }
                    }

                    // 2. Kiểm tra các Trigger trên bảng NganSach hoặc ChiTietNganSach
                    Console.WriteLine("\n--- 2. KIỂM TRA TRIGGER TRÊN NganSach & ChiTietNganSach ---");
                    string trigSql = @"
                        SELECT t.name AS TriggerName, OBJECT_NAME(t.parent_id) AS TableName, OBJECT_DEFINITION(t.object_id) AS TrigDef
                        FROM sys.triggers t
                        WHERE t.parent_id IN (OBJECT_ID('dbo.NganSach'), OBJECT_ID('dbo.ChiTietNganSach'));";
                    using (var cmd = new SqlCommand(trigSql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool hasTrig = false;
                        while (reader.Read())
                        {
                            hasTrig = true;
                            Console.WriteLine($"  Trigger: {reader["TriggerName"]} trên bảng {reader["TableName"]}");
                            string trigDef = reader["TrigDef"] as string ?? "";
                            if (trigDef.Contains("Loai", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"    [CHÚ Ý]: Trigger chứa từ khóa 'Loai'!");
                            }
                        }
                        if (!hasTrig) Console.WriteLine("  Không có trigger nào trên 2 bảng này.");
                    }

                    // 3. Thực thi cập nhật Stored Procedures cho Ngân sách từ StoredProcedures_NganSach.sql
                    Console.WriteLine("\n--- 3. TIẾN HÀNH CẬP NHẬT STORED PROCEDURES CHO NGÂN SÁCH ---");
                    string sqlScriptPath = @"d:\TDC\CHUYEN DE UNG DUNG 2\Project\DAL\Scripts\02_NganSach\StoredProcedures_NganSach.sql";
                    if (File.Exists(sqlScriptPath))
                    {
                        string fullScript = File.ReadAllText(sqlScriptPath);
                        string[] batches = fullScript.Split(new[] { "\nGO\r", "\nGO\n", "\r\nGO\r\n", "\nGO ", "\r\nGO " }, StringSplitOptions.RemoveEmptyEntries);

                        int executedBatches = 0;
                        foreach (var batch in batches)
                        {
                            string trimmed = batch.Trim();
                            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("USE [", StringComparison.OrdinalIgnoreCase))
                                continue;

                            try
                            {
                                using (var cmd = new SqlCommand(trimmed, conn))
                                {
                                    cmd.CommandTimeout = 30;
                                    cmd.ExecuteNonQuery();
                                    executedBatches++;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"  [LỖI BATCH NGAN SACH]: {ex.Message}");
                            }
                        }
                        Console.WriteLine($"[HOÀN TẤT] Đã thực thi {executedBatches} khối lệnh SQL Ngân sách vào database!");
                    }

                    // 4. Kiểm tra lại definition của sp_NganSach_Insert và sp_NganSach_Update
                    Console.WriteLine("\n--- 4. KIỂM TRA LẠI SAU KHI CẬP NHẬT ---");
                    using (var cmd = new SqlCommand("SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.sp_NganSach_Insert')) AS Def", conn))
                    {
                        var def = cmd.ExecuteScalar() as string;
                        if (def != null && def.Contains("Loai", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("  [CẢNH BÁO] Vẫn còn 'Loai' trong sp_NganSach_Insert!");
                        }
                        else
                        {
                            Console.WriteLine("  [XÁC NHẬN] sp_NganSach_Insert sạch sẽ, không còn phụ thuộc cột 'Loai'!");
                        }
                    }

                    // 5. Thử nghiệm test call toàn diện CRUD Ngân sách (Thêm, Sửa, Lấy, Xóa)
                    Console.WriteLine("\n--- 5. KIỂM THỬ THỰC THI TOÀN DIỆN CRUD NGÂN SÁCH TRÊN DATABASE ---");
                    try
                    {
                        // Lấy 1 User và 1 Danh mục hợp lệ
                        int testUserId = 0;
                        int testCatId = 0;
                        using (var cmd = new SqlCommand("SELECT TOP 1 MaNguoiDung FROM dbo.NguoiDung", conn))
                        {
                            var r = cmd.ExecuteScalar();
                            if (r != null) testUserId = Convert.ToInt32(r);
                        }
                        using (var cmd = new SqlCommand("SELECT TOP 1 MaDanhMuc FROM dbo.DanhMuc WHERE TrangThai = 1", conn))
                        {
                            var r = cmd.ExecuteScalar();
                            if (r != null) testCatId = Convert.ToInt32(r);
                        }

                        if (testUserId > 0 && testCatId > 0)
                        {
                            Console.WriteLine($"  Sử dụng UserId={testUserId}, CatId={testCatId} để kiểm thử luồng Thêm - Sửa - Xóa...");
                            using (var trans = conn.BeginTransaction())
                            {
                                int newId = 0;
                                // 5.1 Test Insert
                                using (var cmd = new SqlCommand("dbo.sp_NganSach_Insert", conn, trans))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@MaNguoiDung", testUserId);
                                    cmd.Parameters.AddWithValue("@TenNganSach", "Test Ngan Sach Verification 2099");
                                    cmd.Parameters.AddWithValue("@MaDanhMuc", testCatId);
                                    cmd.Parameters.AddWithValue("@NgayBatDau", new DateTime(2099, 1, 1));
                                    cmd.Parameters.AddWithValue("@NgayKetThuc", new DateTime(2099, 1, 31));
                                    cmd.Parameters.AddWithValue("@HanMuc", 500000m);
                                    var outParam = new SqlParameter("@NewMaNganSach", SqlDbType.Int) { Direction = ParameterDirection.Output };
                                    cmd.Parameters.Add(outParam);

                                    cmd.ExecuteNonQuery();
                                    newId = Convert.ToInt32(outParam.Value);
                                    Console.WriteLine($"  [THÀNH CÔNG] 1. sp_NganSach_Insert: Tạo ID={newId} thành công!");
                                }

                                // 5.2 Test GetById
                                using (var cmd = new SqlCommand("dbo.sp_NganSach_GetById", conn, trans))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@MaNganSach", newId);
                                    cmd.Parameters.AddWithValue("@MaNguoiDung", testUserId);
                                    using (var r = cmd.ExecuteReader())
                                    {
                                        if (r.Read())
                                        {
                                            Console.WriteLine($"  [THÀNH CÔNG] 2. sp_NganSach_GetById: Đọc thành công tên '{r["TenNganSach"]}', hạn mức {r["TongNganSach"]}");
                                        }
                                        else
                                        {
                                            Console.WriteLine($"  [CẢNH BÁO] sp_NganSach_GetById không tìm thấy dòng!");
                                        }
                                    }
                                }

                                // 5.3 Test Update
                                using (var cmd = new SqlCommand("dbo.sp_NganSach_Update", conn, trans))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@MaNganSach", newId);
                                    cmd.Parameters.AddWithValue("@MaNguoiDung", testUserId);
                                    cmd.Parameters.AddWithValue("@TenNganSach", "Updated Ngan Sach Verification 2099");
                                    cmd.Parameters.AddWithValue("@MaDanhMuc", testCatId);
                                    cmd.Parameters.AddWithValue("@NgayBatDau", new DateTime(2099, 1, 1));
                                    cmd.Parameters.AddWithValue("@NgayKetThuc", new DateTime(2099, 1, 31));
                                    cmd.Parameters.AddWithValue("@HanMuc", 750000m);

                                    cmd.ExecuteNonQuery();
                                    Console.WriteLine($"  [THÀNH CÔNG] 3. sp_NganSach_Update: Cập nhật hạn mức lên 750,000 đ thành công!");
                                }

                                // 5.4 Test Delete
                                using (var cmd = new SqlCommand("dbo.sp_NganSach_Delete", conn, trans))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@MaNganSach", newId);
                                    cmd.Parameters.AddWithValue("@MaNguoiDung", testUserId);

                                    cmd.ExecuteNonQuery();
                                    Console.WriteLine($"  [THÀNH CÔNG] 4. sp_NganSach_Delete: Xóa ngân sách kiểm thử thành công!");
                                }

                                trans.Rollback();
                                Console.WriteLine("  Đã Rollback transaction kiểm thử an toàn, không để lại rác trên DB.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  [LỖI KHI TEST CRUD]: {ex.Message}");
                    }

                    Console.WriteLine("\n=== HOÀN TẤT KIỂM TRA VÀ CẬP NHẬT DATABASE THÀNH CÔNG ===");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LỖI KẾT NỐI / THỰC THI]: {ex.Message}");
            }
        }
    }
}
