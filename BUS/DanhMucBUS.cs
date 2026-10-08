using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class DanhMucBUS
    {
        private readonly DanhMucDAL _danhMucDAL;

        public DanhMucBUS()
        {
            _danhMucDAL = new DanhMucDAL();
        }

        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? loai = null)
        {
            if (maNguoiDung <= 0)
                return new List<DanhMucDTO>();

            return _danhMucDAL.GetByUser(maNguoiDung, loai);
        }
    }
}
