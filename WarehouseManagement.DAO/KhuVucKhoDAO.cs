using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DTO;
using System.Data;
using System.Data.SqlClient;

namespace WarehouseManagement.DAO
{
    public class KhuVucKhoDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        public DataTable GetAll() => db.ExecuteQuery("sp_KhuVucKho_GetAll");

        public bool Insert(KhuVucKhoDTO k)
        {
            SqlParameter[] p = {
                new SqlParameter("@MaKho", k.MaKho), new SqlParameter("@TenKho", k.TenKho),
                new SqlParameter("@ViTri", k.ViTri ?? (object)DBNull.Value),
                new SqlParameter("@SucChuaToiDa", k.SucChuaToiDa ?? (object)DBNull.Value),
                new SqlParameter("@GhiChu", k.GhiChu ?? (object)DBNull.Value)
            };
            return db.ExecuteNonQuery("sp_KhuVucKho_Insert", p) > 0;
        }

        public bool Update(KhuVucKhoDTO k)
        {
            SqlParameter[] p = {
                new SqlParameter("@MaKho", k.MaKho), new SqlParameter("@TenKho", k.TenKho),
                new SqlParameter("@ViTri", k.ViTri ?? (object)DBNull.Value),
                new SqlParameter("@SucChuaToiDa", k.SucChuaToiDa ?? (object)DBNull.Value),
                new SqlParameter("@GhiChu", k.GhiChu ?? (object)DBNull.Value)
            };
            return db.ExecuteNonQuery("sp_KhuVucKho_Update", p) > 0;
        }

        public void Delete(string maKho)
        {
            db.ExecuteNonQuery("sp_KhuVucKho_Delete", new SqlParameter[] { new SqlParameter("@MaKho", maKho) });
        }
    }
}