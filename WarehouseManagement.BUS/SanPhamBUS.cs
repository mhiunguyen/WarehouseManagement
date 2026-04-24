using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DAO;
using WarehouseManagement.DTO;

namespace WarehouseManagement.BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAO dao = new SanPhamDAO();

        public List<SanPhamDTO> GetAll()
        {
            return dao.GetAll();
        }

        public bool Insert(SanPhamDTO sp)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(sp.MaSP) || string.IsNullOrWhiteSpace(sp.TenSP))
                throw new Exception("Mã và Tên sản phẩm không được để trống!");

            if (sp.GiaNhap < 0 || sp.GiaBan < 0)
                throw new Exception("Giá nhập và giá bán phải lớn hơn hoặc bằng 0!");

            return dao.Insert(sp);
        }

        public bool Update(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP))
                throw new Exception("Tên sản phẩm không được để trống!");

            if (sp.GiaNhap < 0 || sp.GiaBan < 0)
                throw new Exception("Giá nhập và giá bán phải lớn hơn hoặc bằng 0!");

            return dao.Update(sp);
        }

        public void Delete(string maSP)
        {
            dao.Delete(maSP);
        }
    }
}