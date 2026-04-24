using System;
using System.Data;
using WarehouseManagement.DAO;

namespace WarehouseManagement.BUS
{
    public class ThongKeBUS
    {
        private ThongKeDAO dao = new ThongKeDAO();

        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay) => dao.GetTongQuan(tuNgay, denNgay);
        public DataTable GetTopSanPham(DateTime tuNgay, DateTime denNgay) => dao.GetTopSanPham(tuNgay, denNgay);
    }
}