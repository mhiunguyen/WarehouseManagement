using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class NguoiDungDTO
    {
        public int MaNguoiDung { get; set; }
        public int MaNV { get; set; }
        public int MaVaiTro { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public bool TrangThai { get; set; }

        // Các thuộc tính mở rộng lấy từ JOIN để hiển thị lên UI
        public string HoTenNhanVien { get; set; }
        public string TenVaiTro { get; set; }
    }
}
