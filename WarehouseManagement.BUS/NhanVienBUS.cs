using System;
using System.Data;
using WarehouseManagement.DAO;
using WarehouseManagement.DTO;

namespace WarehouseManagement.BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAO dao = new NhanVienDAO();

        public DataTable GetAllNhanVien() => dao.GetAllNhanVien();

        public bool Save(NhanVienDTO nv, bool isAdd)
        {
            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Họ tên không được để trống!");
            if (string.IsNullOrWhiteSpace(nv.SDT))
                throw new Exception("Số điện thoại không được để trống!");

            return isAdd ? dao.Insert(nv) : dao.Update(nv);
        }

        public bool XoaNhanVien(int maNV)
        {
            return dao.XoaMemNhanVien(maNV);
        }
    }
}