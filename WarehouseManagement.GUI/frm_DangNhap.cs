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
    public partial class frm_DangNhap : Form
    {
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private CheckBox chkHienMatKhau;
        private NguoiDungBUS bus = new NguoiDungBUS();

        public frm_DangNhap()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Đăng Nhập Hệ Thống Quản Lý Kho";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = "ĐĂNG NHẬP", Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), AutoSize = true, Location = new Point(130, 20) };
            Label lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(40, 80), AutoSize = true };
            Label lblPass = new Label { Text = "Mật khẩu:", Location = new Point(40, 130), AutoSize = true };

            txtTenDangNhap = new TextBox { Location = new Point(150, 78), Width = 180 };
            txtMatKhau = new TextBox { Location = new Point(150, 128), Width = 180, UseSystemPasswordChar = true };

            chkHienMatKhau = new CheckBox { Text = "Hiện mật khẩu", Location = new Point(150, 160), AutoSize = true };
            chkHienMatKhau.CheckedChanged += (s, e) => { txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked; };

            btnDangNhap = new Button { Text = "Đăng Nhập", Location = new Point(150, 200), Width = 100, Height = 35, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDangNhap.Click += BtnDangNhap_Click;

            this.AcceptButton = btnDangNhap; // Nhấn Enter để đăng nhập

            this.Controls.AddRange(new Control[] { lblTitle, lblUser, lblPass, txtTenDangNhap, txtMatKhau, chkHienMatKhau, btnDangNhap });
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                NguoiDungDTO user = bus.DangNhap(txtTenDangNhap.Text.Trim(), txtMatKhau.Text.Trim());
                if (user != null)
                {
                    // Lưu thông tin phiên đăng nhập
                    Session.TaiKhoanHienTai = user;

                    // Lấy danh sách quyền và lưu vào Session
                    var quyenList = bus.LayDanhSachQuyen(user.MaVaiTro);
                    foreach (var q in quyenList)
                    {
                        Session.DanhSachQuyen.Add(q.MaQuyen);
                    }

                    MessageBox.Show($"Đăng nhập thành công!\nXin chào {user.HoTenNhanVien} ({user.TenVaiTro})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở Form Chính
                    frm_Main fMain = new frm_Main();
                    this.Hide();
                    fMain.ShowDialog();

                    // Khi Form chính đóng, thoát hẳn ứng dụng
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu! Hoặc tài khoản đã bị khóa.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}