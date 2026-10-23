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
            Console.WriteLine("=== KẾT NỐI VÀ KIỂM TRA DATABASE FINOVA ===");
            Console.WriteLine($"Chuỗi kết nối: {DatabaseHelpers.ConnectionString}");

            try
            {
                using (var conn = new SqlConnection(DatabaseHelpers.ConnectionString))
                {
                    conn.Open();
                    Console.WriteLine("[KẾT NỐI THÀNH CÔNG] Đã kết nối đến SQL Server!");

                    // 1. Kiểm tra tham số hiện tại của dbo.sp_GiaoDich_Insert
                    Console.WriteLine("\n--- 1. DANH SÁCH THAM SỐ HIỆN TẠI CỦA sp_GiaoDich_Insert TRÊN DATABASE ---");
                    string checkSql = @"
                        SELECT p.name AS ParameterName, TYPE_NAME(p.user_type_id) AS TypeName, p.max_length, p.is_output
                        FROM sys.parameters p
                        WHERE p.object_id = OBJECT_ID('dbo.sp_GiaoDich_Insert')
                        ORDER BY p.parameter_id;";

                    using (var cmd = new SqlCommand(checkSql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        bool hasRows = false;
                        while (reader.Read())
                        {
                            hasRows = true;
                            Console.WriteLine($"  Parameter: {reader["ParameterName"]} ({reader["TypeName"]})");
                        }
                        if (!hasRows)
                        {
                            Console.WriteLine("  [CẢNH BÁO] Không tìm thấy Stored Procedure dbo.sp_GiaoDich_Insert trên database!");
                        }
                    }

                    // 2. Chạy cập nhật Stored Procedures cho GiaoDich
                    Console.WriteLine("\n--- 2. TIẾN HÀNH CẬP NHẬT / FIX CÁC STORED PROCEDURES CHO GIAO DỊCH ---");
                    string sqlScriptPath = @"d:\TDC\CHUYEN DE UNG DUNG 2\Project\DAL\Scripts\03_GiaoDich\StoredProcedures_GiaoDich.sql";
                    if (File.Exists(sqlScriptPath))
                    {
                        string fullScript = File.ReadAllText(sqlScriptPath);
                        // Tách các lệnh theo GO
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
                        Console.WriteLine($"[HOÀN TẤT] Đã thực thi {executedBatches} khối lệnh SQL vào database!");
                    }

                    // 3. Kiểm tra lại tham số sau khi cập nhật
                    Console.WriteLine("\n--- 3. DANH SÁCH THAM SỐ CỦA sp_GiaoDich_Insert SAU KHI CẬP NHẬT ---");
                    using (var cmd = new SqlCommand(checkSql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"  Parameter: {reader["ParameterName"]} ({reader["TypeName"]})");
                        }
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
