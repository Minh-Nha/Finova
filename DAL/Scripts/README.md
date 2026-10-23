# FINOVA — HỆ THỐNG QUẢN LÝ SCRIPTS SQL THEO PHÂN HỆ (MODULE TAGS)

Thư mục này được tổ chức khoa học theo từng **tag phân hệ nghiệp vụ** để thay thế các file SQL / Stored Procedures rời rạc, giúp việc bảo trì, tra cứu và triển khai cơ sở dữ liệu trên SQL Server Management Studio (SSMS) rõ ràng và dễ quản lý.

---

## CẤU TRÚC THƯ MỤC THEO PHÂN HỆ

```
DAL/Scripts/
│
├── 01_DanhMuc/                         # [Tag: Danh mục]
│   ├── StoredProcedures_DanhMuc.sql    # Toàn bộ SP Danh mục (chuẩn NhomDanhMuc: CO_DINH / KHAC)
│   └── Init_Default_Categories_CoDinh_Khac.sql # Script seed 25 danh mục mặc định chuẩn hóa
│
├── 02_NganSach/                        # [Tag: Ngân sách]
│   └── StoredProcedures_NganSach.sql   # SP Ngân sách (tính chi tiêu theo LoaiGiaoDich = 'CHI', transaction an toàn)
│
├── 03_GiaoDich/                        # [Tag: Giao dịch]
│   └── StoredProcedures_GiaoDich.sql   # SP Giao dịch thu/chi, phân trang, tổng quan, hoàn tác số dư
│
├── 04_TaiKhoan/                        # [Tag: Tài khoản]
│   └── StoredProcedures_TaiKhoan.sql   # SP Tài khoản tài chính, nạp tiền, rút tiền, tổng số dư
│
├── 05_DinhKy/                          # [Tag: Định kỳ]
│   └── StoredProcedures_DinhKy.sql     # SP Giao dịch định kỳ, tự động tính ngày, idempotent chống trùng
│
├── 06_MucTieu/                         # [Tag: Mục tiêu]
│   └── StoredProcedures_MucTieu.sql    # SP Mục tiêu tiết kiệm, nạp tiền tích lũy, tiến độ %
│
├── 07_BaoCao/                          # [Tag: Báo cáo]
│   └── StoredProcedures_BaoCao.sql     # SP Báo cáo thu chi, phân bổ danh mục, chuỗi thời gian, tuần
│
├── 08_Dashboard/                       # [Tag: Dashboard]
│   └── StoredProcedures_Dashboard.sql  # SP Tổng quan trang chủ: 4 KPI, biểu đồ 6 tháng, lịch sắp đến hạn
│
├── 09_ChuyenTien/                      # [Tag: Chuyển tiền]
│   └── StoredProcedures_ChuyenTien.sql # SP Chuyển tiền nội bộ giữa 2 tài khoản (Atomic Transaction)
│
├── 10_ThongBao/                        # [Tag: Thông báo]
│   └── StoredProcedures_ThongBao.sql   # SP Phân hệ thông báo, đánh dấu đã đọc, chống trùng sự kiện
│
├── 11_NguoiDung/                       # [Tag: Người dùng & Auth]
│   └── StoredProcedures_NguoiDung.sql  # SP Đăng ký, đăng nhập, OTP đặt lại mật khẩu, hồ sơ
│
└── 12_Migrations/                      # [Tag: Migrations & Schema Upgrade]
    └── Migration_Remove_Loai_From_DanhMuc.sql # Migration an toàn loại bỏ cột Loai khỏi dbo.DanhMuc
```

---

## MÔ TẢ CHI TIẾT TỪNG PHÂN HỆ

