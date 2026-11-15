using System.Collections.Generic;

namespace BUS.Services.AI
{
    /// <summary>
    /// Định nghĩa đặc tả OpenAI / Groq API function calling tools.
    /// Cho phép model openai/gpt-oss-120b chủ động yêu cầu dữ liệu tài chính chính xác từ hệ thống.
    /// </summary>
    public static class AIToolDefinitions
    {
        public static object GetGroqToolsSchema()
        {
            return new object[]
            {
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_financial_summary",
                        description = "Lấy tổng thu nhập, tổng chi tiêu, dòng tiền ròng, số dư hiện tại và tỷ lệ tiết kiệm của người dùng trong tháng từ cơ sở dữ liệu Finova.",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                thang = new { type = "integer", description = "Tháng cần xem (1-12). Bỏ trống để lấy tháng hiện tại." },
                                nam = new { type = "integer", description = "Năm cần xem. Bỏ trống để lấy năm hiện tại." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_account_balances",
                        description = "Lấy danh sách các tài khoản tài chính (tiền mặt, ngân hàng, ví điện tử) và số dư hiện có của người dùng.",
                        parameters = new
                        {
                            type = "object",
                            properties = new { }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_category_expenses",
                        description = "Lấy cơ cấu chi tiêu theo từng danh mục (Ăn uống, Đi lại, Mua sắm, Hóa đơn,...), số tiền và tỷ trọng phần trăm.",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                thang = new { type = "integer", description = "Tháng cần xem (1-12)." },
                                nam = new { type = "integer", description = "Năm cần xem." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_budget_status",
                        description = "Lấy tình hình ngân sách chi tiêu, số tiền đã chi, số tiền còn lại và cảnh báo danh mục vượt hạn mức.",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                thang = new { type = "integer", description = "Tháng kiểm tra ngân sách." },
                                nam = new { type = "integer", description = "Năm kiểm tra ngân sách." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_financial_goals",
                        description = "Lấy danh sách mục tiêu tài chính, số tiền đã tích lũy, số còn thiếu, thời hạn và số tiền cần tiết kiệm mỗi tháng.",
                        parameters = new
                        {
                            type = "object",
                            properties = new { }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_monthly_cashflow_trend",
                        description = "Lấy chuỗi lịch sử thu nhập, chi tiêu, tích lũy qua các tháng gần đây để phân tích xu hướng tài chính.",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                soThang = new { type = "integer", description = "Số tháng lịch sử cần lấy (mặc định 6 tháng)." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_recent_transactions",
                        description = "Lấy danh sách các giao dịch thu chi mới nhất đã ghi nhận của người dùng.",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                top = new { type = "integer", description = "Số lượng giao dịch cần lấy (mặc định 5)." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "detect_spending_anomalies",
                        description = "Phát hiện các bất thường tài chính (chi tiêu đột biến, giao dịch có thể trùng, khoản chi lệch lịch sử, chi vượt thu nhập/ngân sách, mục tiêu bị trễ hạn).",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                thang = new { type = "integer", description = "Tháng cần kiểm tra." },
                                nam = new { type = "integer", description = "Năm cần kiểm tra." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "get_vietnam_living_cost",
                        description = "Tra cứu chuẩn chi phí sinh hoạt và mức thu nhập đủ sống tại Việt Nam theo vùng kinh tế (TP.HCM, Hà Nội, tỉnh thành khác) và hoàn cảnh (thuê trọ, ở cùng bố mẹ, có con).",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                region = new { type = "string", description = "Khu vực: 'TP.HCM', 'Hà Nội', 'Đà Nẵng', 'Bình Dương', 'Tỉnh lỵ', 'Nông thôn'" },
                                situation = new { type = "string", description = "Hoàn cảnh: 'Độc thân thuê trọ', 'Ở cùng gia đình', 'Cặp đôi', 'Có con nhỏ'" },
                                monthlyIncome = new { type = "number", description = "Mức thu nhập hàng tháng (VNĐ) để đánh giá." }
                            }
                        }
                    }
                },
                new
                {
                    type = "function",
                    function = new
                    {
                        name = "simulate_savings_scenario",
                        description = "Mô phỏng kịch bản tiết kiệm khi người dùng muốn điều chỉnh một khoản chi (ví dụ: giảm chi ăn uống 500k/tháng thì tích lũy tăng bao nhiêu).",
                        parameters = new
                        {
                            type = "object",
                            properties = new
                            {
                                thuNhap = new { type = "number", description = "Thu nhập hàng tháng" },
                                chiTieu = new { type = "number", description = "Chi tiêu hàng tháng hiện tại" },
                                dieuChinhChiTieu = new { type = "number", description = "Số tiền cắt giảm (dương) hoặc tăng thêm (âm)" },
                                mucTieuThang = new { type = "number", description = "Mục tiêu tiết kiệm hàng tháng mong muốn" }
                            },
                            required = new[] { "thuNhap", "chiTieu", "dieuChinhChiTieu" }
                        }
                    }
                }
            };
        }
    }
}
