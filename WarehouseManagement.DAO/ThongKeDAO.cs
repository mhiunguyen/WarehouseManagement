using System;
using System.Data;
using System.Data.SqlClient;

namespace WarehouseManagement.DAO
{
    public class ThongKeDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // 1. Lấy 3 chỉ số thẻ Card: Tổng Doanh thu, Lãi gộp, Số đơn hàng
        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    ISNULL(SUM(ctx.ThanhTien), 0) AS TongDoanhThu,
                    ISNULL(SUM(ctx.ThanhTien - (ctx.SoLuong * sp.GiaNhap)), 0) AS TongLaiGop,
                    COUNT(DISTINCT px.MaPX) AS TongSoDon
                FROM PhieuXuat px
                JOIN ChiTietPhieuXuat ctx ON px.MaPX = ctx.MaPX
                JOIN SanPham sp ON ctx.MaSP = sp.MaSP
                WHERE CAST(px.NgayXuat AS DATE) >= @TuNgay 
                  AND CAST(px.NgayXuat AS DATE) <= @DenNgay";

            SqlParameter[] p = {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };
            return db.ExecuteQuery(query, p);
        }

        // 2. Lấy Top Sản phẩm bán chạy (dùng cho DataGridView và Biểu đồ Tròn)
        public DataTable GetTopSanPham(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT TOP 10 
                    sp.TenSP, 
                    SUM(ctx.SoLuong) AS SoLuongBan,
                    SUM(ctx.ThanhTien) AS DoanhThu
                FROM ChiTietPhieuXuat ctx
                JOIN PhieuXuat px ON px.MaPX = ctx.MaPX
                JOIN SanPham sp ON sp.MaSP = ctx.MaSP
                WHERE CAST(px.NgayXuat AS DATE) >= @TuNgay 
                  AND CAST(px.NgayXuat AS DATE) <= @DenNgay
                GROUP BY sp.TenSP
                ORDER BY DoanhThu DESC";

            SqlParameter[] p = {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };
            return db.ExecuteQuery(query, p);
        }
    }
}