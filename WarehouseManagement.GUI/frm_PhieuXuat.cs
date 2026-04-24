using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using WarehouseManagement.BUS;
using WarehouseManagement.DTO;
using Font = System.Drawing.Font; // Giải quyết xung đột Font WinForms và iTextSharp

namespace WarehouseManagement.GUI
{
    public partial class frm_PhieuXuat : Form
    {
        private TextBox txtMaPX, txtGhiChu;
        private ComboBox cboKhachHang, cboLyDo;
        private Label lblTongTien, lblNhanVien;

        private ComboBox cboSanPham, cboKho;
        private TextBox txtSoLuong, txtDonGia;
        private Label lblTonKhoHT; // Hiển thị tồn kho realtime
        private Button btnThemSanPham, btnLuuPhieu;
        private DataGridView dgvChiTiet;

        private DoiTacBUS busDoiTac = new DoiTacBUS();
        private SanPhamBUS busSP = new SanPhamBUS();
        private KhuVucKhoBUS busKho = new KhuVucKhoBUS();
        private PhieuXuatBUS busPX = new PhieuXuatBUS();

        private PhieuXuatDTO phieuHienTai = new PhieuXuatDTO();

        public frm_PhieuXuat()
        {
            InitializeUI();
            LoadComboBoxes();
            SinhMaPhieuTuDong();

            if (Session.TaiKhoanHienTai != null)
            {
                lblNhanVien.Text = $"Nhân viên xuất: {Session.TaiKhoanHienTai.HoTenNhanVien}";
                phieuHienTai.MaNV = Session.TaiKhoanHienTai.MaNV;
            }
        }

        private void InitializeUI()
        {
            this.Text = "Lập Phiếu Xuất Kho";
            this.BackColor = Color.White;

            // 1. HEADER (Thông tin xuất)
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 130, Padding = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            pnlHeader.Controls.Add(new Label { Text = "THÔNG TIN PHIẾU XUẤT", Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.FromArgb(220, 53, 69), AutoSize = true, Location = new Point(10, 10) });

            pnlHeader.Controls.Add(CreateLabel("Mã Phiếu:", 20, 50));
            txtMaPX = new TextBox { Location = new Point(100, 48), Width = 150, ReadOnly = true, BackColor = Color.LightYellow };
            pnlHeader.Controls.Add(txtMaPX);

            pnlHeader.Controls.Add(CreateLabel("Khách hàng:", 280, 50));
            cboKhachHang = new ComboBox { Location = new Point(360, 48), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlHeader.Controls.Add(cboKhachHang);

            pnlHeader.Controls.Add(CreateLabel("Lý do xuất:", 590, 50));
            cboLyDo = new ComboBox { Location = new Point(680, 48), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlHeader.Controls.Add(cboLyDo);

            pnlHeader.Controls.Add(CreateLabel("Ghi chú:", 20, 90));
            txtGhiChu = new TextBox { Location = new Point(100, 88), Width = 460 };
            pnlHeader.Controls.Add(txtGhiChu);

            lblNhanVien = new Label { Location = new Point(590, 90), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Italic) };
            pnlHeader.Controls.Add(lblNhanVien);

            // 2. PANEL SẢN PHẨM (Chọn hàng & Check Tồn)
            Panel pnlAdd = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(255, 245, 245), BorderStyle = BorderStyle.FixedSingle };
            pnlAdd.Controls.Add(new Label { Text = "CHỌN HÀNG HÓA XUẤT KHO", Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) });

