using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DoAnQuanLyPC.DAL;
using app = Microsoft.Office.Interop.Excel.Application;

namespace QLCH
{
    public partial class frmBanHang : Form
    {
        DataTable dtSanPham;
        public frmBanHang()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            LoadComboBoxKhachHang();
            LoadComboBoxSanPham();

            // Cài đặt mặc định
            dtpNgayLap.Value = DateTime.Now;
        }
        private void LoadComboBoxKhachHang()
        {
            DataTable dt = KetNoi.GetData("SELECT * FROM KhachHang");
            cboKhachHang.DataSource = dt;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "MaKH";
        }

        // 2. Load Sản Phẩm
        private void LoadComboBoxSanPham()
        {
            // Lấy hết thông tin SP để lát còn lấy Giá
            dtSanPham = KetNoi.GetData("SELECT * FROM SanPham");

            cboSanPham.DataSource = dtSanPham;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            // Mặc định chọn cái đầu tiên thì hiện giá luôn
            if (dtSanPham.Rows.Count > 0)
                txtDonGia.Text = dtSanPham.Rows[0]["DonGiaBan"].ToString();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex == -1) return;

            // Tìm giá của SP đang chọn trong cái bảng dtSanPham đã load lúc nãy
            try
            {
                // Lấy Mã SP đang chọn
                string maSPDangChon = cboSanPham.SelectedValue.ToString();

                // Lọc trong DataTable để tìm dòng có MaSP đó
                DataRow[] rows = dtSanPham.Select("MaSP = '" + maSPDangChon + "'");

                if (rows.Length > 0)
                {
                    // Lấy giá bán hiện lên TextBox
                    decimal gia = Convert.ToDecimal(rows[0]["DonGiaBan"]);
                    txtDonGia.Text = gia.ToString("N0"); // Format số đẹp (có dấu phẩy)
                }
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra đầu vào
            if (cboSanPham.SelectedIndex == -1) { MessageBox.Show("Chưa chọn sản phẩm!"); return; }

            // Lấy thông tin từ giao diện
            string maSP = cboSanPham.SelectedValue.ToString();
            string tenSP = cboSanPham.Text;
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);
            int soLuong = (int)numSoLuong.Value;
            decimal thanhTien = donGia * soLuong;

            // -- LOGIC GIỎ HÀNG --

