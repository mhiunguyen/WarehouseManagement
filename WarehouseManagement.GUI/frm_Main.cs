using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WarehouseManagement.GUI
{
    public partial class frm_Main : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblUserInfo;

        // Khai báo các nút Menu
        private Button btnTrangChu, btnSanPham, btnNhapKho, btnXuatKho, btnThongKe, btnPhanQuyen, btnDangXuat, btnTaiKhoan, btnNhanSu;

        public frm_Main()
        {
            InitializeUI();
            LoadThongTinUser();
            PhanQuyenMenu();
            LoadFormVaoContent(new frm_TrangChu());
        }

        private void frm_Main_Load(object sender, EventArgs e)
        {

        }

        private void InitializeUI()
        {
            this.Text = "Hệ Thống Quản Lý Kho Hàng";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // 1. Header (Hiển thị thông tin)
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            lblUserInfo = new Label { Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15), ForeColor = Color.FromArgb(64, 64, 64) };
            pnlHeader.Controls.Add(lblUserInfo);

            // 2. Sidebar (Menu điều hướng)
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(41, 53, 65) };

            // Hàm cục bộ tạo nút menu chuẩn
            Button CreateMenuBtn(string text, int yPos)
            {
                return new Button
                {
                    Text = text,
                    Location = new Point(0, yPos),
                    Width = 220,
                    Height = 50,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(41, 53, 65),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0),
                    Font = new Font("Arial", 10)
                };
            }

            btnTrangChu = CreateMenuBtn("🏠 Trang Chủ", 0);
            btnSanPham = CreateMenuBtn("📦 Sản Phẩm & Danh Mục", 50);
            btnNhapKho = CreateMenuBtn("📥 Quản Lý Nhập Kho", 100);
            btnXuatKho = CreateMenuBtn("📤 Quản Lý Xuất Kho", 150);
            btnThongKe = CreateMenuBtn("📊 Thống Kê Báo Cáo", 200);
            btnPhanQuyen = CreateMenuBtn("⚙️ Hệ Thống & Phân Quyền", 250);
            btnNhanSu = CreateMenuBtn("👨‍💼 Hồ Sơ Nhân Sự", 300);
            btnTaiKhoan = CreateMenuBtn("👥 Quản Lý Tài Khoản", 350);
            btnDangXuat = CreateMenuBtn("🚪 Đăng Xuất", 400);

            // Gắn sự kiện click (Tạm thời chỉ hiển thị Label chứng minh chuyển tab thành công)
            btnTrangChu.Click += (s, e) => LoadFormVaoContent(new frm_TrangChu());
            btnSanPham.Click += (s, e) => LoadFormVaoContent(new frm_SanPham());
            btnNhapKho.Click += (s, e) => LoadFormVaoContent(new frm_PhieuNhap());
            btnXuatKho.Click += (s, e) => LoadFormVaoContent(new frm_PhieuXuat());
            btnThongKe.Click += (s, e) => LoadFormVaoContent(new frm_ThongKe());
            btnNhanSu.Click += (s, e) => LoadFormVaoContent(new frm_NhanVien());
            btnPhanQuyen.Click += (s, e) => LoadFormVaoContent(new frm_PhanQuyen());
            btnTaiKhoan.Click += (s, e) => LoadFormVaoContent(new frm_TaiKhoan());
            btnDangXuat.Click += BtnDangXuat_Click;
            pnlSidebar.Controls.AddRange(new Control[] { btnTrangChu, btnSanPham, btnNhapKho, btnXuatKho, btnThongKe, btnPhanQuyen, btnNhanSu, btnTaiKhoan, btnDangXuat });
            // 3. Vùng Content (Nơi chứa các UserControl / Form con)
            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 242, 245) };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlHeader);
        }

        private void LoadThongTinUser()
        {
            if (Session.TaiKhoanHienTai != null)
            {
                lblUserInfo.Text = $"👤 {Session.TaiKhoanHienTai.HoTenNhanVien} | Vai trò: {Session.TaiKhoanHienTai.TenVaiTro}";
            }
        }

        // CỐT LÕI: Ẩn hiện chức năng dựa trên Session Quyền
        private void PhanQuyenMenu()
        {
            // Mặc định Trang Chủ và Đăng Xuất ai cũng thấy

            // Check quyền Sản Phẩm (Giả sử mã quyền là VIEW_SP)
            btnSanPham.Visible = Session.CheckQuyen("VIEW_SP");

            // Check quyền Nhập kho (VIEW_PN)
            btnNhapKho.Visible = Session.CheckQuyen("VIEW_PN");

            // Check quyền Xuất kho (Giả sử mã quyền là VIEW_PX)
            btnXuatKho.Visible = Session.CheckQuyen("VIEW_PX");

            // Check quyền Thống kê (Giả sử mã quyền là VIEW_TK)
            btnThongKe.Visible = Session.CheckQuyen("VIEW_TK");

            // Chức năng Hệ thống / Phân quyền chỉ dành riêng cho Vai trò Quản lý (MaVaiTro = 1)
            if (Session.TaiKhoanHienTai.MaVaiTro != 1)
            {
                btnPhanQuyen.Visible = false;
                btnTaiKhoan.Visible = false;
                btnThongKe.Visible = false;
            }

            // Sắp xếp lại vị trí các nút (đẩy lên trên nếu có nút bị ẩn)
            ReorderSidebarButtons();
        }

        private void ReorderSidebarButtons()
        {
            int currentY = 0;
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn.Visible)
                {
                    btn.Location = new Point(0, currentY);
                    currentY += 50;
                }
            }
        }
        // Hàm hỗ trợ nhúng Form con vào pnlContent
        private void LoadFormVaoContent(Form frmCon)
        {
            pnlContent.Controls.Clear();
            frmCon.TopLevel = false;
            frmCon.FormBorderStyle = FormBorderStyle.None;
            frmCon.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(frmCon);
            frmCon.Show();
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                Session.Clear();
                this.Hide();
                frm_DangNhap fLogin = new frm_DangNhap();
                fLogin.ShowDialog();
            }
        }
    }
}