using System.Data;
using WarehouseManagement.DAO;

namespace WarehouseManagement.BUS
{
    public class DanhMucBUS
    {
        private DanhMucDAO dao = new DanhMucDAO();
        public DataTable GetLoaiSanPham() => dao.GetLoaiSanPham();
        public DataTable GetDonViTinh() => dao.GetDonViTinh();
    }
}