using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class TonKhoDTO
    {
        public string MaSP { get; set; }
        public string MaKho { get; set; }
        public int SoLuongTon { get; set; }

        // Thuộc tính mở rộng lấy từ View vw_TonKhoHienTai
        public string TenSP { get; set; }
        public string TenKho { get; set; }
        public decimal GiaTriTon { get; set; }
    }
}
