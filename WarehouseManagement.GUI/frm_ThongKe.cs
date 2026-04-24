using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using WarehouseManagement.BUS;

namespace WarehouseManagement.GUI
{
    public partial class frm_ThongKe : Form
    {
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Button btnXem;
        private Label lblDoanhThu, lblLaiGop, lblSoDon;
        private DataGridView dgvTopSP;
        private LiveCharts.WinForms.PieChart chartTopSP;

        private ThongKeBUS bus = new ThongKeBUS();

        public frm_ThongKe()
        {
            InitializeUI();

            // Set mặc định lọc từ đầu tháng đến cuối tháng hiện tại
            DateTime now = DateTime.Now;
            dtpTuNgay.Value = new DateTime(now.Year, now.Month, 1);
            dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1).AddDays(-1);

            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Báo Cáo & Thống Kê";
            this.BackColor = Color.FromArgb(240, 242, 245);

            // 1. THANH TÌM KIẾM (Top)
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(20, 20), AutoSize = true });
            dtpTuNgay = new DateTimePicker { Location = new Point(80, 17), Format = DateTimePickerFormat.Short, Width = 120 };
            pnlFilter.Controls.Add(dtpTuNgay);

            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(220, 20), AutoSize = true });
            dtpDenNgay = new DateTimePicker { Location = new Point(290, 17), Format = DateTimePickerFormat.Short, Width = 120 };
            pnlFilter.Controls.Add(dtpDenNgay);

            btnXem = new Button { Text = "📊 XEM BÁO CÁO", Location = new Point(440, 15), Width = 150, Height = 30, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnXem.Click += (s, e) => LoadData();
            pnlFilter.Controls.Add(btnXem);

            // 2. BA THẺ CHỈ SỐ TỔNG QUAN (Middle)
            Panel pnlCards = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };
            lblDoanhThu = CreateCard("💰 TỔNG DOANH THU", Color.FromArgb(40, 167, 69), 10, pnlCards);
            lblLaiGop = CreateCard("📈 LÃI GỘP (ƯỚC TÍNH)", Color.FromArgb(23, 162, 184), 280, pnlCards);
            lblSoDon = CreateCard("📦 SỐ ĐƠN XUẤT", Color.FromArgb(255, 193, 7), 550, pnlCards);

            // 3. VÙNG DỮ LIỆU BÊN DƯỚI (Lưới + Biểu đồ)
            Panel pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // Bên trái: DataGridView (Top Sản Phẩm)
            Panel pnlGrid = new Panel { Dock = DockStyle.Left, Width = 550, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlGrid.Controls.Add(new Label { Text = "TOP SẢN PHẨM BÁN CHẠY", Font = new Font("Arial", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter });

            dgvTopSP = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, BackgroundColor = Color.White, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            pnlGrid.Controls.Add(dgvTopSP);

            // Bên phải: Biểu đồ Tròn
            Panel pnlChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            pnlChart.Controls.Add(new Label { Text = "TỶ TRỌNG DOANH THU", Font = new Font("Arial", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleCenter });

            chartTopSP = new LiveCharts.WinForms.PieChart { Dock = DockStyle.Fill, LegendLocation = LegendLocation.Right };
            pnlChart.Controls.Add(chartTopSP);

            pnlBottom.Controls.Add(pnlChart); // Fill phải add trước
            pnlBottom.Controls.Add(pnlGrid);  // Left add sau

            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlCards);
            this.Controls.Add(pnlFilter);
        }

        private Label CreateCard(string title, Color bg, int x, Panel parent)
        {
            Panel pnl = new Panel { Location = new Point(x, 10), Width = 250, Height = 90, BackColor = bg };
            pnl.Controls.Add(new Label { Text = title, ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(10, 10), AutoSize = true });

            Label lblValue = new Label { Text = "0", ForeColor = Color.White, Font = new Font("Arial", 20, FontStyle.Bold), Location = new Point(10, 45), AutoSize = true };
            pnl.Controls.Add(lblValue);
            parent.Controls.Add(pnl);

            return lblValue;
        }

        private void LoadData()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value;
                DateTime denNgay = dtpDenNgay.Value;

                // 1. Load Tổng quan
                DataTable dtTongQuan = bus.GetTongQuan(tuNgay, denNgay);
                if (dtTongQuan.Rows.Count > 0)
                {
                    DataRow r = dtTongQuan.Rows[0];
                    lblDoanhThu.Text = Convert.ToDecimal(r["TongDoanhThu"]).ToString("N0") + " đ";
                    lblLaiGop.Text = Convert.ToDecimal(r["TongLaiGop"]).ToString("N0") + " đ";
                    lblSoDon.Text = r["TongSoDon"].ToString();
                }

                // 2. Load Lưới DataGridView
                DataTable dtTopSP = bus.GetTopSanPham(tuNgay, denNgay);
                dgvTopSP.DataSource = dtTopSP;
                if (dgvTopSP.Columns.Count > 0)
                {
                    dgvTopSP.Columns["TenSP"].HeaderText = "Sản Phẩm";
                    dgvTopSP.Columns["SoLuongBan"].HeaderText = "Đã Bán";
                    dgvTopSP.Columns["DoanhThu"].HeaderText = "Doanh Thu (VNĐ)";
                    dgvTopSP.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                }

                // 3. Vẽ Biểu đồ Tròn (PieChart)
                chartTopSP.Series = new SeriesCollection();
                foreach (DataRow row in dtTopSP.Rows)
                {
                    chartTopSP.Series.Add(new PieSeries
                    {
                        Title = row["TenSP"].ToString(),
                        Values = new ChartValues<decimal> { Convert.ToDecimal(row["DoanhThu"]) },
                        DataLabels = true,
                        LabelPoint = point => point.Y.ToString("N0") + " đ" // Định dạng nhãn hiển thị trên miếng bánh
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Cảnh báo");
            }
        }
    }
}