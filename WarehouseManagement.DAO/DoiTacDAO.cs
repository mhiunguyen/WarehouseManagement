using System.Data;

namespace WarehouseManagement.DAO
{
    public class DoiTacDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetNhaCungCapCombo() => db.ExecuteQuery("SELECT MaNCC, TenNCC FROM NhaCungCap");
        public DataTable GetHinhThucThanhToanCombo() => db.ExecuteQuery("SELECT MaHTTT, TenHTTT FROM HinhThucThanhToan");
        public DataTable GetKhachHangCombo() => db.ExecuteQuery("SELECT MaKH, TenKH FROM KhachHang");
        public DataTable GetLyDoXuatCombo() => db.ExecuteQuery("SELECT MaLyDo, TenLyDo FROM LyDoXuat");
    }
}