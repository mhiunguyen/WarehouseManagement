using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DAO;

namespace WarehouseManagement.BUS
{
    public class TrangChuBUS
    {
        private TrangChuDAO dao = new TrangChuDAO();

        public void LaySoLieuTongQuan(out int tongSP, out int pnHomNay, out int pxHomNay, out decimal giaTriTon)
        {
            dao.LaySoLieuTongQuan(out tongSP, out pnHomNay, out pxHomNay, out giaTriTon);
        }

        public DataTable LayThongKeNhap7Ngay() => dao.LayThongKe7Ngay("PhieuNhap", "NgayNhap");
        public DataTable LayThongKeXuat7Ngay() => dao.LayThongKe7Ngay("PhieuXuat", "NgayXuat");
        public DataTable Lay5PhieuNhap() => dao.Lay5PhieuMoiNhat("PhieuNhap", "NgayNhap", "MaPN");
        public DataTable Lay5PhieuXuat() => dao.Lay5PhieuMoiNhat("PhieuXuat", "NgayXuat", "MaPX");
        public DataTable LayCanhBaoTonKho() => dao.LayCanhBaoTonKho();
    }
}