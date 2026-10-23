using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    /// <summary>
    /// Lớp truy xuất cơ sở dữ liệu cho phân hệ Giao dịch thu chi (Transaction).
    /// Thực thi các Stored Procedure:
    /// - sp_GiaoDich_GetByUser (có phân trang và bộ lọc)
    /// - sp_GiaoDich_GetOverview (thống kê tổng thu, tổng chi, chênh lệch)
    /// - sp_GiaoDich_GetById
    /// - sp_GiaoDich_Insert (kèm cập nhật số dư tài khoản)
    /// - sp_GiaoDich_Update (kèm điều chỉnh lại số dư tài khoản)
    /// - sp_GiaoDich_Delete (kèm hoàn trả số dư tài khoản)
    /// </summary>
    public class GiaoDichDAL
    {
        /// <summary>
        /// Lấy danh sách giao dịch có phân trang theo người dùng và các điều kiện lọc.
        /// </summary>
        public GiaoDichPagingResultDTO GetByUser(int maNguoiDung, GiaoDichFilterDTO filter)
        {
            var result = new GiaoDichPagingResultDTO
            {
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            var pTotal = new SqlParameter("@TotalRecords", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (object?)filter.Keyword ?? DBNull.Value },
                new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = (object?)filter.LoaiGiaoDich ?? DBNull.Value },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)filter.MaTaiKhoan ?? DBNull.Value },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = (object?)filter.MaDanhMuc ?? DBNull.Value },
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = (object?)filter.TuNgay ?? DBNull.Value },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = (object?)filter.DenNgay ?? DBNull.Value },
                new SqlParameter("@Page", SqlDbType.Int) { Value = filter.Page },
                new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize },
                pTotal
            };

            using (SqlConnection conn = new SqlConnection(DatabaseHelpers.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_GiaoDich_GetByUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(parameters.ToArray());

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    if (pTotal.Value != null && pTotal.Value != DBNull.Value)
                    {
                        result.TotalRecords = Convert.ToInt32(pTotal.Value);
                    }
                    else
                    {
                        result.TotalRecords = dt.Rows.Count;
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        result.Items.Add(MapDataRowToDTO(row));
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Lấy thống kê tổng thu, tổng chi và số lượng giao dịch của người dùng theo tháng và năm.
        /// </summary>
        public GiaoDichOverviewDTO GetOverview(int maNguoiDung, int thang = 0, int nam = 0)
        {
            var overview = new GiaoDichOverviewDTO();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_GiaoDich_GetOverview", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                overview.TongThu = r["TongThu"] != DBNull.Value ? Convert.ToDecimal(r["TongThu"]) : 0;
                overview.SoGiaoDichThu = r["SoGiaoDichThu"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDichThu"]) : 0;
                overview.TongChi = r["TongChi"] != DBNull.Value ? Convert.ToDecimal(r["TongChi"]) : 0;
                overview.SoGiaoDichChi = r["SoGiaoDichChi"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDichChi"]) : 0;
            }

            return overview;
        }

        /// <summary>
        /// Lấy chi tiết thông tin một giao dịch theo mã.
        /// </summary>
        public GiaoDichDTO? GetById(int maNguoiDung, long maGiaoDich)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaGiaoDich", SqlDbType.BigInt) { Value = maGiaoDich }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_GiaoDich_GetById", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }
            return null;
        }

        /// <summary>
        /// Thực thi Stored Procedure thêm giao dịch mới và nhận kết quả DTO sau khi cập nhật số dư.
        /// </summary>
        public GiaoDichDTO Insert(GiaoDichDTO dto)
        {
            string safeNoiDung = !string.IsNullOrWhiteSpace(dto.NoiDung)
                ? dto.NoiDung.Trim()
                : (dto.LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu");

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.MaTaiKhoan },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = dto.SoTien },
                new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = dto.LoaiGiaoDich },
                new SqlParameter("@NoiDung", SqlDbType.NVarChar, 255) { Value = safeNoiDung },
                new SqlParameter("@NgayGiaoDich", SqlDbType.DateTime) { Value = dto.NgayGiaoDich },
                new SqlParameter("@Nguon", SqlDbType.VarChar, 20) { Value = string.IsNullOrWhiteSpace(dto.Nguon) ? "NHAP_TAY" : dto.Nguon }
            };

            try
            {
                DataTable dt = DatabaseHelpers.GetData("dbo.sp_GiaoDich_Insert", parameters);
                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToDTO(dt.Rows[0]);
                }
            }
            catch (SqlException ex) when (ex.Message.Contains("@NoiDung") || ex.Message.Contains("@noidung") || ex.Number == 8145 || ex.Number == 201)
            {
                // Tương thích ngược: Nếu database cũ định nghĩa tham số @GhiChu thay vì @NoiDung
                SqlParameter[] fallbackParameters = {
                    new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                    new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.MaTaiKhoan },
                    new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                    new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = dto.SoTien },
                    new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = dto.LoaiGiaoDich },
                    new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = safeNoiDung },
                    new SqlParameter("@NgayGiaoDich", SqlDbType.DateTime) { Value = dto.NgayGiaoDich },
                    new SqlParameter("@Nguon", SqlDbType.VarChar, 20) { Value = string.IsNullOrWhiteSpace(dto.Nguon) ? "NHAP_TAY" : dto.Nguon }
                };

                DataTable dtFallback = DatabaseHelpers.GetData("dbo.sp_GiaoDich_Insert", fallbackParameters);
                if (dtFallback.Rows.Count > 0)
                {
                    return MapDataRowToDTO(dtFallback.Rows[0]);
                }
            }

            return dto;
        }

        /// <summary>
        /// Thực thi Stored Procedure cập nhật giao dịch và điều chỉnh số dư tài khoản tương ứng.
        /// </summary>
        public GiaoDichDTO Update(GiaoDichDTO dto)
        {
            string safeNoiDung = !string.IsNullOrWhiteSpace(dto.NoiDung)
                ? dto.NoiDung.Trim()
                : (dto.LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu");

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@MaGiaoDich", SqlDbType.BigInt) { Value = dto.MaGiaoDich },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.MaTaiKhoan },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = dto.SoTien },
                new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = dto.LoaiGiaoDich },
                new SqlParameter("@NoiDung", SqlDbType.NVarChar, 255) { Value = safeNoiDung },
                new SqlParameter("@NgayGiaoDich", SqlDbType.DateTime) { Value = dto.NgayGiaoDich }
            };

            try
            {
                DataTable dt = DatabaseHelpers.GetData("dbo.sp_GiaoDich_Update", parameters);
                if (dt.Rows.Count > 0)
                {
                    return MapDataRowToDTO(dt.Rows[0]);
                }
            }
            catch (SqlException ex) when (ex.Message.Contains("@NoiDung") || ex.Message.Contains("@noidung") || ex.Number == 8145 || ex.Number == 201)
            {
                SqlParameter[] fallbackParameters = {
                    new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                    new SqlParameter("@MaGiaoDich", SqlDbType.BigInt) { Value = dto.MaGiaoDich },
                    new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.MaTaiKhoan },
                    new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                    new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = dto.SoTien },
                    new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = dto.LoaiGiaoDich },
                    new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = safeNoiDung },
                    new SqlParameter("@NgayGiaoDich", SqlDbType.DateTime) { Value = dto.NgayGiaoDich }
                };

                DataTable dtFallback = DatabaseHelpers.GetData("dbo.sp_GiaoDich_Update", fallbackParameters);
                if (dtFallback.Rows.Count > 0)
                {
                    return MapDataRowToDTO(dtFallback.Rows[0]);
                }
            }

            return dto;
        }

        /// <summary>
        /// Thực thi hủy giao dịch và hoàn trả số dư tài khoản:
        /// - Chuyển trạng thái giao dịch sang đã hủy (TrangThai = 0), KHÔNG xóa hẳn khỏi cơ sở dữ liệu.
        /// - Hoàn tác lại số dư tài khoản tương ứng trong một giao dịch nguyên tử (SQL Transaction).
        /// </summary>
        public bool Delete(int maNguoiDung, long maGiaoDich)
        {
            if (maNguoiDung <= 0 || maGiaoDich <= 0)
                return false;

            using (SqlConnection conn = new SqlConnection(DatabaseHelpers.ConnectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Kiểm tra thông tin giao dịch hiện tại
                        const string selectSql = @"
                            SELECT MaTaiKhoan, SoTien, LoaiGiaoDich, TrangThai
                            FROM dbo.GiaoDich WITH (UPDLOCK)
                            WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;";

                        int maTaiKhoan = 0;
                        decimal soTien = 0;
                        string loaiGiaoDich = string.Empty;
                        bool trangThai = false;
                        bool exists = false;

                        using (SqlCommand selectCmd = new SqlCommand(selectSql, conn, trans))
                        {
                            selectCmd.Parameters.Add(new SqlParameter("@MaGiaoDich", SqlDbType.BigInt) { Value = maGiaoDich });
                            selectCmd.Parameters.Add(new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung });

                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    exists = true;
                                    maTaiKhoan = reader.GetInt32(0);
                                    soTien = reader.GetDecimal(1);
                                    loaiGiaoDich = reader.GetString(2);
                                    trangThai = reader.GetBoolean(3);
                                }
                            }
                        }

                        if (!exists)
                        {
                            throw new Exception("Giao dịch không tồn tại hoặc bạn không có quyền hủy.");
                        }

                        if (!trangThai)
                        {
                            throw new Exception("Giao dịch này đã được hủy trước đó.");
                        }

                        // 2. Hoàn tác số dư tài khoản
                        string updateBalanceSql = loaiGiaoDich == "THU"
                            ? "UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;"
                            : "UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;";

                        using (SqlCommand balanceCmd = new SqlCommand(updateBalanceSql, conn, trans))
                        {
                            balanceCmd.Parameters.Add(new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = soTien });
                            balanceCmd.Parameters.Add(new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = maTaiKhoan });
                            balanceCmd.Parameters.Add(new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung });
                            balanceCmd.ExecuteNonQuery();
                        }

                        // 3. Đổi trạng thái giao dịch sang HỦY (TrangThai = 0), không xóa hẳn khỏi database
                        const string cancelSql = @"
                            UPDATE dbo.GiaoDich
                            SET TrangThai = 0,
                                NgayCapNhat = GETDATE()
                            WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;";

                        using (SqlCommand cancelCmd = new SqlCommand(cancelSql, conn, trans))
                        {
                            cancelCmd.Parameters.Add(new SqlParameter("@MaGiaoDich", SqlDbType.BigInt) { Value = maGiaoDich });
                            cancelCmd.Parameters.Add(new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung });
                            int rows = cancelCmd.ExecuteNonQuery();

                            if (rows <= 0)
                            {
                                trans.Rollback();
                                return false;
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Ánh xạ từ một bản ghi DataRow sang đối tượng GiaoDichDTO an toàn.
        /// </summary>
        private static GiaoDichDTO MapDataRowToDTO(DataRow row)
        {
            return new GiaoDichDTO
            {
                MaGiaoDich = Convert.ToInt64(row["MaGiaoDich"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]),
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                SoTien = Convert.ToDecimal(row["SoTien"]),
                LoaiGiaoDich = row["LoaiGiaoDich"]?.ToString() ?? "CHI",
                NoiDung = row["NoiDung"] != DBNull.Value ? row["NoiDung"]?.ToString() : null,
                NgayGiaoDich = Convert.ToDateTime(row["NgayGiaoDich"]),
                Nguon = row.Table.Columns.Contains("Nguon") && row["Nguon"] != DBNull.Value ? row["Nguon"]?.ToString() ?? "NHAP_TAY" : "NHAP_TAY",
                NgayTao = row.Table.Columns.Contains("NgayTao") && row["NgayTao"] != DBNull.Value ? Convert.ToDateTime(row["NgayTao"]) : DateTime.MinValue,
                NgayCapNhat = row.Table.Columns.Contains("NgayCapNhat") && row["NgayCapNhat"] != DBNull.Value ? Convert.ToDateTime(row["NgayCapNhat"]) : null,
                TrangThai = !row.Table.Columns.Contains("TrangThai") || (row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"])),
                TenDanhMuc = row.Table.Columns.Contains("TenDanhMuc") && row["TenDanhMuc"] != DBNull.Value ? row["TenDanhMuc"]?.ToString() ?? string.Empty : string.Empty,
                BieuTuongDanhMuc = row.Table.Columns.Contains("BieuTuongDanhMuc") && row["BieuTuongDanhMuc"] != DBNull.Value ? row["BieuTuongDanhMuc"]?.ToString() ?? "📦" : "📦",
                TenTaiKhoan = row.Table.Columns.Contains("TenTaiKhoan") && row["TenTaiKhoan"] != DBNull.Value ? row["TenTaiKhoan"]?.ToString() ?? string.Empty : string.Empty
            };
        }
    }
}
