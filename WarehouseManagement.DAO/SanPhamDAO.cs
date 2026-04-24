using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DTO;

namespace WarehouseManagement.DAO
{
    public class SanPhamDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        public List<SanPhamDTO> GetAll()
        {
            List<SanPhamDTO> list = new List<SanPhamDTO>();
            DataTable dt = db.ExecuteQuery("sp_SanPham_GetAll");

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanPhamDTO
                {
                    MaSP = row["MaSP"].ToString(),
                    TenSP = row["TenSP"].ToString(),
                    TenLoai = row["TenLoai"].ToString(),
                    TenDVT = row["TenDVT"].ToString(),
                    GiaNhap = Convert.ToDecimal(row["GiaNhap"]),
                    GiaBan = Convert.ToDecimal(row["GiaBan"]),
                    TonToiThieu = Convert.ToInt32(row["TonToiThieu"])
                });
            }
            return list;
        }

        public bool Insert(SanPhamDTO sp)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@MaDVT", sp.MaDVT),
                new SqlParameter("@GiaNhap", sp.GiaNhap),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@TonToiThieu", sp.TonToiThieu),
                new SqlParameter("@MoTa", sp.MoTa ?? (object)DBNull.Value),
                new SqlParameter("@HinhAnh", sp.HinhAnh ?? (object)DBNull.Value)
            };

            return db.ExecuteNonQuery("sp_SanPham_Insert", parameters) > 0;
        }

        public bool Update(SanPhamDTO sp)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@MaDVT", sp.MaDVT),
                new SqlParameter("@GiaNhap", sp.GiaNhap),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@TonToiThieu", sp.TonToiThieu),
                new SqlParameter("@MoTa", sp.MoTa ?? (object)DBNull.Value),
                new SqlParameter("@HinhAnh", sp.HinhAnh ?? (object)DBNull.Value)
            };

            return db.ExecuteNonQuery("sp_SanPham_Update", parameters) > 0;
        }

        public void Delete(string maSP)
        {
            // Trả về Exception nếu dính RAISERROR từ SQL (do hàng còn tồn kho)
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSP", maSP)
            };
            db.ExecuteNonQuery("sp_SanPham_Delete", parameters);
        }
    }
}