using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WarehouseManagement.BUS;

namespace WarehouseManagement.GUI
{
    public partial class frm_TaiKhoan : Form
    {
        private ComboBox cboNhanVien, cboVaiTro;
        private TextBox txtTenDangNhap, txtMatKhau;
        private Button btnThem;
        private DataGridView dgvTaiKhoan;
        private Label lblTongSo;

        private NguoiDungBUS busUser = new NguoiDungBUS();
        private PhanQuyenBUS busQuyen = new PhanQuyenBUS();

        public frm_TaiKhoan()
        {
            InitializeUI();
            LoadComboBoxes();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Tài Khoản";
            this.BackColor = Color.White;

            // Nửa trái: Form cấp tài khoản
            Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 350, Padding = new Padding(20), BorderStyle = BorderStyle.FixedSingle };
            pnlLeft.Controls.Add(new Label { Text = "CẤP TÀI KHOẢN MỚI", Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(20, 20) });

            int y = 70, gap = 60;

            pnlLeft.Controls.Add(CreateLabel("Chọn Nhân viên:", 20, y));
            cboNhanVien = new ComboBox { Location = new Point(120, y - 3), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlLeft.Controls.Add(cboNhanVien);

            pnlLeft.Controls.Add(CreateLabel("Gán Vai trò:", 20, y += gap));
            cboVaiTro = new ComboBox { Location = new Point(120, y - 3), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlLeft.Controls.Add(cboVaiTro);

            pnlLeft.Controls.Add(CreateLabel("Tên đăng nhập:", 20, y += gap));
            txtTenDangNhap = new TextBox { Location = new Point(120, y - 3), Width = 200 };
            pnlLeft.Controls.Add(txtTenDangNhap);

            pnlLeft.Controls.Add(CreateLabel("Mật khẩu:", 20, y += gap));
            txtMatKhau = new TextBox { Location = new Point(120, y - 3), Width = 200, UseSystemPasswordChar = true };
            pnlLeft.Controls.Add(txtMatKhau);

            btnThem = new Button { Text = "Cấp Tài Khoản", Location = new Point(120, y += gap), Width = 150, Height = 40, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;
            pnlLeft.Controls.Add(btnThem);

            // Nửa phải: Danh sách tài khoản
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            Panel pnlTopRight = new Panel { Dock = DockStyle.Top, Height = 40 };
            lblTongSo = new Label { Text = "Tổng số tài khoản: 0", Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true, Location = new Point(0, 10) };
            pnlTopRight.Controls.Add(lblTongSo);

            dgvTaiKhoan = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White };

            pnlRight.Controls.Add(dgvTaiKhoan);
            pnlRight.Controls.Add(pnlTopRight);

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private Label CreateLabel(string txt, int x, int y) => new Label { Text = txt, Location = new Point(x, y), AutoSize = true };

        private void LoadComboBoxes()
        {
            // Chỉ load những nhân viên chưa có tài khoản
            cboNhanVien.DataSource = busUser.GetNhanVienChuaCoTaiKhoan();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";

            // Load tất cả vai trò
            cboVaiTro.DataSource = busQuyen.GetAllVaiTro();
            cboVaiTro.DisplayMember = "TenVaiTro";
            cboVaiTro.ValueMember = "MaVaiTro";
        }

        private void LoadData()
        {
            DataTable dt = busUser.GetDanhSachTaiKhoan();
            dgvTaiKhoan.DataSource = dt;
            lblTongSo.Text = $"Tổng số tài khoản trên hệ thống: {dt.Rows.Count}";

            if (dgvTaiKhoan.Columns.Count > 0)
            {
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên Đăng Nhập";
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Tên Nhân Viên";
                dgvTaiKhoan.Columns["TenVaiTro"].HeaderText = "Vai Trò";
                dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNhanVien.SelectedValue == null) throw new Exception("Không còn nhân viên nào để cấp tài khoản!");
                if (cboVaiTro.SelectedValue == null) throw new Exception("Vui lòng chọn vai trò!");

                int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);
                int maVaiTro = Convert.ToInt32(cboVaiTro.SelectedValue);

                if (busUser.TaoTaiKhoanMoi(maNV, maVaiTro, txtTenDangNhap.Text.Trim(), txtMatKhau.Text.Trim()))
                {
                    MessageBox.Show("Cấp tài khoản thành công!", "Thông báo");
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();
                    LoadComboBoxes(); // Cập nhật lại combo (nhân viên vừa tạo sẽ biến mất)
                    LoadData();       // Cập nhật lại lưới
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}