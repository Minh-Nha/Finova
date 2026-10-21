using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ quản lý danh mục thu chi (Category):
    /// Cung cấp các thao tác truy vấn, phân loại thu/chi, phân nhóm cố định/khác,
    /// thêm mới, cập nhật, xóa, bật/tắt trạng thái và thống kê số liệu danh mục.
    /// </summary>
    public class DanhMucBUS
    {
        private readonly DanhMucDAL _danhMucDAL;
        private static bool _initialized = false;
        private static readonly object _initLock = new object();

        /// <summary>
        /// Khởi tạo đối tượng DanhMucBUS với thể hiện DAL tương ứng, đồng thời đảm bảo bộ danh mục mặc định đã sẵn sàng.
        /// </summary>
        public DanhMucBUS()
        {
            _danhMucDAL = new DanhMucDAL();
            if (!_initialized)
            {
                lock (_initLock)
                {
                    if (!_initialized)
                    {
                        _danhMucDAL.EnsureDefaultCategories();
                        _initialized = true;
                    }
                }
            }
        }

        /// <summary>
        /// Lấy danh sách danh mục khả dụng của người dùng (bao gồm danh mục hệ thống và danh mục cá nhân),
        /// có thể lọc theo loại giao dịch THU hoặc CHI.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng</param>
        /// <param name="loai">Loại giao dịch: "THU", "CHI" hoặc null (lấy tất cả)</param>
        /// <returns>Danh sách DanhMucDTO</returns>
        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? loai = null)
        {
            if (maNguoiDung <= 0)
                return new List<DanhMucDTO>();

            return _danhMucDAL.GetByUser(maNguoiDung, loai);
        }

        /// <summary>
        /// Lấy danh sách danh mục theo các tiêu chí lọc nâng cao: nhóm danh mục, loại giao dịch,
        /// trạng thái kích hoạt, từ khóa tìm kiếm và tiêu chí sắp xếp.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="nhomDanhMuc">"CO_DINH", "KHAC" hoặc null</param>
        /// <param name="loai">"THU", "CHI" hoặc null</param>
        /// <param name="trangThai">Trạng thái kích hoạt (true/false/null)</param>
        /// <param name="keyword">Từ khóa tìm kiếm theo tên danh mục</param>
        /// <param name="sortBy">Tiêu chí sắp xếp: "A_Z", "LOAI", "NHIEU_DUNG_NHAT", "SO_TIEN_CAO_NHAT"</param>
        /// <returns>Danh sách DanhMucDTO đã lọc</returns>
        public List<DanhMucDTO> GetList(int maNguoiDung, string? nhomDanhMuc = null, string? loai = null, bool? trangThai = null, string? keyword = null, string? sortBy = null)
        {
            if (maNguoiDung <= 0)
                return new List<DanhMucDTO>();

            return _danhMucDAL.GetList(maNguoiDung, nhomDanhMuc, loai, trangThai, keyword, sortBy);
        }

        /// <summary>
        /// Lấy chi tiết thông tin của một danh mục theo mã định danh.
        /// </summary>
        /// <param name="maDanhMuc">Mã danh mục</param>
        /// <param name="maNguoiDung">Mã người dùng sở hữu hoặc yêu cầu</param>
        /// <returns>Đối tượng DanhMucDTO nếu tìm thấy; ngược lại null</returns>
        public DanhMucDTO? GetById(int maDanhMuc, int maNguoiDung)
        {
            if (maDanhMuc <= 0 || maNguoiDung <= 0)
                return null;

            return _danhMucDAL.GetById(maDanhMuc, maNguoiDung);
        }

        /// <summary>
        /// Thêm mới một danh mục cá nhân cho người dùng sau khi đã kiểm tra tính hợp lệ dữ liệu.
        /// </summary>
        /// <param name="dto">Dữ liệu danh mục cần thêm</param>
        /// <param name="errorMessage">Thông điệp lỗi trả về nếu thêm thất bại</param>
        /// <returns>True nếu thêm thành công; ngược lại False</returns>
        public bool Insert(DanhMucDTO dto, out string errorMessage)
        {
            if (!ValidateDanhMuc(dto, isUpdate: false, out errorMessage))
            {
                return false;
            }

            try
            {
                int newId = _danhMucDAL.Insert(dto);
                if (newId > 0)
                {
                    dto.MaDanhMuc = newId;
                    return true;
                }

                errorMessage = "Không thể thêm mới danh mục vào cơ sở dữ liệu.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Cập nhật thông tin danh mục cá nhân đã có sau khi kiểm tra hợp lệ và quyền sở hữu.
        /// </summary>
        /// <param name="dto">Dữ liệu danh mục cần cập nhật</param>
        /// <param name="errorMessage">Thông điệp lỗi trả về nếu cập nhật thất bại</param>
        /// <returns>True nếu cập nhật thành công; ngược lại False</returns>
        public bool Update(DanhMucDTO dto, out string errorMessage)
        {
            if (!ValidateDanhMuc(dto, isUpdate: true, out errorMessage))
            {
                return false;
            }

            try
            {
                bool success = _danhMucDAL.Update(dto);
                if (!success)
                {
                    errorMessage = "Không thể cập nhật danh mục.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Xóa danh mục cá nhân khỏi hệ thống.
        /// Danh mục mặc định của hệ thống hoặc danh mục đã phát sinh giao dịch/ngân sách sẽ không được phép xóa.
        /// </summary>
        /// <param name="maDanhMuc">Mã danh mục cần xóa</param>
        /// <param name="maNguoiDung">Mã người dùng sở hữu</param>
        /// <param name="errorMessage">Thông điệp lỗi từ hệ thống nếu vi phạm ràng buộc</param>
        /// <returns>True nếu xóa thành công; ngược lại False</returns>
        public bool Delete(int maDanhMuc, int maNguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maDanhMuc <= 0)
            {
                errorMessage = "Danh mục không tồn tại.";
                return false;
            }

            if (maNguoiDung <= 0)
            {
                errorMessage = "Người dùng không hợp lệ hoặc phiên đăng nhập đã hết hạn.";
                return false;
            }

            try
            {
                bool success = _danhMucDAL.Delete(maDanhMuc, maNguoiDung);
                if (!success)
                {
                    errorMessage = "Không thể xóa danh mục.";
                }
                return success;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Bật hoặc tắt trạng thái hoạt động của danh mục (áp dụng cho cả danh mục cá nhân và danh mục hệ thống).
        /// </summary>
        /// <param name="maDanhMuc">Mã danh mục cần đổi trạng thái</param>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <param name="trangThai">Trạng thái mới (true: bật, false: tắt)</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu thao tác thất bại</param>
        /// <returns>True nếu cập nhật trạng thái thành công; ngược lại False</returns>
        public bool ToggleStatus(int maDanhMuc, int maNguoiDung, bool trangThai, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maDanhMuc <= 0 || maNguoiDung <= 0)
            {
                errorMessage = "Thông tin danh mục không hợp lệ.";
                return false;
            }

            try
            {
                return _danhMucDAL.ToggleStatus(maDanhMuc, maNguoiDung, trangThai);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Lấy thống kê số lượng danh mục của người dùng: tổng số, đang hoạt động, cố định và khác.
        /// </summary>
        /// <param name="maNguoiDung">Mã người dùng</param>
        /// <returns>Đối tượng DanhMucThongKeDTO</returns>
        public DanhMucThongKeDTO GetStatistics(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return new DanhMucThongKeDTO();

            return _danhMucDAL.GetStatistics(maNguoiDung);
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ dữ liệu của đối tượng DanhMucDTO dùng chung cho cả thêm mới và cập nhật.
        /// Loại bỏ sự lặp lại code kiểm tra giữa Insert và Update.
        /// </summary>
        /// <param name="dto">Dữ liệu danh mục</param>
        /// <param name="isUpdate">True nếu đang cập nhật danh mục đã có; False nếu thêm mới</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu dữ liệu không hợp lệ</param>
        /// <returns>True nếu dữ liệu hợp lệ; ngược lại False</returns>
        private static bool ValidateDanhMuc(DanhMucDTO? dto, bool isUpdate, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (dto == null)
            {
                errorMessage = "Dữ liệu danh mục không hợp lệ.";
                return false;
            }

            if (isUpdate && dto.MaDanhMuc <= 0)
            {
                errorMessage = "Mã danh mục không hợp lệ.";
                return false;
            }

            if (!dto.MaNguoiDung.HasValue || dto.MaNguoiDung.Value <= 0)
            {
                errorMessage = "Người dùng không hợp lệ hoặc phiên làm việc đã hết hạn.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.TenDanhMuc))
            {
                errorMessage = "Tên danh mục không được để trống.";
                return false;
            }

            dto.TenDanhMuc = dto.TenDanhMuc.Trim();
            if (dto.TenDanhMuc.Length > 100)
            {
                errorMessage = "Tên danh mục không được vượt quá 100 ký tự.";
                return false;
            }

            string loai = (dto.Loai ?? string.Empty).Trim().ToUpperInvariant();
            if (loai != "THU" && loai != "CHI")
            {
                errorMessage = "Loại giao dịch phải là THU hoặc CHI.";
                return false;
            }
            dto.Loai = loai;

            string nhom = (dto.NhomDanhMuc ?? string.Empty).Trim().ToUpperInvariant();
            if (nhom != "CO_DINH" && nhom != "KHAC")
            {
                errorMessage = "Nhóm danh mục phải là Cố định (CO_DINH) hoặc Khác (KHAC).";
                return false;
            }
            dto.NhomDanhMuc = nhom;

            return true;
        }
    }
}
