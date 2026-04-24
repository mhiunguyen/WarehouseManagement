using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WarehouseManagement.BUS;
using WarehouseManagement.DTO;

namespace WarehouseManagement.GUI
{
    public partial class frm_KhuVucKho : Form
    {
        private TextBox txtMaKho, txtTenKho, txtViTri, txtSucChua, txtGhiChu;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvDanhSach;
        private KhuVucKhoBUS bus = new KhuVucKhoBUS();
        private bool isEditMode = false;

        public frm_KhuVucKho()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Khu Vực Kho";
            this.BackColor = Color.White;

            // 1. Panel Nhập Liệu (Bên trái)
            Panel pnlInput = new Panel { Dock = DockStyle.Left, Width = 350, Padding = new Padding(20) };

            Label lblTitle = new Label { Text = "THÔNG TIN KHU VỰC", Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20), ForeColor = Color.FromArgb(0, 122, 204) };

            int y = 70, gap = 60;
            pnlInput.Controls.Add(lblTitle);
            pnlInput.Controls.Add(CreateInputGroup("Mã khu vực (*):", ref txtMaKho, y, true));
            pnlInput.Controls.Add(CreateInputGroup("Tên khu vực (*):", ref txtTenKho, y += gap, false));
            pnlInput.Controls.Add(CreateInputGroup("Vị trí (tầng/kệ):", ref txtViTri, y += gap, false));
            pnlInput.Controls.Add(CreateInputGroup("Sức chứa tối đa (ĐVT):", ref txtSucChua, y += gap, false));
            pnlInput.Controls.Add(CreateInputGroup("Ghi chú:", ref txtGhiChu, y += gap, false));

            // Nút chức năng
            y += gap + 20;
            btnThem = CreateButton("Thêm", Color.FromArgb(40, 167, 69), 20, y);
            btnSua = CreateButton("Lưu Sửa", Color.FromArgb(23, 162, 184), 100, y);
            btnXoa = CreateButton("Xóa", Color.FromArgb(220, 53, 69), 180, y);
            btnLamMoi = CreateButton("Reset", Color.Gray, 260, y);

            btnThem.Click += (s, e) => SaveData(true);
            btnSua.Click += (s, e) => SaveData(false);
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => ResetForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            // 2. DataGridView (Bên phải)
            dgvDanhSach = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
            dgvDanhSach.CellClick += DgvDanhSach_CellClick;

            this.Controls.Add(dgvDanhSach);
            this.Controls.Add(pnlInput);
        }

        private Panel CreateInputGroup(string labelText, ref TextBox txtBox, int y, bool isKey)
        {
            Panel p = new Panel { Location = new Point(20, y), Width = 300, Height = 50 };
            Label lbl = new Label { Text = labelText, AutoSize = true, Location = new Point(0, 0) };
            txtBox = new TextBox { Location = new Point(0, 20), Width = 300 };
            if (isKey) txtBox.CharacterCasing = CharacterCasing.Upper;
            p.Controls.AddRange(new Control[] { lbl, txtBox });
            return p;
        }

        private Button CreateButton(string text, Color bg, int x, int y)
        {
            return new Button { Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(x, y), Width = 75, Height = 35 };
        }

        private void LoadData()
        {
            dgvDanhSach.DataSource = bus.GetAll();
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaKho.Clear(); txtTenKho.Clear(); txtViTri.Clear(); txtSucChua.Clear(); txtGhiChu.Clear();
            txtMaKho.Enabled = true;
            isEditMode = false;
        }

        private void DgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                txtMaKho.Text = row.Cells["MaKho"].Value.ToString();
                txtTenKho.Text = row.Cells["TenKho"].Value.ToString();
                txtViTri.Text = row.Cells["ViTri"].Value.ToString();
                txtSucChua.Text = row.Cells["SucChuaToiDa"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();

                txtMaKho.Enabled = false; // Không cho sửa khóa chính
                isEditMode = true;
            }
        }

        private void SaveData(bool isAdd)
        {
            try
            {
                if (isAdd && isEditMode)
                {
                    MessageBox.Show("Bạn đang chọn một dòng để sửa. Nhấn Reset để thêm mới!", "Lưu ý");
                    return;
                }

                KhuVucKhoDTO dto = new KhuVucKhoDTO
                {
                    MaKho = txtMaKho.Text.Trim(),
                    TenKho = txtTenKho.Text.Trim(),
                    ViTri = txtViTri.Text.Trim(),
                    SucChuaToiDa = string.IsNullOrEmpty(txtSucChua.Text) ? (int?)null : Convert.ToInt32(txtSucChua.Text),
                    GhiChu = txtGhiChu.Text.Trim()
                };

                if (bus.Save(dto, isAdd))
                {
                    MessageBox.Show(isAdd ? "Thêm thành công!" : "Sửa thành công!");
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa khu vực này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        bus.Delete(txtMaKho.Text);
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }
    }
}
