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
    public class NguoiDungDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Kiểm tra đăng nhập
        public NguoiDungDTO DangNhap(string tenDangNhap, string matKhauHash)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhauHash)
            };

            DataTable dt = db.ExecuteQuery("sp_NguoiDung_DangNhap", parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new NguoiDungDTO
                {
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    MaNV = Convert.ToInt32(row["MaNV"]),
                    HoTenNhanVien = row["HoTen"].ToString(),
                    MaVaiTro = Convert.ToInt32(row["MaVaiTro"]),
                    TenVaiTro = row["TenVaiTro"].ToString()
                };
            }
            return null; // Trả về null nếu sai tài khoản/mật khẩu
        }

        // Lấy danh sách quyền theo vai trò
        public List<QuyenDTO> LayDanhSachQuyen(int maVaiTro)
        {
            List<QuyenDTO> listQuyen = new List<QuyenDTO>();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaVaiTro", maVaiTro)
            };

            DataTable dt = db.ExecuteQuery("sp_Quyen_GetByVaiTro", parameters);

            foreach (DataRow row in dt.Rows)
            {
                listQuyen.Add(new QuyenDTO
                {
                    MaQuyen = row["MaQuyen"].ToString(),
                    TenQuyen = row["TenQuyen"].ToString()
                });
            }
            return listQuyen;
        }
        // Lấy danh sách tất cả tài khoản kèm tên nhân viên và vai trò
        public DataTable GetDanhSachTaiKhoan()
        {
            string sql = @"
        SELECT nd.TenDangNhap, nv.HoTen, vt.TenVaiTro, 
               CASE WHEN nd.TrangThai = 1 THEN N'Hoạt động' ELSE N'Bị khóa' END AS TrangThai
        FROM NguoiDung nd
        JOIN NhanVien nv ON nd.MaNV = nv.MaNV
        JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro";
            return db.ExecuteQuery(sql);
        }

        // Lấy danh sách những nhân viên CHƯA CÓ tài khoản để cấp mới
        public DataTable GetNhanVienChuaCoTaiKhoan()
        {
            string sql = "SELECT MaNV, HoTen FROM NhanVien WHERE MaNV NOT IN (SELECT MaNV FROM NguoiDung)";
            return db.ExecuteQuery(sql);
        }

        // Thêm tài khoản mới
        public bool ThemTaiKhoan(int maNV, int maVaiTro, string tenDangNhap, string matKhauHash)
        {
            string sql = "INSERT INTO NguoiDung (MaNV, MaVaiTro, TenDangNhap, MatKhau, TrangThai) VALUES (@MaNV, @MaVaiTro, @TenDangNhap, @MatKhau, 1)";
            SqlParameter[] p = {
        new SqlParameter("@MaNV", maNV),
        new SqlParameter("@MaVaiTro", maVaiTro),
        new SqlParameter("@TenDangNhap", tenDangNhap),
        new SqlParameter("@MatKhau", matKhauHash)
    };
            return db.ExecuteNonQuery(sql, p) > 0;
        }
    }
}