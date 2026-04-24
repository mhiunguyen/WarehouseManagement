using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WarehouseManagement.BUS;

namespace WarehouseManagement.GUI
{
    public partial class frm_PhanQuyen : Form
    {
        private DataGridView dgvVaiTro;
        private DataGridView dgvQuyen;
        private Button btnLuuQuyen;
        private Label lblTrangThai;

        private PhanQuyenBUS bus = new PhanQuyenBUS();
        private int currentMaVaiTro = -1;

        public frm_PhanQuyen()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Hệ Thống & Phân Quyền";
            this.BackColor = Color.White;

            // PANEL TRÁI (Danh sách Vai trò)
            Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 350, Padding = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            Label lblRoleTitle = new Label { Text = "1. CHỌN VAI TRÒ", Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(10, 10) };

            dgvVaiTro = new DataGridView
            {
                Location = new Point(10, 40),
                Width = 330,
                Height = 400,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                MultiSelect = false
            };
            dgvVaiTro.CellClick += DgvVaiTro_CellClick;

            pnlLeft.Controls.AddRange(new Control[] { lblRoleTitle, dgvVaiTro });

            // PANEL PHẢI (Lưới Checkbox Quyền)
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            Label lblQuyenTitle = new Label { Text = "2. THIẾT LẬP QUYỀN HẠN", Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.FromArgb(40, 167, 69), AutoSize = true, Location = new Point(10, 10) };

            // Lưới Quyền có cột Checkbox
            dgvQuyen = new DataGridView
            {
                Location = new Point(10, 40),
                Width = 600,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };

            // Cột Checkbox do chúng ta tự định nghĩa
            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn
            {
                Name = "chkChon",
                HeaderText = "Cấp Quyền",
                Width = 80,
                ReadOnly = false
            };
            dgvQuyen.Columns.Add(chkCol);

            // Nút Lưu
            btnLuuQuyen = new Button { Text = "💾 LƯU PHÂN QUYỀN", Location = new Point(10, 400), Width = 200, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnLuuQuyen.Click += BtnLuuQuyen_Click;

            lblTrangThai = new Label { Text = "Chọn một vai trò để xem quyền...", Location = new Point(230, 412), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Italic), ForeColor = Color.Gray };

            pnlRight.Controls.AddRange(new Control[] { lblQuyenTitle, dgvQuyen, btnLuuQuyen, lblTrangThai });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
        }

        private void LoadData()
        {
            // 1. Load Vai Trò
            dgvVaiTro.DataSource = bus.GetAllVaiTro();
            dgvVaiTro.Columns["MaVaiTro"].HeaderText = "Mã";
            dgvVaiTro.Columns["TenVaiTro"].HeaderText = "Tên Vai Trò";

            // 2. Load tất cả Quyền vào lưới
            DataTable dtQuyen = bus.GetAllQuyen();
            dgvQuyen.DataSource = dtQuyen;

            dgvQuyen.Columns["MaQuyen"].ReadOnly = true;
            dgvQuyen.Columns["TenQuyen"].ReadOnly = true;
            dgvQuyen.Columns["NhomQuyen"].ReadOnly = true;

            dgvQuyen.Columns["MaQuyen"].HeaderText = "Mã Quyền";
            dgvQuyen.Columns["TenQuyen"].HeaderText = "Mô Tả Quyền";
            dgvQuyen.Columns["NhomQuyen"].HeaderText = "Nhóm Chức Năng";
        }

        // Khi click vào 1 Vai trò bên trái
        private void DgvVaiTro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentMaVaiTro = Convert.ToInt32(dgvVaiTro.Rows[e.RowIndex].Cells["MaVaiTro"].Value);
                string tenVaiTro = dgvVaiTro.Rows[e.RowIndex].Cells["TenVaiTro"].Value.ToString();

                lblTrangThai.Text = $"Đang cấu hình quyền cho: {tenVaiTro}";
                lblTrangThai.ForeColor = Color.Blue;

                // Reset toàn bộ checkbox về false
                foreach (DataGridViewRow row in dgvQuyen.Rows)
                {
                    row.Cells["chkChon"].Value = false;
                }

                // Lấy danh sách quyền đang có của vai trò này
                List<string> quyenHienTai = bus.GetQuyenByVaiTro(currentMaVaiTro);

                // Tick Checkbox cho những quyền tương ứng
                foreach (DataGridViewRow row in dgvQuyen.Rows)
                {
                    string maQuyen = row.Cells["MaQuyen"].Value.ToString();
                    if (quyenHienTai.Contains(maQuyen))
                    {
                        row.Cells["chkChon"].Value = true;
                    }
                }
            }
        }

        private void BtnLuuQuyen_Click(object sender, EventArgs e)
        {
            if (currentMaVaiTro == -1)
            {
                MessageBox.Show("Vui lòng chọn một Vai Trò bên danh sách trái trước khi lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Quét qua lưới Quyền, gom những dòng được Tích Checkbox
                List<string> listQuyenMoi = new List<string>();

                // Cần kết thúc chỉnh sửa trên Grid trước khi lấy giá trị Checkbox
                dgvQuyen.EndEdit();

                foreach (DataGridViewRow row in dgvQuyen.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["chkChon"].Value);
                    if (isChecked)
                    {
                        listQuyenMoi.Add(row.Cells["MaQuyen"].Value.ToString());
                    }
                }

                // Gọi Transaction lưu xuống DB
                if (bus.UpdatePhanQuyen(currentMaVaiTro, listQuyenMoi))
                {
                    MessageBox.Show("Đã cập nhật phân quyền thành công!\n(Nếu thay đổi quyền của tài khoản đang đăng nhập, cần đăng nhập lại để có hiệu lực)", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}