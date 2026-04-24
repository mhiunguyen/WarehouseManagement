using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int MaLoai { get; set; }
        public int MaDVT { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int TonToiThieu { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }

        // Thuộc tính mở rộng để hiển thị trên DataGridView
        public string TenLoai { get; set; }
        public string TenDVT { get; set; }
    }
}