            // Kiểm tra xem sản phẩm này đã có trong lưới chưa?
            bool daCo = false;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                // Nếu tìm thấy mã SP trong lưới trùng với mã đang chọn
                if (row.Cells["colMaSP"].Value != null && row.Cells["colMaSP"].Value.ToString() == maSP)
                {
                    // Thì cập nhật số lượng và thành tiền dòng đó chứ không thêm dòng mới
                    int soLuongCu = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    row.Cells["colSoLuong"].Value = soLuongCu + soLuong;
                    row.Cells["colThanhTien"].Value = (soLuongCu + soLuong) * donGia;
                    daCo = true;
                    break;
                }
            }

            // Nếu chưa có thì thêm dòng mới
            if (!daCo)
            {
                dgvGioHang.Rows.Add(maSP, tenSP, donGia, soLuong, thanhTien);
            }

            // Tính lại tổng tiền
            TinhTongTien();
        }
        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.Cells["colThanhTien"].Value != null)
                {
                    tong += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }
            lblTongTien.Text = tong.ToString("N0") + " VNĐ";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count == 0 || (dgvGioHang.Rows.Count == 1 && dgvGioHang.Rows[0].IsNewRow))
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }
            if (cboKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            try
            {
                // --- A. LƯU VÀO DATABASE (Code cũ) ---
                string maKH = cboKhachHang.SelectedValue.ToString();
                string tenKH = cboKhachHang.Text; // Lấy tên khách để lát in
                string ngayLap = dtpNgayLap.Value.ToString("yyyy-MM-dd HH:mm:ss");
                string ngayIn = dtpNgayLap.Value.ToString("dd/MM/yyyy"); // Format đẹp để in lên Excel

                // Lấy tổng tiền (Xóa chữ VNĐ đi)
                string strTongTien = lblTongTien.Text.Replace(" VNĐ", "").Replace(",", "");
                decimal tongTien = Convert.ToDecimal(strTongTien);

                // INSERT Hóa đơn
                string sqlHD = string.Format("INSERT INTO HoaDon(NgayLap, MaKH, MaNV, TongTien) VALUES('{0}', {1}, '{2}', {3})",
                                             ngayLap, maKH, "admin", tongTien);
                KetNoi.ExecuteQuery(sqlHD);

                // Lấy Mã HĐ vừa tạo (Quan trọng để in)
                DataTable dt = KetNoi.GetData("SELECT TOP 1 MaHD FROM HoaDon ORDER BY MaHD DESC");
                int maHD = int.Parse(dt.Rows[0][0].ToString());

                // Lưu chi tiết & Trừ kho (Code cũ - Giữ nguyên vòng lặp foreach của bạn)
                foreach (DataGridViewRow row in dgvGioHang.Rows)
                {
                    if (row.IsNewRow) continue;
                    string maSP = row.Cells["colMaSP"].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["colDonGia"].Value);
                    decimal thanhTien = Convert.ToDecimal(row.Cells["colThanhTien"].Value);

                    string sqlChiTiet = string.Format("INSERT INTO ChiTietHoaDon VALUES({0}, '{1}', {2}, {3}, {4})",
                                                      maHD, maSP, soLuong, donGia, thanhTien);
                    KetNoi.ExecuteQuery(sqlChiTiet);

                    string sqlTruKho = "UPDATE SanPham SET SoLuongTon = SoLuongTon - " + soLuong + " WHERE MaSP = '" + maSP + "'";
                    KetNoi.ExecuteQuery(sqlTruKho);
                }

                // --- B. HỎI IN HÓA ĐƠN (MỚI THÊM VÀO) ---
                DialogResult hoi = MessageBox.Show("Thanh toán thành công! Mã HĐ: " + maHD + "\nBạn có muốn in hóa đơn không?",
                                                   "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hoi == DialogResult.Yes)
                {
                    // Gọi hàm Xuất Excel bạn vừa viết
                    // Truyền đúng Mã HĐ vừa lấy được từ SQL
                    XuatHoaDon(maHD.ToString(), tenKH, ngayIn, lblTongTien.Text);
                }
                btnInHoaDon.Enabled = true;
                // --- C. DỌN DẸP ---
                dgvGioHang.Rows.Clear();
                lblTongTien.Text = "0 VNĐ";
                cboSanPham.SelectedIndex = -1;
                numSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message);
            }
        }
        private void XuatHoaDon(string maHD, string tenKH, string ngayLap, string tongTien)
        {
            // 1. Khởi tạo Excel
            app obj = new app();
            obj.Application.Workbooks.Add(Type.Missing);
            obj.Columns.ColumnWidth = 25; // Chỉnh độ rộng cột

            // 2. Viết Tiêu đề Hóa Đơn
            // (Dòng, Cột) - Lưu ý trong Excel bắt đầu từ 1 chứ không phải 0
            obj.Cells[1, 1] = "CỬA HÀNG LINH KIỆN PC SANG SANG";
            obj.Cells[1, 1].Font.Size = 15;
            obj.Cells[1, 1].Font.Bold = true;

            obj.Cells[2, 1] = "Địa chỉ: 123 Đường Code Dạo, Hải Phòng";
            obj.Cells[3, 1] = "Điện thoại: 0999.888.777";

            obj.Cells[5, 2] = "HÓA ĐƠN BÁN HÀNG";
            obj.Cells[5, 2].Font.Size = 20;
            obj.Cells[5, 2].Font.Bold = true;
            obj.Cells[5, 2].Font.Color = System.Drawing.Color.Red;

            // 3. Viết thông tin chung
            obj.Cells[7, 1] = "Mã Hóa Đơn: " + maHD;
            obj.Cells[8, 1] = "Khách hàng: " + tenKH;
            obj.Cells[9, 1] = "Ngày lập: " + ngayLap;

            // 4. Viết Tiêu đề bảng
            obj.Cells[11, 1] = "Tên Sản Phẩm";
            obj.Cells[11, 2] = "Số Lượng";
            obj.Cells[11, 3] = "Đơn Giá";
            obj.Cells[11, 4] = "Thành Tiền";

            // Tô đậm tiêu đề bảng
            obj.get_Range("A11", "D11").Font.Bold = true;
            obj.get_Range("A11", "D11").Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

            // 5. Duyệt lưới (DataGridView) để đổ dữ liệu vào
            int dong = 12; // Bắt đầu từ dòng 12
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (!row.IsNewRow) // Bỏ qua dòng trống cuối cùng
                {
                    obj.Cells[dong, 1] = row.Cells["colTenSP"].Value.ToString();
                    obj.Cells[dong, 2] = row.Cells["colSoLuong"].Value.ToString();
                    obj.Cells[dong, 3] = row.Cells["colDonGia"].Value.ToString();
                    obj.Cells[dong, 4] = row.Cells["colThanhTien"].Value.ToString();
                    dong++;
                }
            }

            // 6. Viết Tổng tiền
            obj.Cells[dong + 1, 3] = "TỔNG TIỀN:";
            obj.Cells[dong + 1, 3].Font.Bold = true;

            obj.Cells[dong + 1, 4] = tongTien;
            obj.Cells[dong + 1, 4].Font.Bold = true;
            obj.Cells[dong + 1, 4].Font.Color = System.Drawing.Color.Red;

            // 7. Hiển thị Excel lên
            obj.Visible = true;
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count <= 1)
            {
                MessageBox.Show("Chưa có sản phẩm nào để in!");
                return;
            }

            try
            {
                // Lấy thông tin từ giao diện
                // Mã HD tạm thời để trống hoặc lấy mã vừa lưu
                string tenKH = cboKhachHang.Text;
                string ngay = dtpNgayLap.Value.ToString("dd/MM/yyyy");
                string tong = lblTongTien.Text;

                // Gọi hàm xuất Excel
                XuatHoaDon("HD-Moi", tenKH, ngay, tong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in hóa đơn: " + ex.Message);
            }
        }
    }
}
