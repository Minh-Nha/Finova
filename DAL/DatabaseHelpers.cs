using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DatabaseHelpers
    {
        private const string DefaultConnectionString =
            "Server=lpc:.\\SQLEXPRESS;Database=QuanLyTaiChinhAI;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;";

        // Giữ lại cấu hình máy chủ dùng khi demo/triển khai từ xa.
        public const string PyrexRemoteConnectionString =
            "Server=pyrex.myvnc.com,1433;Database=QuanLyTaiChinhAI;User ID=user;Password=123;Encrypt=True;TrustServerCertificate=True;Connection Timeout=15;";

        /// <summary>
        /// Ưu tiên cấu hình riêng qua FINOVA_DB_CONNECTION khi triển khai.
        /// Máy phát triển dùng Windows Authentication, không lưu mật khẩu SQL trong source code.
        /// </summary>
        public static string ConnectionString { get; set; } =
            Environment.GetEnvironmentVariable("FINOVA_DB_CONNECTION") is { Length: > 0 } configured
                ? configured
                : PyrexRemoteConnectionString;

        public static DataTable GetData(string storeProcedureName, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(storeProcedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
            return dt;
        }

        public static int ExecuteNonQuery(string storeProcedureName, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(storeProcedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public static DataTable ExecuteQuery(string sqlQuery, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
            return dt;
        }

        public static int ExecuteNonQueryRaw(string sqlQuery, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public static async Task<DataTable> GetDataAsync(string storeProcedureName, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            try
            {
                await using (var conn = new SqlConnection(ConnectionString))
                {
                    await using (var cmd = new SqlCommand(storeProcedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        await conn.OpenAsync();
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return dt;
        }

        public static async Task<int> ExecuteNonQueryAsync(string storeProcedureName, params SqlParameter[] parameters)
        {
            try
            {
                await using (var conn = new SqlConnection(ConnectionString))
                {
                    await using (var cmd = new SqlCommand(storeProcedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        await conn.OpenAsync();
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public static async Task<DataTable> ExecuteQueryAsync(string sqlQuery, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            try
            {
                await using (var conn = new SqlConnection(ConnectionString))
                {
                    await using (var cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        await conn.OpenAsync();
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return dt;
        }

        public static async Task<int> ExecuteNonQueryRawAsync(string sqlQuery, params SqlParameter[] parameters)
        {
            try
            {
                await using (var conn = new SqlConnection(ConnectionString))
                {
                    await using (var cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        await conn.OpenAsync();
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
