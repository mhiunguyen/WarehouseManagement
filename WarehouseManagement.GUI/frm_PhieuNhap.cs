using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WarehouseManagement.BUS;
using WarehouseManagement.DTO;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Font = System.Drawing.Font;

namespace WarehouseManagement.GUI
{
    public partial class frm_PhieuNhap : Form
    {
        // Giao diện Header (Thông tin chung)
        private TextBox txtMaPN, txtGhiChu;
        private ComboBox cboNhaCungCap, cboThanhToan;
        private Label lblTongTien, lblNhanVien;

        // Giao diện Detail (Chọn sản phẩm)
        private ComboBox cboSanPham, cboKho;
        private TextBox txtSoLuong, txtDonGia;
        private Button btnThemSanPham, btnLuuPhieu;

        // Lưới hiển thị chi tiết
        private DataGridView dgvChiTiet;

        // Xử lý logic
        private DoiTacBUS busDoiTac = new DoiTacBUS();
        private SanPhamBUS busSP = new SanPhamBUS();
        private KhuVucKhoBUS busKho = new KhuVucKhoBUS();
        private PhieuNhapBUS busPN = new PhieuNhapBUS();

        // Biến lưu trữ tạm (chưa lưu xuống DB)
        private PhieuNhapDTO phieuHienTai = new PhieuNhapDTO();

        public frm_PhieuNhap()
        {
            InitializeUI();
            LoadComboBoxes();
            SinhMaPhieuTuDong();

            // Lấy nhân viên từ Session
            if (Session.TaiKhoanHienTai != null)
            {
                lblNhanVien.Text = $"Nhân viên lập: {Session.TaiKhoanHienTai.HoTenNhanVien}";
                phieuHienTai.MaNV = Session.TaiKhoanHienTai.MaNV;
            }
        }

        private void InitializeUI()
        {
            this.Text = "Lập Phiếu Nhập Kho";
            this.BackColor = Color.White;

            // 1. PANEL HEADER (Thông tin hóa đơn)
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 130, Padding = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label { Text = "THÔNG TIN PHIẾU NHẬP", Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(10, 10) };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(CreateLabel("Mã Phiếu:", 20, 50));
            txtMaPN = new TextBox { Location = new Point(100, 48), Width = 150, ReadOnly = true, BackColor = Color.LightYellow };
            pnlHeader.Controls.Add(txtMaPN);

            pnlHeader.Controls.Add(CreateLabel("Nhà CC:", 280, 50));
            cboNhaCungCap = new ComboBox { Location = new Point(360, 48), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlHeader.Controls.Add(cboNhaCungCap);

            pnlHeader.Controls.Add(CreateLabel("Thanh toán:", 590, 50));
            cboThanhToan = new ComboBox { Location = new Point(680, 48), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlHeader.Controls.Add(cboThanhToan);

            pnlHeader.Controls.Add(CreateLabel("Ghi chú:", 20, 90));
            txtGhiChu = new TextBox { Location = new Point(100, 88), Width = 460 };
            pnlHeader.Controls.Add(txtGhiChu);

            lblNhanVien = new Label { Location = new Point(590, 90), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Italic) };
            pnlHeader.Controls.Add(lblNhanVien);


            // 2. PANEL SẢN PHẨM (Chọn hàng đưa vào lưới)
            Panel pnlAdd = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.FromArgb(240, 248, 255), BorderStyle = BorderStyle.FixedSingle };
            Label lblAddTitle = new Label { Text = "CHỌN HÀNG HÓA NHẬP KHO", Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };

            pnlAdd.Controls.Add(lblAddTitle);
            pnlAdd.Controls.Add(CreateLabel("Sản phẩm:", 20, 45));
            cboSanPham = new ComboBox { Location = new Point(100, 43), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cboSanPham.SelectedIndexChanged += CboSanPham_SelectedIndexChanged; // Tự động load giá nhập
            pnlAdd.Controls.Add(cboSanPham);

            pnlAdd.Controls.Add(CreateLabel("Vào Kho:", 370, 45));
            cboKho = new ComboBox { Location = new Point(440, 43), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlAdd.Controls.Add(cboKho);

            pnlAdd.Controls.Add(CreateLabel("Số Lượng:", 610, 45));
            txtSoLuong = new TextBox { Location = new Point(690, 43), Width = 70, Text = "1" };
            pnlAdd.Controls.Add(txtSoLuong);

            pnlAdd.Controls.Add(CreateLabel("Đơn Giá:", 780, 45));
            txtDonGia = new TextBox { Location = new Point(850, 43), Width = 100, Text = "0" };
            pnlAdd.Controls.Add(txtDonGia);

            btnThemSanPham = new Button { Text = "➕ Thêm", Location = new Point(970, 40), Width = 90, Height = 30, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThemSanPham.Click += BtnThemSanPham_Click;
            pnlAdd.Controls.Add(btnThemSanPham);


            // 3. PANEL LƯỚI & TỔNG KẾT
            Panel pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            dgvChiTiet = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            pnlBottom.Controls.Add(dgvChiTiet);

            // Vùng tổng tiền và Lưu
            lblTongTien = new Label { Text = "Tổng Tiền: 0 VNĐ", Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true, Location = new Point(10, 370) };
            pnlBottom.Controls.Add(lblTongTien);

            btnLuuPhieu = new Button { Text = "💾 LƯU PHIẾU NHẬP", Location = new Point(860, 370), Width = 200, Height = 50, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnLuuPhieu.Click += BtnLuuPhieu_Click;
            pnlBottom.Controls.Add(btnLuuPhieu);

            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlAdd);
            this.Controls.Add(pnlHeader);
        }

        private Label CreateLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), AutoSize = true };

        private void frm_PhieuNhap_Load(object sender, EventArgs e)
        {

        }

        // --- LOAD DỮ LIỆU ---
        private void LoadComboBoxes()
        {
            // Nhà cung cấp
            cboNhaCungCap.DataSource = busDoiTac.GetNhaCungCapCombo();
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";

            // Hình thức thanh toán
            cboThanhToan.DataSource = busDoiTac.GetHinhThucThanhToanCombo();
            cboThanhToan.DisplayMember = "TenHTTT";
            cboThanhToan.ValueMember = "MaHTTT";

            // Sản phẩm
            var listSP = busSP.GetAll();
            cboSanPham.DataSource = listSP;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            // Khu vực kho
            cboKho.DataSource = busKho.GetAll();
            cboKho.DisplayMember = "TenKho";
            cboKho.ValueMember = "MaKho";
        }

        private void SinhMaPhieuTuDong()
        {
            // Sinh mã phiếu ngẫu nhiên theo thời gian thực (VD: PN2604051015)
            txtMaPN.Text = "PN" + DateTime.Now.ToString("ddMMyyHHmmss");
        }

        // Tự động load Giá Nhập gợi ý khi chọn Sản Phẩm
        private void CboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem != null && cboSanPham.SelectedItem is SanPhamDTO sp)
            {
                txtDonGia.Text = sp.GiaNhap.ToString("G29"); // Ép về số nguyên hiển thị cho đẹp
            }
        }