            pnlAdd.Controls.Add(CreateLabel("Sản phẩm:", 20, 45));
            cboSanPham = new ComboBox { Location = new Point(100, 43), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cboSanPham.SelectedIndexChanged += UpdateTonKhoUI;
            pnlAdd.Controls.Add(cboSanPham);

            pnlAdd.Controls.Add(CreateLabel("Từ Kho:", 370, 45));
            cboKho = new ComboBox { Location = new Point(440, 43), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboKho.SelectedIndexChanged += UpdateTonKhoUI;
            pnlAdd.Controls.Add(cboKho);

            // Dòng hiển thị lượng tồn hiện tại
            lblTonKhoHT = new Label { Text = "Tồn: 0", Location = new Point(440, 75), AutoSize = true, ForeColor = Color.Blue, Font = new Font("Arial", 9, FontStyle.Bold) };
            pnlAdd.Controls.Add(lblTonKhoHT);

            pnlAdd.Controls.Add(CreateLabel("Số Lượng:", 610, 45));
            txtSoLuong = new TextBox { Location = new Point(690, 43), Width = 70, Text = "1" };
            pnlAdd.Controls.Add(txtSoLuong);

            pnlAdd.Controls.Add(CreateLabel("Giá Bán:", 780, 45));
            txtDonGia = new TextBox { Location = new Point(850, 43), Width = 100, Text = "0" };
            pnlAdd.Controls.Add(txtDonGia);

            btnThemSanPham = new Button { Text = "➕ Thêm", Location = new Point(970, 40), Width = 90, Height = 30, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThemSanPham.Click += BtnThemSanPham_Click;
            pnlAdd.Controls.Add(btnThemSanPham);

            // 3. PANEL LƯỚI & TỔNG KẾT
            Panel pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            dgvChiTiet = new DataGridView { Dock = DockStyle.Top, Height = 350, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White };
            pnlBottom.Controls.Add(dgvChiTiet);

            lblTongTien = new Label { Text = "Tổng Tiền: 0 VNĐ", Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true, Location = new Point(10, 370) };
            pnlBottom.Controls.Add(lblTongTien);

            btnLuuPhieu = new Button { Text = "💾 LƯU PHIẾU XUẤT", Location = new Point(860, 370), Width = 200, Height = 50, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnLuuPhieu.Click += BtnLuuPhieu_Click;
            pnlBottom.Controls.Add(btnLuuPhieu);

            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlAdd);
            this.Controls.Add(pnlHeader);
        }

        private Label CreateLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), AutoSize = true };

        private void LoadComboBoxes()
        {
            cboKhachHang.DataSource = busDoiTac.GetKhachHangCombo();
            cboKhachHang.DisplayMember = "TenKH"; cboKhachHang.ValueMember = "MaKH";

            cboLyDo.DataSource = busDoiTac.GetLyDoXuatCombo();
            cboLyDo.DisplayMember = "TenLyDo"; cboLyDo.ValueMember = "MaLyDo";

            var listSP = busSP.GetAll();
            cboSanPham.DataSource = listSP;
            cboSanPham.DisplayMember = "TenSP"; cboSanPham.ValueMember = "MaSP";

            cboKho.DataSource = busKho.GetAll();
            cboKho.DisplayMember = "TenKho"; cboKho.ValueMember = "MaKho";
        }

        private void SinhMaPhieuTuDong() => txtMaPX.Text = "PX" + DateTime.Now.ToString("ddMMyyHHmmss");

        // Cập nhật Số lượng tồn và Giá Bán khi người dùng thay đổi ComboBox
        private void UpdateTonKhoUI(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is SanPhamDTO sp && cboKho.SelectedItem is DataRowView kho)
            {
                txtDonGia.Text = sp.GiaBan.ToString("G29"); // Lấy giá bán mặc định

                // Truy vấn DB lấy tồn kho thực tế
                int ton = busPX.LayTonKhoHienTai(sp.MaSP, kho["MaKho"].ToString());
                lblTonKhoHT.Text = $"Tồn: {ton}";
                lblTonKhoHT.ForeColor = ton > 0 ? Color.Blue : Color.Red;
            }
        }

