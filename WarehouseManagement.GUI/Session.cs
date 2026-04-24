using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DTO;

namespace WarehouseManagement.GUI
{
    public static class Session
    {
        public static NguoiDungDTO TaiKhoanHienTai { get; set; }
        public static List<string> DanhSachQuyen { get; set; } = new List<string>();

        // Hàm kiểm tra quyền nhanh
        public static bool CheckQuyen(string maQuyen)
        {
            // Nếu là Quản lý kho (MaVaiTro = 1) thì luôn có full quyền (tuỳ chọn thiết kế, ở đây ta cứ check theo list cho an toàn)
            return DanhSachQuyen.Contains(maQuyen);
        }

        // Đăng xuất
        public static void Clear()
        {
            TaiKhoanHienTai = null;
            DanhSachQuyen.Clear();
        }
    }
}