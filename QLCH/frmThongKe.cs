using DoAnQuanLyPC.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLCH
{
    public partial class frmThongKe : Form
    {
        private Chart chartDoanhThu;
        public frmThongKe()
        {
            InitializeComponent();
            TaoBieuDoBangCode();
        }
        private void TaoBieuDoBangCode()
        {
            chartDoanhThu = new Chart();

            // 1. Cấu hình vị trí
            chartDoanhThu.Parent = this; // Gắn vào Form
            chartDoanhThu.Dock = DockStyle.Bottom; // Nằm ở dưới cùng
            chartDoanhThu.Height = 400; // Chiều cao 400px

            // 2. Tạo vùng vẽ (ChartArea)
            ChartArea chartArea = new ChartArea("MainArea");
            chartDoanhThu.ChartAreas.Add(chartArea);

            // 3. Tạo chú thích (Legend)
            Legend legend = new Legend("MainLegend");
            chartDoanhThu.Legends.Add(legend);

            // 4. Thêm vào giao diện
            this.Controls.Add(chartDoanhThu);
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = today;

            // Load dữ liệu
            VeBieuDo();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            VeBieuDo();
        }
        private void VeBieuDo()
        {
            // Format ngày chuẩn SQL
            string tuNgay = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string denNgay = dtpDenNgay.Value.ToString("yyyy-MM-dd");

            // Câu lệnh SQL: Nhóm theo ngày và tính tổng tiền
            string sql = string.Format("SELECT NgayLap, SUM(TongTien) as DoanhThu FROM HoaDon " +
                                       "WHERE NgayLap BETWEEN '{0} 00:00:00' AND '{1} 23:59:59' " +
                                       "GROUP BY NgayLap", tuNgay, denNgay);

            DataTable dt = KetNoi.GetData(sql);

            // --- XỬ LÝ DỮ LIỆU LÊN CHART ---

            // 1. Xóa dữ liệu cũ
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();

            chartDoanhThu.ChartAreas[0].AxisY.Maximum = Double.NaN;
            chartDoanhThu.ChartAreas[0].RecalculateAxesScale();

            // 2. Tạo Series mới
            Series series = new Series("Doanh Thu");
            series.ChartType = SeriesChartType.Column; // Biểu đồ Cột
            series.Color = Color.BlueViolet; // Màu tím mộng mơ (hoặc Color.Blue tùy bạn)

            // 3. Đổ dữ liệu
            decimal maxDoanhThu = 0;

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string ngay = Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM");
                    decimal tien = Convert.ToDecimal(row["DoanhThu"]);

                    // Cập nhật số lớn nhất
                    if (tien > maxDoanhThu) maxDoanhThu = tien;

                    series.Points.AddXY(ngay, tien);
                }

                // --- ĐÂY LÀ ĐOẠN CODE SỬA LỖI ---
                // Thiết lập trục Y cao hơn 20% so với số lớn nhất để chừa chỗ cho nhãn
                if (maxDoanhThu > 0)
                {
                    // Ép kiểu sang double vì Chart dùng double
                    chartDoanhThu.ChartAreas[0].AxisY.Maximum = (double)(maxDoanhThu * 1.2m);
                }
                // --------------------------------
            }
            else
            {
                MessageBox.Show("Không có dữ liệu!");
            }

            series.IsValueShownAsLabel = true;
            series.LabelFormat = "{0:N0}";
            chartDoanhThu.Series.Add(series);

            Title title = new Title();
            title.Text = "DOANH THU TỪ " + dtpTuNgay.Value.ToString("dd/MM") + " ĐẾN " + dtpDenNgay.Value.ToString("dd/MM");
            title.Font = new Font("Arial", 12, FontStyle.Bold);
            chartDoanhThu.Titles.Add(title);
        }
    }
}
