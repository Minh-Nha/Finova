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
        public static string ConnectionString { get; set; } =
     "Server=tcp:pyrex.database.windows.net,1433;" +
     "Initial Catalog=QuanLyTaiChinhAI;" +
     "Persist Security Info=False;" +
     "User ID=pyrexadmin;" +
     "Password=Nha0333119742.;" +
     "MultipleActiveResultSets=False;" +
     "Encrypt=True;" +
     "TrustServerCertificate=False;" +
     "Connection Timeout=30;";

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
            catch (Exception ex)
            { 
                throw new Exception("Database error: " + ex.Message);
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
            catch (Exception ex)
            {
                throw new Exception("Database error: " + ex.Message);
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
            catch (Exception ex)
            {
                throw new Exception("Database query error: " + ex.Message);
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
                throw new Exception("Database raw execution error: " + ex.Message, ex);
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
                throw new Exception("Database error: " + ex.Message, ex);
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
                throw new Exception("Database error: " + ex.Message, ex);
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
                throw new Exception("Database query error: " + ex.Message, ex);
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
                throw new Exception("Database raw execution error: " + ex.Message, ex);
            }
        }
    }
}