| Thư mục Tag | Tên phân hệ | Các Stored Procedure chính | Ghi chú kiến trúc |
| :--- | :--- | :--- | :--- |
| **`01_DanhMuc`** | Danh mục | `sp_DanhMuc_GetByUser`, `sp_DanhMuc_GetById`, `sp_DanhMuc_Insert`, `sp_DanhMuc_Update`, `sp_DanhMuc_Delete`, `sp_DanhMuc_ToggleStatus`, `sp_DanhMuc_GetStatistics` | Chỉ phân loại theo `NhomDanhMuc` (`CO_DINH` và `KHAC`), không còn cột `Loai` |
| **`02_NganSach`** | Ngân sách | `sp_NganSach_GetList`, `sp_NganSach_GetById`, `sp_NganSach_Insert`, `sp_NganSach_Update`, `sp_NganSach_Delete`, `sp_NganSach_GetStatistics`, `sp_NganSach_GetCategoryBreakdown` | Tính chi tiêu dựa trên `GiaoDich.LoaiGiaoDich = 'CHI'`, Transaction khóa chống race condition |
| **`03_GiaoDich`** | Giao dịch | `sp_GiaoDich_GetByUser`, `sp_GiaoDich_GetOverview`, `sp_GiaoDich_GetById`, `sp_GiaoDich_Insert`, `sp_GiaoDich_Update`, `sp_GiaoDich_Delete` | Quản lý dòng tiền Thu/Chi, tự động cộng/trừ số dư tài khoản đồng bộ |
| **`04_TaiKhoan`** | Tài khoản | `sp_TaiKhoan_GetByUser`, `sp_TaiKhoan_GetById`, `sp_TaiKhoan_GetTongSoDu`, `sp_TaiKhoan_Insert`, `sp_TaiKhoan_Update`, `sp_TaiKhoan_Delete`, `sp_TaiKhoan_NapTien`, `sp_TaiKhoan_RutTien` | Quản lý ví/ngân hàng, hỗ trợ nạp rút tiền tạo giao dịch tương ứng |
| **`05_DinhKy`** | Giao dịch định kỳ | `sp_DinhKy_GetByUser`, `sp_DinhKy_GetById`, `sp_DinhKy_GetThongKe`, `sp_DinhKy_Insert`, `sp_DinhKy_Update`, `sp_DinhKy_CapNhatTrangThai`, `sp_DinhKy_Delete`, `sp_DinhKy_GetDanhSachDenHan`, `sp_DinhKy_ThucThiLich` | Xử lý giao dịch lặp (Thu, Chi, Chuyển tiền), lưu `LichSuThucHienDinhKy` chống trùng lặp |
| **`06_MucTieu`** | Mục tiêu tiết kiệm | `sp_MucTieu_GetByUser`, `sp_MucTieu_GetById`, `sp_MucTieu_GetThongKe`, `sp_MucTieu_Insert`, `sp_MucTieu_Update`, `sp_MucTieu_Delete`, `sp_MucTieu_NapTien`, `sp_MucTieu_GetLichSuNapTien`, `sp_MucTieu_CapNhatTrangThai` | Quản lý mục tiêu tài chính, tiến độ %, lịch sử nạp tiền |
| **`07_BaoCao`** | Báo cáo tài chính | `sp_BaoCao_GetTongQuan`, `sp_BaoCao_GetChiTieuTheoDanhMuc`, `sp_BaoCao_GetThuChiTheoThoiGian`, `sp_BaoCao_GetChiTieuTheoTuan`, `sp_BaoCao_GetChiTietGiaoDich` | Phục vụ trực quan hóa dữ liệu biểu đồ và xuất báo cáo |
| **`08_Dashboard`** | Dashboard / Tổng quan | `sp_Dashboard_ThongKeTongQuan`, `sp_Dashboard_ThuChiTheoThang`, `sp_Dashboard_ChiTieuTheoDanhMuc`, `sp_Dashboard_GiaoDichGanDay`, `sp_Dashboard_ChiTieuTheoNgay`, `sp_Dashboard_MucTieuTieuBieu`, `sp_Dashboard_DanhSachMucTieu`, `sp_Dashboard_NganSachHienTai`, `sp_Dashboard_DinhKySapDenHan` | API Stored Procedure nạp siêu tốc toàn bộ widget trang chủ |
| **`09_ChuyenTien`** | Chuyển tiền nội bộ | `sp_ChuyenTien_GetAccounts`, `sp_ChuyenTien_GetByUser`, `sp_ChuyenTien_ThucHien` | Chuyển tiền giữa 2 tài khoản bằng Transaction (trừ nguồn, cộng đích) |
| **`10_ThongBao`** | Thông báo | `sp_ThongBao_GetList`, `sp_ThongBao_GetCounts`, `sp_ThongBao_MarkAsRead`, `sp_ThongBao_MarkAllAsRead`, `sp_ThongBao_Delete`, `sp_ThongBao_Insert` | Nhắc nhở ngân sách, mục tiêu, định kỳ, chống spam sự kiện |
| **`11_NguoiDung`** | Xác thực & Người dùng | `sp_NguoiDung_DangNhap`, `sp_NguoiDung_DangKy`, `sp_NguoiDung_KiemTraEmail`, `sp_NguoiDung_TaoMaDatLaiMatKhau`, `sp_NguoiDung_XacThucOTP`, `sp_NguoiDung_DatLaiMatKhau`, `sp_NguoiDung_LayThongTin`, `sp_NguoiDung_CapNhatThongTin`, `sp_NguoiDung_DoiMatKhau`, `sp_NguoiDung_XoaTaiKhoan` | Quản lý tài khoản, mã băm OTP, bảo mật |
| **`12_Migrations`** | Di chuyển dữ liệu | `Migration_Remove_Loai_From_DanhMuc.sql` | Script chạy một lần khi nâng cấp cấu trúc Database |

---

## HƯỚNG DẪN THỰC THI CHO DBA & DEVELOPERS

1. **Khởi tạo hoặc cập nhật một phân hệ cụ thể**:
   - Mở thư mục tương ứng (ví dụ: `01_DanhMuc` hoặc `02_NganSach`).
   - Mở file `.sql` trong SSMS và bấm **F5** để cập nhật toàn bộ Stored Procedure của phân hệ đó.
2. **Cập nhật database schema (Migration)**:
   - Chạy script trong thư mục `12_Migrations/Migration_Remove_Loai_From_DanhMuc.sql`.
   - Script tự động kiểm tra điều kiện an toàn, drop ràng buộc và cột cũ mà không làm mất dữ liệu.
3. **Đồng bộ danh mục chuẩn**:
   - Chạy script `01_DanhMuc/Init_Default_Categories_CoDinh_Khac.sql` để seed danh mục hệ thống chuẩn theo 2 nhóm `CO_DINH` và `KHAC`.
