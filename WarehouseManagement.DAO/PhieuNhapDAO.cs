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
    public class PhieuNhapDAO
    {
        private DatabaseHelper db = new DatabaseHelper();

        // Lấy danh sách phiếu nhập hiển thị lên Grid
        public DataTable GetAll()
        {
            return db.ExecuteQuery("SELECT pn.MaPN, ncc.TenNCC, nv.HoTen, ht.TenHTTT, pn.NgayNhap, pn.TongTien, pn.GhiChu " +
                                   "FROM PhieuNhap pn " +
                                   "INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC " +
                                   "INNER JOIN NhanVien nv ON pn.MaNV = nv.MaNV " +
                                   "INNER JOIN HinhThucThanhToan ht ON pn.MaHTTT = ht.MaHTTT " +
                                   "ORDER BY pn.NgayNhap DESC");
        }

        // Lưu phiếu nhập với Transaction
        public bool InsertTransaction(PhieuNhapDTO phieu)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                // Bắt đầu Transaction
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Lưu Header (Bảng PhieuNhap)
                        using (SqlCommand cmdHeader = new SqlCommand("sp_PhieuNhap_Insert", conn, trans))
                        {
                            cmdHeader.CommandType = CommandType.StoredProcedure;
                            cmdHeader.Parameters.AddWithValue("@MaPN", phieu.MaPN);
                            cmdHeader.Parameters.AddWithValue("@MaNCC", phieu.MaNCC);
                            cmdHeader.Parameters.AddWithValue("@MaNV", phieu.MaNV);
                            cmdHeader.Parameters.AddWithValue("@MaHTTT", phieu.MaHTTT);
                            cmdHeader.Parameters.AddWithValue("@TongTien", phieu.TongTien);
                            cmdHeader.Parameters.AddWithValue("@GhiChu", phieu.GhiChu ?? (object)DBNull.Value);

                            cmdHeader.ExecuteNonQuery();
                        }

                        // 2. Lưu danh sách Chi Tiết (Bảng ChiTietPhieuNhap)
                        // Note: Trigger SQL sẽ tự động cộng tồn kho ngay sau mỗi lệnh Insert này
                        foreach (var ct in phieu.ChiTietList)
                        {
                            using (SqlCommand cmdDetail = new SqlCommand("sp_ChiTietPhieuNhap_Insert", conn, trans))
                            {
                                cmdDetail.CommandType = CommandType.StoredProcedure;
                                cmdDetail.Parameters.AddWithValue("@MaPN", phieu.MaPN);
                                cmdDetail.Parameters.AddWithValue("@MaSP", ct.MaSP);
                                cmdDetail.Parameters.AddWithValue("@MaKho", ct.MaKho);
                                cmdDetail.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdDetail.Parameters.AddWithValue("@DonGia", ct.DonGia);

                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        // 3. Nếu mọi thứ thành công, Commit xác nhận lưu xuống DB
                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Nếu có bất kỳ lỗi gì, Rollback hủy toàn bộ thao tác
                        trans.Rollback();
                        throw new Exception("Lỗi khi lưu phiếu nhập (Transaction bị hủy): " + ex.Message);
                    }
                }
            }
        }
    }
}