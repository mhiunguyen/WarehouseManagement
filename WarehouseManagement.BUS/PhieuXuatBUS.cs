using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DAO;
using WarehouseManagement.DTO;

namespace WarehouseManagement.BUS
{
    public class PhieuXuatBUS
    {
        private PhieuXuatDAO dao = new PhieuXuatDAO();

        public DataTable GetAll()
        {
            return dao.GetAll();
        }
        public int LayTonKhoHienTai(string maSP, string maKho) => dao.KiemTraTonKho(maSP, maKho);

        public bool LuuPhieuXuat(PhieuXuatDTO phieu)
        {
            if (phieu.ChiTietList == null || phieu.ChiTietList.Count == 0)
            {
                throw new Exception("Phiếu xuất phải có ít nhất 1 sản phẩm!");
            }

            decimal tongTienKiemTra = 0;

            // KIỂM TRA TỒN KHO TRƯỚC KHI XUẤT
            foreach (var ct in phieu.ChiTietList)
            {
                if (ct.SoLuong <= 0)
                    throw new Exception($"Sản phẩm {ct.MaSP} có số lượng xuất không hợp lệ!");

                int tonHienTai = dao.KiemTraTonKho(ct.MaSP, ct.MaKho);
                if (ct.SoLuong > tonHienTai)
                {
                    throw new Exception($"Lỗi: Sản phẩm {ct.MaSP} xuất {ct.SoLuong} nhưng trong kho chỉ còn {tonHienTai}!");
                }

                ct.ThanhTien = ct.SoLuong * ct.DonGia;
                tongTienKiemTra += ct.ThanhTien;
            }

            phieu.TongTien = tongTienKiemTra;

            return dao.InsertTransaction(phieu);
        }
    }
}
