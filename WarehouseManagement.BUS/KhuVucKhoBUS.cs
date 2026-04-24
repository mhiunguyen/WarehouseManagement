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
    public class KhuVucKhoBUS
    {
        private KhuVucKhoDAO dao = new KhuVucKhoDAO();

        public DataTable GetAll() => dao.GetAll();

        public bool Save(KhuVucKhoDTO k, bool isAdd)
        {
            if (string.IsNullOrWhiteSpace(k.MaKho) || string.IsNullOrWhiteSpace(k.TenKho))
                throw new Exception("Mã kho và Tên kho không được để trống!");
            if (k.SucChuaToiDa < 0)
                throw new Exception("Sức chứa không được âm!");

            return isAdd ? dao.Insert(k) : dao.Update(k);
        }

        public void Delete(string maKho)
        {
            if (string.IsNullOrWhiteSpace(maKho)) throw new Exception("Vui lòng chọn kho cần xóa!");
            dao.Delete(maKho);
        }
    }
}