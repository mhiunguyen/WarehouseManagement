using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class PhieuXuatDTO
    {
        public string MaPX { get; set; }
        public string MaKH { get; set; }
        public int MaNV { get; set; }
        public int MaLyDo { get; set; }
        public DateTime NgayXuat { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }

        // Mở rộng hiển thị
        public string TenKH { get; set; }
        public string HoTenNhanVien { get; set; }
        public string TenLyDo { get; set; }

        // Chứa danh sách chi tiết
        public List<ChiTietPhieuXuatDTO> ChiTietList { get; set; } = new List<ChiTietPhieuXuatDTO>();
    }
}