        private void BtnThemSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboSanPham.SelectedItem == null || cboKho.SelectedItem == null) return;

                SanPhamDTO sp = (SanPhamDTO)cboSanPham.SelectedItem;
                DataRowView kho = (DataRowView)cboKho.SelectedItem;

                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                    throw new Exception("Số lượng xuất phải lớn hơn 0!");
                if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
                    throw new Exception("Đơn giá không hợp lệ!");

                // KIỂM TRA TỒN KHO THỰC TẾ TRƯỚC KHI CHO VÀO LƯỚI
                int tonThucTe = busPX.LayTonKhoHienTai(sp.MaSP, kho["MaKho"].ToString());
                var itemTonTai = phieuHienTai.ChiTietList.FirstOrDefault(x => x.MaSP == sp.MaSP && x.MaKho == kho["MaKho"].ToString());

                int tongSoLuongDuKien = soLuong + (itemTonTai != null ? itemTonTai.SoLuong : 0);

                if (tongSoLuongDuKien > tonThucTe)
                {
                    throw new Exception($"Lỗi: Bạn muốn xuất {tongSoLuongDuKien} nhưng trong kho '{kho["TenKho"]}' chỉ còn {tonThucTe} sản phẩm!");
                }

                if (itemTonTai != null)
                {
                    itemTonTai.SoLuong = tongSoLuongDuKien;
                    itemTonTai.ThanhTien = itemTonTai.SoLuong * itemTonTai.DonGia;
                }
                else
                {
                    phieuHienTai.ChiTietList.Add(new ChiTietPhieuXuatDTO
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
            catch (Exception ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void RefreshLưới()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = phieuHienTai.ChiTietList.Select(x => new { x.TenSP, x.TenKho, x.SoLuong, x.DonGia, x.ThanhTien }).ToList();

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["TenSP"].HeaderText = "Sản Phẩm";
                dgvChiTiet.Columns["TenKho"].HeaderText = "Từ Kho";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "SL Xuất";
                dgvChiTiet.Columns["DonGia"].HeaderText = "Giá Xuất";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            }
            lblTongTien.Text = $"Tổng Tiền: {phieuHienTai.ChiTietList.Sum(x => x.ThanhTien):N0} VNĐ";
        }

        private void BtnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (phieuHienTai.ChiTietList.Count == 0) return;

            try
            {
                phieuHienTai.MaPX = txtMaPX.Text;
                phieuHienTai.MaKH = cboKhachHang.SelectedValue.ToString();
                phieuHienTai.MaLyDo = Convert.ToInt32(cboLyDo.SelectedValue);
                phieuHienTai.GhiChu = txtGhiChu.Text;

                // Hàm LuuPhieuXuat ở BUS sẽ gọi Transaction và check tồn kho lần 2 (đề phòng có người khác vừa xuất đi)
                if (busPX.LuuPhieuXuat(phieuHienTai))
                {
                    DialogResult rs = MessageBox.Show("Lưu Phiếu Xuất & Trừ Tồn kho thành công!\nBạn có muốn xuất Hóa đơn/Phiếu Giao Hàng PDF không?", "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (rs == DialogResult.Yes)
                    {
                        using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf", FileName = $"{phieuHienTai.MaPX}.pdf" })
                        {
                            if (sfd.ShowDialog() == DialogResult.OK)
                            {
                                XuatPhieuXuatPDF(phieuHienTai, sfd.FileName);
                                System.Diagnostics.Process.Start(sfd.FileName);
                            }
                        }
                    }

                    SinhMaPhieuTuDong(); txtGhiChu.Clear(); phieuHienTai.ChiTietList.Clear();
                    UpdateTonKhoUI(null, null); // Load lại số tồn hiện tại
                    RefreshLưới();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi Transaction Xuất", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // --- XUẤT PDF PHIẾU GIAO HÀNG (Sử dụng iTextSharp namespace) ---
        private void XuatPhieuXuatPDF(PhieuXuatDTO phieu, string filePath)
        {
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontBold = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Font fontItalic = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.ITALIC);

            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("PHIẾU XUẤT KHO / HÓA ĐƠN BÁN HÀNG", fontTitle) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph($"Số: {phieu.MaPX}", fontItalic) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph($"Khách hàng nhận: {cboKhachHang.Text}", fontNormal));
            doc.Add(new Paragraph($"Nhân viên xuất: {Session.TaiKhoanHienTai.HoTenNhanVien}", fontNormal));
            doc.Add(new Paragraph($"Ngày lập: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}", fontNormal));
            doc.Add(new Paragraph($"Lý do xuất: {cboLyDo.Text}", fontNormal));
            doc.Add(new Paragraph($"Ghi chú: {phieu.GhiChu}", fontNormal));
            doc.Add(new Paragraph(" "));

            PdfPTable table = new PdfPTable(5);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 3f, 2f, 1.5f, 2f, 2f });

            string[] headers = { "Sản phẩm", "Kho xuất", "SL", "Đơn giá", "Thành tiền" };
            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = BaseColor.LIGHT_GRAY, Padding = 8 });
            }

            foreach (var ct in phieu.ChiTietList)
            {
                table.AddCell(new PdfPCell(new Phrase(ct.TenSP, fontNormal)) { Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.TenKho, fontNormal)) { Padding = 5, VerticalAlignment = Element.ALIGN_MIDDLE });
                table.AddCell(new PdfPCell(new Phrase(ct.SoLuong.ToString(), fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(ct.DonGia.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(ct.ThanhTien.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
            }

            doc.Add(table);
            doc.Add(new Paragraph(" "));
            doc.Add(new Paragraph($"Tổng thanh toán: {phieu.TongTien.ToString("N0")} VNĐ", fontBold) { Alignment = Element.ALIGN_RIGHT });
            doc.Add(new Paragraph(" "));

            PdfPTable sigTable = new PdfPTable(2) { WidthPercentage = 100 };
            sigTable.AddCell(new PdfPCell(new Phrase("Khách hàng\n(Ký, ghi rõ họ tên)", fontBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
            sigTable.AddCell(new PdfPCell(new Phrase("Thủ kho xuất\n(Ký, ghi rõ họ tên)", fontBold)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });

            doc.Add(sigTable);
            doc.Close();
        }
    }
}