using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace WarehouseManagement.DAO
{
    public class DanhMucDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Dùng SQL thuần cho nhanh với các bảng danh mục cơ bản
        public DataTable GetLoaiSanPham() => db.ExecuteQuery("SELECT MaLoai, TenLoai FROM LoaiSanPham");
        public DataTable GetDonViTinh() => db.ExecuteQuery("SELECT MaDVT, TenDVT FROM DonViTinh");
    }
}