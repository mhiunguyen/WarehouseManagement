using LiveCharts;
using LiveCharts.Wpf;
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
    public partial class frm_TrangChu : Form
    {
        private TableLayoutPanel tlpMain;
        private Label lblTongSP, lblPNHomNay, lblPXHomNay, lblGiaTriTon;
        private LiveCharts.WinForms.CartesianChart chartNhapXuat;
        private DataGridView dgvPhieuNhap, dgvPhieuXuat, dgvCanhBao;
        private TrangChuBUS bus = new TrangChuBUS();

        public frm_TrangChu()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Trang Chủ";
            this.TopLevel = false; // Rất quan trọng để nhúng vào Form khác
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(240, 242, 245);

            tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 3,
                Padding = new Padding(20)
            };

            // Chia tỷ lệ cột/hàng
            for (int i = 0; i < 4; i++) tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F)); // Hàng 1: Cards
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));   // Hàng 2: Biểu đồ + Cảnh báo
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));   // Hàng 3: Danh sách 2 phiếu

            // 1. Tạo 4 Thẻ Card (Hàng 1)
            lblTongSP = CreateCard("📦 TỔNG SẢN PHẨM", Color.FromArgb(23, 162, 184), 0, 0);
            lblPNHomNay = CreateCard("📥 NHẬP HÔM NAY", Color.FromArgb(40, 167, 69), 1, 0);
            lblPXHomNay = CreateCard("📤 XUẤT HÔM NAY", Color.FromArgb(255, 193, 7), 2, 0);
            lblGiaTriTon = CreateCard("💰 GIÁ TRỊ TỒN KHO", Color.FromArgb(220, 53, 69), 3, 0);

            // 2. Tạo Biểu đồ (Hàng 2, Cột 0-2 chiếm 3 ô)
            chartNhapXuat = new LiveCharts.WinForms.CartesianChart { Dock = DockStyle.Fill, Margin = new Padding(10) };
            Panel pnlChart = WrapInPanel(chartNhapXuat, "Biểu Đồ Nhập Xuất (7 Ngày Qua)");
            tlpMain.Controls.Add(pnlChart, 0, 1);
            tlpMain.SetColumnSpan(pnlChart, 3);

            // 3. Grid Cảnh báo tồn kho (Hàng 2, Cột 3)
            dgvCanhBao = CreateGrid();
            Panel pnlCanhBao = WrapInPanel(dgvCanhBao, "Cảnh Báo Tồn Kho");
            tlpMain.Controls.Add(pnlCanhBao, 3, 1);

            // 4. Grid Phiếu Mới Nhất (Hàng 3)
            dgvPhieuNhap = CreateGrid();
            Panel pnlPN = WrapInPanel(dgvPhieuNhap, "5 Phiếu Nhập Gần Nhất");
            tlpMain.Controls.Add(pnlPN, 0, 2);
            tlpMain.SetColumnSpan(pnlPN, 2);

            dgvPhieuXuat = CreateGrid();
            Panel pnlPX = WrapInPanel(dgvPhieuXuat, "5 Phiếu Xuất Gần Nhất");
            tlpMain.Controls.Add(pnlPX, 2, 2);
            tlpMain.SetColumnSpan(pnlPX, 2);

            this.Controls.Add(tlpMain);
        }

        // --- Các hàm hỗ trợ vẽ UI thuần ---
        private Label CreateCard(string title, Color bgColor, int col, int row)
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = bgColor, Margin = new Padding(10) };
            Label lblTitle = new Label { Text = title, ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true };
            Label lblValue = new Label { Text = "0", ForeColor = Color.White, Font = new Font("Arial", 20, FontStyle.Bold), Location = new Point(10, 40), AutoSize = true };

            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblValue);
            tlpMain.Controls.Add(pnl, col, row);

            return lblValue; // Trả về label giá trị để gán data
        }

        private Panel WrapInPanel(Control child, string title)
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10) };
            Label lbl = new Label { Text = title, Font = new Font("Arial", 12, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) };
            pnl.Controls.Add(child);
            pnl.Controls.Add(lbl);
            return pnl;
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        // --- Hàm Load Dữ Liệu ---
        private void LoadData()
        {
            try
            {
                // 1. Load 4 Card
                bus.LaySoLieuTongQuan(out int tongSP, out int pnHomNay, out int pxHomNay, out decimal giaTriTon);
                lblTongSP.Text = tongSP.ToString("N0");
                lblPNHomNay.Text = pnHomNay.ToString("N0");
                lblPXHomNay.Text = pxHomNay.ToString("N0");
                lblGiaTriTon.Text = giaTriTon.ToString("N0") + " VNĐ";

                // 2. Load Biểu đồ LiveCharts
                LoadChart();

                // 3. Load DataGridViews
                dgvCanhBao.DataSource = bus.LayCanhBaoTonKho();
                FormatCanhBaoGrid();

                dgvPhieuNhap.DataSource = bus.Lay5PhieuNhap();
                dgvPhieuXuat.DataSource = bus.Lay5PhieuXuat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu trang chủ: " + ex.Message);
            }
        }

        private void LoadChart()
        {
            DataTable dtNhap = bus.LayThongKeNhap7Ngay();
            DataTable dtXuat = bus.LayThongKeXuat7Ngay();

            ChartValues<decimal> valNhap = new ChartValues<decimal>();
            ChartValues<decimal> valXuat = new ChartValues<decimal>();
            System.Collections.Generic.List<string> labels = new System.Collections.Generic.List<string>();

            // Khởi tạo mảng 7 ngày qua (để tránh bị thiếu ngày nếu không có giao dịch)
            for (int i = 6; i >= 0; i--)
            {
                DateTime day = DateTime.Now.AddDays(-i);
                labels.Add(day.ToString("dd/MM"));

                // Tìm dòng dữ liệu tương ứng trong DB
                DataRow[] rowNhap = dtNhap.Select($"Ngay = '{day:yyyy-MM-dd}'");
                DataRow[] rowXuat = dtXuat.Select($"Ngay = '{day:yyyy-MM-dd}'");

                valNhap.Add(rowNhap.Length > 0 ? Convert.ToDecimal(rowNhap[0]["TongTien"]) : 0);
                valXuat.Add(rowXuat.Length > 0 ? Convert.ToDecimal(rowXuat[0]["TongTien"]) : 0);
            }

            chartNhapXuat.Series = new SeriesCollection
            {
                new ColumnSeries { Title = "Nhập Kho", Values = valNhap, Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 167, 69)) },
                new ColumnSeries { Title = "Xuất Kho", Values = valXuat, Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 193, 7)) }
            };

            chartNhapXuat.AxisX.Add(new Axis { Labels = labels });
            chartNhapXuat.AxisY.Add(new Axis { Title = "Tổng Tiền (VNĐ)", LabelFormatter = value => value.ToString("N0") });
        }

        private void FormatCanhBaoGrid()
        {
            // Highlight đỏ những dòng có Tồn Kho <= Tồn Tối Thiểu
            foreach (DataGridViewRow row in dgvCanhBao.Rows)
            {
                if (row.Cells["TongTon"].Value != DBNull.Value && row.Cells["TonToiThieu"].Value != DBNull.Value)
                {
                    int ton = Convert.ToInt32(row.Cells["TongTon"].Value);
                    int toiThieu = Convert.ToInt32(row.Cells["TonToiThieu"].Value);
                    if (ton <= toiThieu)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 204, 204); // Đỏ nhạt
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                }
            }
        }
    }
}