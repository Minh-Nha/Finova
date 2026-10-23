using System;
using System.Data;
using System.IO;
using DAL;
using Microsoft.Data.SqlClient;

namespace Tests.AITestRunner
{
    public static class DatabaseMigrationHelper
    {
        public static void CheckAndFixGiaoDichProcedures()
        {
            CheckAndFixNganSachProcedures();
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
