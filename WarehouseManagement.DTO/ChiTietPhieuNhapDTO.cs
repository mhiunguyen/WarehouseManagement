using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public string MaPN { get; set; }
        public string MaSP { get; set; }
        public string MaKho { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        // Mở rộng
        public string TenSP { get; set; }
        public string TenKho { get; set; }
    }
}
