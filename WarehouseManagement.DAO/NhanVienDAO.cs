using System;
using System.Data;
using System.Data.SqlClient;
using WarehouseManagement.DTO;

namespace WarehouseManagement.DAO
{
    public class NhanVienDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // 1. Lấy toàn bộ danh sách nhân viên
        public DataTable GetAllNhanVien() => db.ExecuteQuery("SELECT * FROM NhanVien");

        // 2. Thêm nhân viên mới
        public bool Insert(NhanVienDTO nv)
        {
            string sql = @"INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, SDT, ChucVu, TrangThai) 
                           VALUES (@HoTen, @NgaySinh, @GioiTinh, @SDT, @ChucVu, @TrangThai)";
            SqlParameter[] p = {
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", nv.NgaySinh),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@ChucVu", nv.ChucVu),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };
            return db.ExecuteNonQuery(sql, p) > 0;
        }

        // 3. Sửa thông tin nhân viên
        public bool Update(NhanVienDTO nv)
        {
            string sql = @"UPDATE NhanVien 
                           SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, 
                               SDT=@SDT, ChucVu=@ChucVu, TrangThai=@TrangThai 
                           WHERE MaNV=@MaNV";
            SqlParameter[] p = {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", nv.NgaySinh),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@ChucVu", nv.ChucVu),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };
            return db.ExecuteNonQuery(sql, p) > 0;
        }

        // 4. Cho nghỉ việc (Xóa mềm - Chỉ đổi trạng thái, không xóa dữ liệu)
        // Lưu ý: Nếu nhân viên nghỉ việc, ta phải khóa luôn tài khoản đăng nhập của họ
        public bool XoaMemNhanVien(int maNV)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Đổi trạng thái nhân viên = 0 (Nghỉ việc)
                        SqlCommand cmdNV = new SqlCommand("UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @MaNV", conn, trans);
                        cmdNV.Parameters.AddWithValue("@MaNV", maNV);
                        cmdNV.ExecuteNonQuery();

                        // Khóa luôn tài khoản đăng nhập (TrangThai = 0)
                        SqlCommand cmdUser = new SqlCommand("UPDATE NguoiDung SET TrangThai = 0 WHERE MaNV = @MaNV", conn, trans);
                        cmdUser.Parameters.AddWithValue("@MaNV", maNV);
                        cmdUser.ExecuteNonQuery();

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