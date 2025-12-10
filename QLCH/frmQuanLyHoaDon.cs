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
using app = Microsoft.Office.Interop.Excel.Application;

namespace QLCH
{
    public partial class frmQuanLyHoaDon : Form
    {
        public frmQuanLyHoaDon()
        {
            InitializeComponent();
        }

        private void frmQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
        }
        private void LoadDanhSachHoaDon()
        {
            // Kết nối bảng HoaDon với KhachHang và NhanVien để lấy tên hiển thị cho đẹp
            string sql = @"SELECT hd.MaHD, hd.NgayLap, k.HoTen, nv.HoTen as NguoiBan, hd.TongTien 
                           FROM HoaDon hd
                           LEFT JOIN KhachHang k ON hd.MaKH = k.MaKH
                           LEFT JOIN TaiKhoan nv ON hd.MaNV = nv.TenDangNhap
                           ORDER BY hd.NgayLap DESC"; // Sắp xếp ngày mới nhất lên đầu

            dgvHoaDon.DataSource = KetNoi.GetData(sql);
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                // Lấy Mã Hóa Đơn của dòng vừa bấm
                string maHD = dgvHoaDon.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Truy vấn bảng ChiTietHoaDon, nối với bảng SanPham để lấy tên SP
                string sqlChiTiet = string.Format(@"SELECT sp.TenSP, ct.SoLuongMua, ct.DonGiaBan, ct.ThanhTien
                                                    FROM ChiTietHoaDon ct, SanPham sp
                                                    WHERE ct.MaSP = sp.MaSP 
                                                    AND ct.MaHD = {0}", maHD);

                dgvChiTiet.DataSource = KetNoi.GetData(sqlChiTiet);
            }
            catch { }
        }
        private void InHoaDonLichSu(string maHD, string tenKH, string ngayLap, string tongTien)
        {
            // 1. Khởi tạo Excel
            app obj = new app();
            obj.Application.Workbooks.Add(Type.Missing);
            obj.Columns.ColumnWidth = 25;

            // 2. Viết Tiêu đề (Giống hệt bên Bán Hàng)
            obj.Cells[1, 1] = "CỬA HÀNG LINH KIỆN PC FUTURE TRIP";
            obj.Cells[1, 1].Font.Size = 15;
            obj.Cells[1, 1].Font.Bold = true;

            obj.Cells[2, 1] = "Địa chỉ: 123 Đường Code Dạo, Hải Phòng";
            obj.Cells[3, 1] = "Điện thoại: 0999.888.777";

            obj.Cells[5, 2] = "HÓA ĐƠN BÁN LẺ"; // Đổi tiêu đề chút cho ngầu
            obj.Cells[5, 2].Font.Size = 20;
            obj.Cells[5, 2].Font.Bold = true;
            obj.Cells[5, 2].Font.Color = System.Drawing.Color.Red;

            // 3. Thông tin chung
            obj.Cells[7, 1] = "Mã Hóa Đơn: " + maHD;
            obj.Cells[8, 1] = "Khách hàng: " + tenKH;
            obj.Cells[9, 1] = "Ngày lập: " + ngayLap;

            // 4. Tiêu đề cột
            obj.Cells[11, 1] = "Tên Sản Phẩm";
            obj.Cells[11, 2] = "Số Lượng";
            obj.Cells[11, 3] = "Đơn Giá";
            obj.Cells[11, 4] = "Thành Tiền";
            obj.get_Range("A11", "D11").Font.Bold = true;

            // 5. Đổ dữ liệu từ dgvChiTiet (Phần này khác bên Bán Hàng)
            int dong = 12;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                // Vì dgvChiTiet load từ SQL nên không có dòng trống cuối cùng (IsNewRow)
                // Ta truy cập bằng chỉ số cột (Index) cho an toàn: 0-Tên, 1-SL, 2-Giá, 3-Tiền
                // (Dựa theo câu SQL bạn viết ở tin nhắn trước)
                if (row.IsNewRow) continue;
                try
                {
                    obj.Cells[dong, 1] = row.Cells[0].Value.ToString(); // TenSP
                    obj.Cells[dong, 2] = row.Cells[1].Value.ToString(); // SoLuong
                    obj.Cells[dong, 3] = row.Cells[2].Value.ToString(); // DonGia
                    obj.Cells[dong, 4] = row.Cells[3].Value.ToString(); // ThanhTien
                    dong++;
                }
                catch { }
            }

            // 6. Tổng tiền
            obj.Cells[dong + 1, 3] = "TỔNG TIỀN:";
            obj.Cells[dong + 1, 3].Font.Bold = true;
            obj.Cells[dong + 1, 4] = tongTien;
            obj.Cells[dong + 1, 4].Font.Bold = true;
            obj.Cells[dong + 1, 4].Font.Color = System.Drawing.Color.Red;

            obj.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn hóa đơn nào chưa
            if (dgvHoaDon.CurrentRow == null || dgvHoaDon.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!");
                return;
            }

            try
            {
                // Lấy thông tin từ dòng đang chọn ở bảng dgvHoaDon
                DataGridViewRow row = dgvHoaDon.CurrentRow;

                // Lưu ý: Thứ tự Cell[0], [1]... phải khớp với câu lệnh SELECT của dgvHoaDon
                // SQL cũ: SELECT hd.MaHD, hd.NgayLap, k.TenKH, nv.HoTen, hd.TongTien

                string maHD = row.Cells[0].Value.ToString();

                // Format ngày cho đẹp
                string ngayLap = Convert.ToDateTime(row.Cells[1].Value).ToString("dd/MM/yyyy");

                string tenKH = row.Cells[2].Value.ToString();

                // Format tiền có dấu phẩy
                string tongTien = Convert.ToDecimal(row.Cells[4].Value).ToString("N0") + " VNĐ";

                // Gọi hàm in
                InHoaDonLichSu(maHD, tenKH, ngayLap, tongTien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message);
            }
        }
    }
}
