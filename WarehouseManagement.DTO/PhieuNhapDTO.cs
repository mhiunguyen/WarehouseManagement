using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class PhieuNhapDTO
    {
        public string MaPN { get; set; }
        public string MaNCC { get; set; }
        public int MaNV { get; set; }
        public int MaHTTT { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }

        // Mở rộng hiển thị
        public string TenNCC { get; set; }
        public string HoTenNhanVien { get; set; }
        public string TenHTTT { get; set; }

        // Chứa danh sách chi tiết (Dùng khi insert transaction)
        public List<ChiTietPhieuNhapDTO> ChiTietList { get; set; } = new List<ChiTietPhieuNhapDTO>();
    }
}
