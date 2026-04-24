using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseManagement.DTO;

namespace WarehouseManagement.DAO
{
    public class PhieuXuatDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Lấy danh sách phiếu xuất hiển thị lên Grid
        public DataTable GetAll()
        {
            return db.ExecuteQuery("SELECT px.MaPX, kh.TenKH, nv.HoTen, ld.TenLyDo, px.NgayXuat, px.TongTien, px.GhiChu " +
                                   "FROM PhieuXuat px " +
                                   "INNER JOIN KhachHang kh ON px.MaKH = kh.MaKH " +
                                   "INNER JOIN NhanVien nv ON px.MaNV = nv.MaNV " +
                                   "INNER JOIN LyDoXuat ld ON px.MaLyDo = ld.MaLyDo " +
                                   "ORDER BY px.NgayXuat DESC");
        }

        // Kiểm tra tồn kho theo Mã Sản Phẩm + Mã Kho
        public int KiemTraTonKho(string maSP, string maKho)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSP", maSP),
                new SqlParameter("@MaKho", maKho)
            };

            // Lấy cột SoLuongTon từ SP
            object result = db.ExecuteScalar("sp_TonKho_CheckSoLuong", parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        // Lưu phiếu xuất với Transaction
        public bool InsertTransaction(PhieuXuatDTO phieu)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Lưu Header (Bảng PhieuXuat)
                        using (SqlCommand cmdHeader = new SqlCommand("sp_PhieuXuat_Insert", conn, trans))
                        {
                            cmdHeader.CommandType = CommandType.StoredProcedure;
                            cmdHeader.Parameters.AddWithValue("@MaPX", phieu.MaPX);
                            cmdHeader.Parameters.AddWithValue("@MaKH", phieu.MaKH);
                            cmdHeader.Parameters.AddWithValue("@MaNV", phieu.MaNV);
                            cmdHeader.Parameters.AddWithValue("@MaLyDo", phieu.MaLyDo);
                            cmdHeader.Parameters.AddWithValue("@TongTien", phieu.TongTien);
                            cmdHeader.Parameters.AddWithValue("@GhiChu", phieu.GhiChu ?? (object)DBNull.Value);

                            cmdHeader.ExecuteNonQuery();
                        }

                        // 2. Lưu danh sách Chi Tiết (Bảng ChiTietPhieuXuat)
                        // Note: Trigger SQL sẽ tự động TRỪ tồn kho ngay sau mỗi lệnh Insert này
                        foreach (var ct in phieu.ChiTietList)
                        {
                            using (SqlCommand cmdDetail = new SqlCommand("sp_ChiTietPhieuXuat_Insert", conn, trans))
                            {
                                cmdDetail.CommandType = CommandType.StoredProcedure;
                                cmdDetail.Parameters.AddWithValue("@MaPX", phieu.MaPX);
                                cmdDetail.Parameters.AddWithValue("@MaSP", ct.MaSP);
                                cmdDetail.Parameters.AddWithValue("@MaKho", ct.MaKho);
                                cmdDetail.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdDetail.Parameters.AddWithValue("@DonGia", ct.DonGia);

                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        // 3. Commit
                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Rollback
                        trans.Rollback();
                        throw new Exception("Lỗi khi lưu phiếu xuất (Transaction bị hủy): " + ex.Message);
                    }
                }
            }
        }
    }
}