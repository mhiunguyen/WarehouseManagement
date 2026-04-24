using System.Data;
using System.Collections.Generic;
using WarehouseManagement.DAO;

namespace WarehouseManagement.BUS
{
    public class PhanQuyenBUS
    {
        private PhanQuyenDAO dao = new PhanQuyenDAO();

        public DataTable GetAllVaiTro() => dao.GetAllVaiTro();
        public DataTable GetAllQuyen() => dao.GetAllQuyen();

        public List<string> GetQuyenByVaiTro(int maVaiTro)
        {
            DataTable dt = dao.GetQuyenByVaiTro(maVaiTro);
            List<string> list = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(row["MaQuyen"].ToString());
            }
            return list;
        }

        public bool UpdatePhanQuyen(int maVaiTro, List<string> listMaQuyen)
        {
            return dao.UpdatePhanQuyen(maVaiTro, listMaQuyen);
        }
    }
}