        // --- LOGIC THÊM HÀNG VÀO LƯỚI TẠM ---
        private void BtnThemSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboSanPham.SelectedItem == null || cboKho.SelectedItem == null)
                    throw new Exception("Vui lòng chọn Sản phẩm và Khu vực kho!");

                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                    throw new Exception("Số lượng phải là số nguyên lớn hơn 0!");

                if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
                    throw new Exception("Đơn giá không hợp lệ!");

                SanPhamDTO sp = (SanPhamDTO)cboSanPham.SelectedItem;
                DataRowView kho = (DataRowView)cboKho.SelectedItem;

                // Kiểm tra xem sản phẩm trong kho này đã có trong lưới chưa
                var itemTonTai = phieuHienTai.ChiTietList.FirstOrDefault(x => x.MaSP == sp.MaSP && x.MaKho == kho["MaKho"].ToString());

                if (itemTonTai != null)
                {
                    // Đã có -> Cộng dồn số lượng
                    itemTonTai.SoLuong += soLuong;
                    itemTonTai.ThanhTien = itemTonTai.SoLuong * itemTonTai.DonGia;
                }
                else
                {
                    // Chưa có -> Thêm mới
                    phieuHienTai.ChiTietList.Add(new ChiTietPhieuNhapDTO
                    {
                        MaSP = sp.MaSP,
                        TenSP = sp.TenSP,
                        MaKho = kho["MaKho"].ToString(),
                        TenKho = kho["TenKho"].ToString(),
                        SoLuong = soLuong,
                        DonGia = donGia,
                        ThanhTien = soLuong * donGia
                    });
                }

                RefreshLưới();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshLưới()
        {
            // Reset binding để DGV cập nhật dữ liệu mới
            dgvChiTiet.DataSource = null;

            // Dùng LINQ để map lại các cột cần hiển thị (ẩn MaSP, MaKho đi cho gọn)
            var displayList = phieuHienTai.ChiTietList.Select(x => new {
                x.TenSP,
                x.TenKho,
                x.SoLuong,
                x.DonGia,
                x.ThanhTien
            }).ToList();

            dgvChiTiet.DataSource = displayList;

            // Rename cột cho đẹp
            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["TenSP"].HeaderText = "Sản Phẩm";
                dgvChiTiet.Columns["TenKho"].HeaderText = "Vào Kho";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số Lượng";
                dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn Giá";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            }

            // Tính tổng tiền
            decimal tongTien = phieuHienTai.ChiTietList.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"Tổng Tiền: {tongTien:N0} VNĐ";
        }

        // --- HÀM XUẤT PDF CÓ HỖ TRỢ TIẾNG VIỆT ---
        private void XuatPhieuNhapPDF(PhieuNhapDTO phieu, string filePath)
        {
            // 1. Lấy font Arial từ thư mục Windows để hỗ trợ Unicode tiếng Việt
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontBold = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Font fontItalic = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.ITALIC);

            // 2. Khởi tạo Document (Khổ A4, Canh lề 30px)
            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            // 3. Vẽ Tiêu đề
            Paragraph title = new Paragraph("PHIẾU NHẬP KHO", fontTitle) { Alignment = Element.ALIGN_CENTER };
            doc.Add(title);
            doc.Add(new Paragraph($"Mã phiếu: {phieu.MaPN}", fontItalic) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(" ")); // Dòng trống cách dòng

            // 4. Vẽ Thông tin Header
            doc.Add(new Paragraph($"Nhà cung cấp: {cboNhaCungCap.Text}", fontNormal));
            doc.Add(new Paragraph($"Nhân viên lập: {Session.TaiKhoanHienTai.HoTenNhanVien}", fontNormal));
            doc.Add(new Paragraph($"Ngày lập: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", fontNormal));
            doc.Add(new Paragraph($"Hình thức TT: {cboThanhToan.Text}", fontNormal));
            doc.Add(new Paragraph($"Ghi chú: {phieu.GhiChu}", fontNormal));
            doc.Add(new Paragraph(" "));

            // 5. Vẽ Bảng Chi Tiết (5 cột)
            PdfPTable table = new PdfPTable(5);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 3f, 2f, 1.5f, 2f, 2f }); // Tỷ lệ độ rộng các cột

            // Header Bảng
            string[] headers = { "Sản phẩm", "Vào kho", "Số lượng", "Đơn giá", "Thành tiền" };
            foreach (var h in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(h, fontBold))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    Padding = 8
                };
                table.AddCell(cell);
            }

            // Data Bảng
            foreach (var ct in phieu.ChiTietList)
            {
                table.AddCell(new PdfPCell(new Phrase(ct.TenSP, fontNormal)) { Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.TenKho, fontNormal)) { Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.SoLuong.ToString(), fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.DonGia.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.ThanhTien.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
            }

            doc.Add(table);
            doc.Add(new Paragraph(" "));

            // 6. Vẽ Footer Tổng Tiền
            Paragraph total = new Paragraph($"Tổng cộng: {phieu.TongTien.ToString("N0")} VNĐ", fontBold) { Alignment = Element.ALIGN_RIGHT };
            doc.Add(total);
            doc.Add(new Paragraph(" "));

            // 7. Vẽ Khu vực Ký Tên (Bảng ẩn viền)
            PdfPTable sigTable = new PdfPTable(2);
            sigTable.WidthPercentage = 100;

            PdfPCell sigGiao = new PdfPCell(new Phrase("Người giao hàng\n(Ký, ghi rõ họ tên)", fontBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER };
            PdfPCell sigNhan = new PdfPCell(new Phrase("Người lập phiếu\n(Ký, ghi rõ họ tên)", fontBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER };

            sigTable.AddCell(sigGiao);
            sigTable.AddCell(sigNhan);
            doc.Add(sigTable);

            doc.Close();
        }

        // --- CẬP NHẬT LẠI NÚT LƯU PHIẾU ---
        // Ghi đè thay thế hoàn toàn hàm BtnLuuPhieu_Click ở bước trước
        private void BtnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (phieuHienTai.ChiTietList.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có sản phẩm nào!", "Cảnh báo");
                return;
            }

            try
            {
                phieuHienTai.MaPN = txtMaPN.Text;
                phieuHienTai.MaNCC = cboNhaCungCap.SelectedValue.ToString();
                phieuHienTai.MaHTTT = Convert.ToInt32(cboThanhToan.SelectedValue);
                phieuHienTai.GhiChu = txtGhiChu.Text;

                if (busPN.LuuPhieuNhap(phieuHienTai))
                {
                    // LƯU DB XONG -> HỎI XUẤT PDF
                    DialogResult rs = MessageBox.Show("Lưu Phiếu Nhập & Cập nhật Tồn kho thành công!\nBạn có muốn xuất hóa đơn PDF không?", "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (rs == DialogResult.Yes)
                    {
                        using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf", FileName = $"{phieuHienTai.MaPN}.pdf" })
                        {
                            if (sfd.ShowDialog() == DialogResult.OK)
                            {
                                XuatPhieuNhapPDF(phieuHienTai, sfd.FileName);
                                MessageBox.Show("Xuất PDF thành công!");
                                System.Diagnostics.Process.Start(sfd.FileName); // Mở file PDF lên xem ngay
                            }
                        }
                    }

                    // Reset Form
                    SinhMaPhieuTuDong();
                    txtGhiChu.Clear();
                    phieuHienTai.ChiTietList.Clear();
                    RefreshLưới();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Transaction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}