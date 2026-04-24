using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WarehouseManagement.BUS;
using WarehouseManagement.DTO;

namespace WarehouseManagement.GUI
{
    public partial class frm_NhanVien : Form
    {
        private TextBox txtMaNV, txtHoTen, txtSDT, txtChucVu;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cboGioiTinh;
        private CheckBox chkTrangThai;
        private Button btnThem, btnSua, btnNghiViec, btnLamMoi;
        private DataGridView dgvDanhSach;

        private NhanVienBUS bus = new NhanVienBUS();
        private bool isEditMode = false;

        public frm_NhanVien()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Nhân Sự";
            this.BackColor = Color.White;

            // PANEL TRÁI (Nhập liệu)
            Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 380, Padding = new Padding(20), BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label { Text = "HỒ SƠ NHÂN VIÊN", Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(20, 20) };
            pnlLeft.Controls.Add(lblTitle);

            int y = 70, gap = 55;

            pnlLeft.Controls.Add(CreateLabel("Mã NV:", 20, y));
            txtMaNV = new TextBox { Location = new Point(110, y - 3), Width = 100, ReadOnly = true, BackColor = Color.LightGray };
            pnlLeft.Controls.Add(txtMaNV);

            pnlLeft.Controls.Add(CreateLabel("Họ Tên (*):", 20, y += gap));
            txtHoTen = new TextBox { Location = new Point(110, y - 3), Width = 230 };
            pnlLeft.Controls.Add(txtHoTen);

            pnlLeft.Controls.Add(CreateLabel("Giới tính:", 20, y += gap));
            cboGioiTinh = new ComboBox { Location = new Point(110, y - 3), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;
            pnlLeft.Controls.Add(cboGioiTinh);

            pnlLeft.Controls.Add(CreateLabel("Ngày sinh:", 20, y += gap));
            dtpNgaySinh = new DateTimePicker { Location = new Point(110, y - 3), Width = 150, Format = DateTimePickerFormat.Short };
            pnlLeft.Controls.Add(dtpNgaySinh);

            pnlLeft.Controls.Add(CreateLabel("SĐT (*):", 20, y += gap));
            txtSDT = new TextBox { Location = new Point(110, y - 3), Width = 230 };
            pnlLeft.Controls.Add(txtSDT);

            pnlLeft.Controls.Add(CreateLabel("Chức vụ:", 20, y += gap));
            txtChucVu = new TextBox { Location = new Point(110, y - 3), Width = 230 };
            pnlLeft.Controls.Add(txtChucVu);

            pnlLeft.Controls.Add(CreateLabel("Trạng thái:", 20, y += gap));
            chkTrangThai = new CheckBox { Text = "Đang làm việc", Checked = true, Location = new Point(110, y - 3), AutoSize = true, ForeColor = Color.Green, Font = new Font("Arial", 10, FontStyle.Bold) };
            pnlLeft.Controls.Add(chkTrangThai);

            // Các nút chức năng
            y += gap;
            btnThem = CreateButton("Thêm Mới", Color.FromArgb(40, 167, 69), 20, y);
            btnSua = CreateButton("Lưu Sửa", Color.FromArgb(23, 162, 184), 105, y);
            btnNghiViec = CreateButton("Nghỉ Việc", Color.FromArgb(220, 53, 69), 190, y);
            btnLamMoi = CreateButton("Reset", Color.Gray, 275, y);

            btnThem.Click += (s, e) => SaveData(true);
            btnSua.Click += (s, e) => SaveData(false);
            btnNghiViec.Click += BtnNghiViec_Click;
            btnLamMoi.Click += (s, e) => ResetForm();

            pnlLeft.Controls.AddRange(new Control[] { btnThem, btnSua, btnNghiViec, btnLamMoi });

            // PANEL PHẢI (Lưới Danh sách)
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            dgvDanhSach = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White };
            dgvDanhSach.CellClick += DgvDanhSach_CellClick;
            pnlRight.Controls.Add(dgvDanhSach);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private Label CreateLabel(string txt, int x, int y) => new Label { Text = txt, Location = new Point(x, y), AutoSize = true };
        private Button CreateButton(string txt, Color bg, int x, int y) => new Button { Text = txt, Location = new Point(x, y), Width = 75, Height = 35, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

        private void LoadData()
        {
            dgvDanhSach.DataSource = bus.GetAllNhanVien();
            FormatGrid();
            ResetForm();
        }

        private void FormatGrid()
        {
            if (dgvDanhSach.Columns.Count > 0)
            {
                dgvDanhSach.Columns["TrangThai"].Visible = false; // Ẩn cột bit đi

                // Đổi màu dòng những người đã nghỉ việc
                foreach (DataGridViewRow row in dgvDanhSach.Rows)
                {
                    if (row.Cells["TrangThai"].Value != DBNull.Value && !Convert.ToBoolean(row.Cells["TrangThai"].Value))
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                }
            }
        }

        private void ResetForm()
        {
            txtMaNV.Clear(); txtHoTen.Clear(); txtSDT.Clear(); txtChucVu.Clear();
            cboGioiTinh.SelectedIndex = 0; dtpNgaySinh.Value = DateTime.Now;
            chkTrangThai.Checked = true; chkTrangThai.ForeColor = Color.Green;
            isEditMode = false;
        }

        private void DgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();

                if (row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                txtChucVu.Text = row.Cells["ChucVu"].Value.ToString();

                bool isWorking = Convert.ToBoolean(row.Cells["TrangThai"].Value);
                chkTrangThai.Checked = isWorking;
                chkTrangThai.Text = isWorking ? "Đang làm việc" : "Đã nghỉ việc";
                chkTrangThai.ForeColor = isWorking ? Color.Green : Color.Red;

                isEditMode = true;
            }
        }

        private void SaveData(bool isAdd)
        {
            try
            {
                if (isAdd && isEditMode) { MessageBox.Show("Đang chọn 1 nhân viên. Nhấn Reset để thêm mới!"); return; }

                NhanVienDTO nv = new NhanVienDTO
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cboGioiTinh.Text,
                    SDT = txtSDT.Text.Trim(),
                    ChucVu = txtChucVu.Text.Trim(),
                    TrangThai = chkTrangThai.Checked
                };

                if (!isAdd) nv.MaNV = Convert.ToInt32(txtMaNV.Text);

                if (bus.Save(nv, isAdd))
                {
                    MessageBox.Show(isAdd ? "Thêm nhân viên thành công!" : "Cập nhật hồ sơ thành công!");
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
        }

        private void BtnNghiViec_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                DialogResult rs = MessageBox.Show("Bạn có chắc chắn muốn cho nhân viên này nghỉ việc?\nLưu ý: Hệ thống sẽ tự động KHÓA luôn tài khoản đăng nhập của người này!", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    try
                    {
                        bus.XoaNhanVien(Convert.ToInt32(txtMaNV.Text));
                        MessageBox.Show("Đã cho nghỉ việc và khóa tài khoản thành công!");
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                }
            }
        }
    }
}