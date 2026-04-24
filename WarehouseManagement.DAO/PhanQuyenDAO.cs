using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WarehouseManagement.DAO
{
    public class PhanQuyenDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Lấy danh sách các chức danh (Quản lý, NV Nhập, NV Xuất...)
        public DataTable GetAllVaiTro() => db.ExecuteQuery("SELECT * FROM VaiTro");

        // Lấy danh sách tất cả các quyền có trong hệ thống
        public DataTable GetAllQuyen() => db.ExecuteQuery("SELECT * FROM Quyen ORDER BY NhomQuyen");

        // Lấy danh sách các quyền mã 1 vai trò đang sở hữu
        public DataTable GetQuyenByVaiTro(int maVaiTro) => db.ExecuteQuery($"SELECT MaQuyen FROM VaiTro_Quyen WHERE MaVaiTro = {maVaiTro}");

        // Cập nhật lại toàn bộ bảng quyền cho 1 vai trò bằng Transaction (Xóa cũ -> Thêm mới)
        public bool UpdatePhanQuyen(int maVaiTro, List<string> listMaQuyen)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Xóa sạch các quyền cũ của Vai trò này
                        SqlCommand cmdDelete = new SqlCommand("DELETE FROM VaiTro_Quyen WHERE MaVaiTro = @MaVaiTro", conn, trans);
                        cmdDelete.Parameters.AddWithValue("@MaVaiTro", maVaiTro);
                        cmdDelete.ExecuteNonQuery();

                        // 2. Insert lại danh sách quyền mới được tích Checkbox
                        if (listMaQuyen.Count > 0)
                        {
                            string insertQuery = "INSERT INTO VaiTro_Quyen (MaVaiTro, MaQuyen) VALUES (@MaVaiTro, @MaQuyen)";
                            SqlCommand cmdInsert = new SqlCommand(insertQuery, conn, trans);
                            cmdInsert.Parameters.Add("@MaVaiTro", SqlDbType.Int);
                            cmdInsert.Parameters.Add("@MaQuyen", SqlDbType.VarChar, 50);

                            foreach (string mq in listMaQuyen)
                            {
                                cmdInsert.Parameters["@MaVaiTro"].Value = maVaiTro;
                                cmdInsert.Parameters["@MaQuyen"].Value = mq;
                                cmdInsert.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}