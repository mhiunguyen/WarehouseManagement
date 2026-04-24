using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DAO;
using WarehouseManagement.DTO;

namespace WarehouseManagement.BUS
{
    public class NguoiDungBUS
    {
        private NguoiDungDAO dao = new NguoiDungDAO();

        // Hàm băm mật khẩu MD5
        public string GetMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // Format lowercase
                }
                return sb.ToString();
            }
        }

        public NguoiDungDTO DangNhap(string tenDangNhap, string matKhauGoc)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhauGoc))
            {
                throw new Exception("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!");
            }

            // Mã hóa mật khẩu trước khi truyền xuống DAO
            string matKhauHash = GetMD5Hash(matKhauGoc);
            return dao.DangNhap(tenDangNhap, matKhauHash);
        }

        public List<QuyenDTO> LayDanhSachQuyen(int maVaiTro)
        {
            return dao.LayDanhSachQuyen(maVaiTro);
        }
        public DataTable GetDanhSachTaiKhoan() => dao.GetDanhSachTaiKhoan();
        public DataTable GetNhanVienChuaCoTaiKhoan() => dao.GetNhanVienChuaCoTaiKhoan();

        public bool TaoTaiKhoanMoi(int maNV, int maVaiTro, string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                throw new System.Exception("Tên đăng nhập và mật khẩu không được để trống!");

            // Băm mật khẩu trước khi lưu xuống Database
            string matKhauHash = GetMD5Hash(matKhau);

            return dao.ThemTaiKhoan(maNV, maVaiTro, tenDangNhap, matKhauHash);
        }
    }
}