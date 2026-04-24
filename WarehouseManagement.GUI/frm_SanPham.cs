using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml; // Thư viện EPPlus xuất Excel
using WarehouseManagement.BUS;
using WarehouseManagement.DTO;

namespace WarehouseManagement.GUI
{
    public partial class frm_SanPham : Form
    {
        private TextBox txtMaSP, txtTenSP, txtGiaNhap, txtGiaBan, txtTonToiThieu, txtMoTa;
        private ComboBox cboLoai, cboDVT;
        private PictureBox picHinhAnh;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnChonAnh, btnXuatExcel;
        private DataGridView dgvDanhSach;
        private TextBox txtTimKiem;

        private SanPhamBUS busSP = new SanPhamBUS();
        private DanhMucBUS busDM = new DanhMucBUS();

        private bool isEditMode = false;
        private string currentImagePath = "";

        public frm_SanPham()
        {
            // Yêu cầu bắt buộc của thư viện EPPlus
            ExcelPackage.License.SetNonCommercialPersonal("Sinh Vien MIS");
            InitializeUI();
            LoadComboBoxes();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Sản Phẩm";
            this.BackColor = Color.White;

            // --- PANEL NHẬP LIỆU (Trái) ---
            Panel pnlInput = new Panel { Dock = DockStyle.Left, Width = 400, Padding = new Padding(10), AutoScroll = true };
            Label lblTitle = new Label { Text = "THÔNG TIN SẢN PHẨM", Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(20, 10) };
            pnlInput.Controls.Add(lblTitle);

            int y = 50, gap = 55;

            pnlInput.Controls.Add(CreateInput("Mã SP (*):", ref txtMaSP, y, true));
            pnlInput.Controls.Add(CreateInput("Tên SP (*):", ref txtTenSP, y += gap, false));

            pnlInput.Controls.Add(CreateCombo("Loại SP:", ref cboLoai, y += gap));
            pnlInput.Controls.Add(CreateCombo("Đơn vị tính:", ref cboDVT, y += gap));

            pnlInput.Controls.Add(CreateInput("Giá Nhập:", ref txtGiaNhap, y += gap, false));
            pnlInput.Controls.Add(CreateInput("Giá Bán:", ref txtGiaBan, y += gap, false));
            pnlInput.Controls.Add(CreateInput("Tồn tối thiểu:", ref txtTonToiThieu, y += gap, false));
            pnlInput.Controls.Add(CreateInput("Mô tả:", ref txtMoTa, y += gap, false));

            // Vùng Ảnh
            y += gap;
            Label lblAnh = new Label { Text = "Hình ảnh:", Location = new Point(20, y), AutoSize = true };
            picHinhAnh = new PictureBox { Location = new Point(120, y), Width = 150, Height = 150, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            btnChonAnh = new Button { Text = "Chọn", Location = new Point(280, y), Width = 60, Height = 30 };
            btnChonAnh.Click += BtnChonAnh_Click;
            pnlInput.Controls.AddRange(new Control[] { lblAnh, picHinhAnh, btnChonAnh });

            // Vùng Nút chức năng
            y += 170;
            btnThem = CreateButton("Thêm", Color.FromArgb(40, 167, 69), 20, y);
            btnSua = CreateButton("Lưu Sửa", Color.FromArgb(23, 162, 184), 100, y);
            btnXoa = CreateButton("Xóa", Color.FromArgb(220, 53, 69), 180, y);
            btnLamMoi = CreateButton("Reset", Color.Gray, 260, y);

            btnThem.Click += (s, e) => SaveData(true);
            btnSua.Click += (s, e) => SaveData(false);
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => ResetForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            // --- PANEL DANH SÁCH (Phải) ---
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // Thanh công cụ trên Grid
            Panel pnlTopGrid = new Panel { Dock = DockStyle.Top, Height = 40 };
            Label lblTim = new Label { Text = "Tìm kiếm:", Location = new Point(0, 10), AutoSize = true };
            txtTimKiem = new TextBox { Location = new Point(70, 7), Width = 200 };
            txtTimKiem.TextChanged += TxtTimKiem_TextChanged; // Lọc realtime

            btnXuatExcel = new Button { Text = "Xuất Excel", Location = new Point(290, 5), BackColor = Color.FromArgb(33, 115, 70), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Width = 100 };
            btnXuatExcel.Click += BtnXuatExcel_Click;

            pnlTopGrid.Controls.AddRange(new Control[] { lblTim, txtTimKiem, btnXuatExcel });

            // Grid
            dgvDanhSach = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            dgvDanhSach.CellClick += DgvDanhSach_CellClick;

            pnlRight.Controls.Add(dgvDanhSach);
            pnlRight.Controls.Add(pnlTopGrid);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlInput);
        }

        // --- CÁC HÀM TẠO UI ---
        private Panel CreateInput(string labelText, ref TextBox txt, int y, bool isKey)
        {
            Panel p = new Panel { Location = new Point(20, y), Width = 350, Height = 45 };
            Label lbl = new Label { Text = labelText, AutoSize = true, Location = new Point(0, 5) };
            txt = new TextBox { Location = new Point(100, 2), Width = 230 };
            if (isKey) txt.CharacterCasing = CharacterCasing.Upper;
            p.Controls.AddRange(new Control[] { lbl, txt });
            return p;
        }

