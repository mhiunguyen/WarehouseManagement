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
    public class PhieuNhapBUS
    {
        private PhieuNhapDAO dao = new PhieuNhapDAO();

        public DataTable GetAll()
        {
            return dao.GetAll();
        }

        public bool LuuPhieuNhap(PhieuNhapDTO phieu)
        {
            if (phieu.ChiTietList == null || phieu.ChiTietList.Count == 0)
            {
                throw new Exception("Phiếu nhập phải có ít nhất 1 sản phẩm!");
            }

            // Tự động tính lại tổng tiền để đảm bảo tính chính xác
            decimal tongTienKiemTra = 0;
            foreach (var ct in phieu.ChiTietList)
            {
                if (ct.SoLuong <= 0) throw new Exception($"Sản phẩm {ct.MaSP} có số lượng không hợp lệ!");
                if (ct.DonGia < 0) throw new Exception($"Sản phẩm {ct.MaSP} có đơn giá không hợp lệ!");

                ct.ThanhTien = ct.SoLuong * ct.DonGia;
                tongTienKiemTra += ct.ThanhTien;
            }

            phieu.TongTien = tongTienKiemTra;

            // Đẩy xuống DAO để chạy Transaction
            return dao.InsertTransaction(phieu);
        }
    }
}
