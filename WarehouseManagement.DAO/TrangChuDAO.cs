using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DAO
{
    public class TrangChuDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // 1. Lấy 4 chỉ số tổng quan
        public void LaySoLieuTongQuan(out int tongSP, out int pnHomNay, out int pxHomNay, out decimal giaTriTon)
        {
            tongSP = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM SanPham") ?? 0);

            pnHomNay = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM PhieuNhap WHERE CAST(NgayNhap AS DATE) = CAST(GETDATE() AS DATE)") ?? 0);

            pxHomNay = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM PhieuXuat WHERE CAST(NgayXuat AS DATE) = CAST(GETDATE() AS DATE)") ?? 0);

            giaTriTon = Convert.ToDecimal(db.ExecuteScalar("SELECT ISNULL(SUM(GiaTriTon), 0) FROM vw_TonKhoHienTai") ?? 0);
        }

        // 2. Lấy dữ liệu biểu đồ Nhập/Xuất 7 ngày qua
        public DataTable LayThongKe7Ngay(string loaiPhieu, string cotNgay)
        {
            string query = $@"
                SELECT CAST({cotNgay} AS DATE) AS Ngay, SUM(TongTien) AS TongTien
                FROM {loaiPhieu}
                WHERE {cotNgay} >= DATEADD(day, -6, CAST(GETDATE() AS DATE))
                GROUP BY CAST({cotNgay} AS DATE)
                ORDER BY Ngay ASC";
            return db.ExecuteQuery(query);
        }

        // 3. Lấy 5 phiếu mới nhất
        public DataTable Lay5PhieuMoiNhat(string bang, string cotNgay, string cotMa)
        {
            return db.ExecuteQuery($"SELECT TOP 5 {cotMa}, {cotNgay}, TongTien FROM {bang} ORDER BY {cotNgay} DESC");
        }

        // 4. Cảnh báo tồn kho
        public DataTable LayCanhBaoTonKho()
        {
            return db.ExecuteQuery(@"
                SELECT sp.MaSP, sp.TenSP, ISNULL(SUM(tk.SoLuongTon), 0) AS TongTon, sp.TonToiThieu
                FROM SanPham sp
                LEFT JOIN TonKho tk ON sp.MaSP = tk.MaSP
                GROUP BY sp.MaSP, sp.TenSP, sp.TonToiThieu
                HAVING ISNULL(SUM(tk.SoLuongTon), 0) <= sp.TonToiThieu");
        }
    }
}