        private Panel CreateCombo(string labelText, ref ComboBox cbo, int y)
        {
            Panel p = new Panel { Location = new Point(20, y), Width = 350, Height = 45 };
            Label lbl = new Label { Text = labelText, AutoSize = true, Location = new Point(0, 5) };
            cbo = new ComboBox { Location = new Point(100, 2), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            p.Controls.AddRange(new Control[] { lbl, cbo });
            return p;
        }

        private Button CreateButton(string text, Color bg, int x, int y)
        {
            return new Button { Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(x, y), Width = 70, Height = 35 };
        }

        // --- CÁC HÀM XỬ LÝ LOGIC ---
        private void LoadComboBoxes()
        {
            cboLoai.DataSource = busDM.GetLoaiSanPham();
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";

            cboDVT.DataSource = busDM.GetDonViTinh();
            cboDVT.DisplayMember = "TenDVT";
            cboDVT.ValueMember = "MaDVT";
        }

        private void LoadData()
        {
            dgvDanhSach.DataSource = busSP.GetAll();
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaSP.Clear(); txtTenSP.Clear(); txtGiaNhap.Text = "0"; txtGiaBan.Text = "0"; txtTonToiThieu.Text = "0"; txtMoTa.Clear();
            txtMaSP.Enabled = true;
            isEditMode = false;
            currentImagePath = "";
            picHinhAnh.Image = null;
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = ofd.FileName;
                    picHinhAnh.Image = Image.FromFile(currentImagePath);
                }
            }
        }

        private void DgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDanhSach.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
                txtGiaBan.Text = row.Cells["GiaBan"].Value.ToString();
                txtTonToiThieu.Text = row.Cells["TonToiThieu"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();

                cboLoai.Text = row.Cells["TenLoai"].Value.ToString();
                cboDVT.Text = row.Cells["TenDVT"].Value.ToString();

                // Lấy đường dẫn ảnh ẩn trong DTO
                var listData = (System.Collections.Generic.List<SanPhamDTO>)dgvDanhSach.DataSource;
                currentImagePath = listData[e.RowIndex].HinhAnh;
                if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                {
                    picHinhAnh.Image = Image.FromFile(currentImagePath);
                }
                else { picHinhAnh.Image = null; }

                txtMaSP.Enabled = false;
                isEditMode = true;
            }
        }

        private void SaveData(bool isAdd)
        {
            try
            {
                if (isAdd && isEditMode) { MessageBox.Show("Đang ở chế độ sửa. Nhấn Reset để thêm mới!"); return; }

                SanPhamDTO sp = new SanPhamDTO
                {
                    MaSP = txtMaSP.Text.Trim(),
                    TenSP = txtTenSP.Text.Trim(),
                    MaLoai = Convert.ToInt32(cboLoai.SelectedValue),
                    MaDVT = Convert.ToInt32(cboDVT.SelectedValue),
                    GiaNhap = string.IsNullOrEmpty(txtGiaNhap.Text) ? 0 : Convert.ToDecimal(txtGiaNhap.Text),
                    GiaBan = string.IsNullOrEmpty(txtGiaBan.Text) ? 0 : Convert.ToDecimal(txtGiaBan.Text),
                    TonToiThieu = string.IsNullOrEmpty(txtTonToiThieu.Text) ? 0 : Convert.ToInt32(txtTonToiThieu.Text),
                    MoTa = txtMoTa.Text.Trim(),
                    HinhAnh = currentImagePath // Lưu đường dẫn tuyệt đối
                };

                if (isAdd ? busSP.Insert(sp) : busSP.Update(sp))
                {
                    MessageBox.Show(isAdd ? "Thêm SP thành công!" : "Sửa SP thành công!");
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message, "Cảnh báo"); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (isEditMode && MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    busSP.Delete(txtMaSP.Text);
                    MessageBox.Show("Đã xóa!");
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể xóa"); }
            }
        }

        // Lọc danh sách Real-time khi gõ chữ
        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.ToLower();
            var list = busSP.GetAll();
            var filtered = list.FindAll(x => x.TenSP.ToLower().Contains(keyword) || x.MaSP.ToLower().Contains(keyword));
            dgvDanhSach.DataSource = filtered;
        }

        // --- XUẤT EXCEL ---
        private void BtnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.Rows.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachSanPham.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExcelPackage.License.SetNonCommercialPersonal("Sinh Vien MIS");
                        using (ExcelPackage excel = new ExcelPackage())
                        {
                            var ws = excel.Workbook.Worksheets.Add("Sản Phẩm");

                            // Tạo Header
                            for (int i = 0; i < dgvDanhSach.Columns.Count; i++)
                            {
                                ws.Cells[1, i + 1].Value = dgvDanhSach.Columns[i].HeaderText;
                                ws.Cells[1, i + 1].Style.Font.Bold = true;
                            }

                            // Đổ dữ liệu
                            for (int i = 0; i < dgvDanhSach.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvDanhSach.Columns.Count; j++)
                                {
                                    ws.Cells[i + 2, j + 1].Value = dgvDanhSach.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            // AutoFit cột
                            ws.Cells[ws.Dimension.Address].AutoFitColumns();

                            // Lưu file
                            FileInfo excelFile = new FileInfo(sfd.FileName);
                            excel.SaveAs(excelFile);

                            MessageBox.Show("Xuất file Excel thành công!", "Thông báo");
                            System.Diagnostics.Process.Start(sfd.FileName); // Mở file lên xem luôn
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
                }
            }
        }
    }
}