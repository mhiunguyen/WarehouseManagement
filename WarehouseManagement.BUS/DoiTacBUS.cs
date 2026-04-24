using System.Data;
using WarehouseManagement.DAO;

namespace WarehouseManagement.BUS
{
    public class DoiTacBUS
    {
        private DoiTacDAO dao = new DoiTacDAO();
        public DataTable GetNhaCungCapCombo() => dao.GetNhaCungCapCombo();
        public DataTable GetHinhThucThanhToanCombo() => dao.GetHinhThucThanhToanCombo();
        public DataTable GetKhachHangCombo() => dao.GetKhachHangCombo();
        public DataTable GetLyDoXuatCombo() => dao.GetLyDoXuatCombo();
    }
}