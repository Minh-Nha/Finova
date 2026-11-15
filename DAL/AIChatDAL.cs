using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL;

public sealed class AIChatDAL
{
    public List<AIChatSessionDTO> GetSessions(int userId, int take = 100)
    {
        var result = new List<AIChatSessionDTO>();
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_GetSessions",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@Take", SqlDbType.Int) { Value = take });
        foreach (DataRow row in table.Rows)
            result.Add(MapSession(row));
        return result;
    }

    public List<ChatMessageDTO> GetMessages(int userId, string sessionId)
    {
        var result = new List<ChatMessageDTO>();
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_GetMessages",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = sessionId });
        foreach (DataRow row in table.Rows)
        {
            result.Add(new ChatMessageDTO
            {
                Role = row["VaiTro"].ToString() ?? "assistant",
                Content = row["NoiDung"].ToString() ?? string.Empty,
                IsError = Convert.ToBoolean(row["LaLoi"]),
                Timestamp = Convert.ToDateTime(row["NgayTao"])
            });
        }
        return result;
    }

    public bool CreateSession(AIChatSessionDTO session, string welcomeMessage)
    {
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_CreateSession",
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = session.Id },
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = session.MaNguoiDung },
            new SqlParameter("@TieuDe", SqlDbType.NVarChar, 100) { Value = session.Title },
            new SqlParameter("@Provider", SqlDbType.VarChar, 10) { Value = session.Provider },
            new SqlParameter("@Model", SqlDbType.VarChar, 100) { Value = session.Model },
            new SqlParameter("@WelcomeMessage", SqlDbType.NVarChar, -1) { Value = welcomeMessage });
        return table.Rows.Count > 0 && Convert.ToInt32(table.Rows[0]["KetQua"]) == 1;
    }

    public bool AddMessage(int userId, string sessionId, ChatMessageDTO message)
    {
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_AddMessage",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = sessionId },
            new SqlParameter("@VaiTro", SqlDbType.VarChar, 10) { Value = message.Role },
            new SqlParameter("@NoiDung", SqlDbType.NVarChar, -1) { Value = message.Content },
            new SqlParameter("@LaLoi", SqlDbType.Bit) { Value = message.IsError });
        return table.Rows.Count > 0 && Convert.ToInt32(table.Rows[0]["KetQua"]) == 1;
    }

    public bool UpdateTitle(int userId, string sessionId, string title)
    {
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_UpdateTitle",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = sessionId },
            new SqlParameter("@TieuDe", SqlDbType.NVarChar, 100) { Value = title });
        return table.Rows.Count > 0 && Convert.ToInt32(table.Rows[0]["KetQua"]) == 1;
    }

    public bool UpdateProvider(int userId, string sessionId, string provider, string model)
    {
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_UpdateProvider",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = sessionId },
            new SqlParameter("@Provider", SqlDbType.VarChar, 10) { Value = provider },
            new SqlParameter("@Model", SqlDbType.VarChar, 100) { Value = model });
        return table.Rows.Count > 0 && Convert.ToInt32(table.Rows[0]["KetQua"]) == 1;
    }

    public bool DeleteSession(int userId, string sessionId)
    {
        var table = DatabaseHelpers.GetData("dbo.sp_AIChat_DeleteSession",
            new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = userId },
            new SqlParameter("@MaPhien", SqlDbType.VarChar, 32) { Value = sessionId });
        return table.Rows.Count > 0 && Convert.ToInt32(table.Rows[0]["KetQua"]) == 1;
    }

    private static AIChatSessionDTO MapSession(DataRow row) => new()
    {
        Id = row["MaPhien"].ToString() ?? string.Empty,
        MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
        Title = row["TieuDe"].ToString() ?? "Cuộc trò chuyện mới",
        Provider = row["Provider"].ToString() ?? "GPT",
        Model = row["Model"].ToString() ?? string.Empty,
        CreatedAt = Convert.ToDateTime(row["NgayTao"]),
        UpdatedAt = Convert.ToDateTime(row["NgayCapNhat"]),
        MessagesLoaded = false
    };
}
