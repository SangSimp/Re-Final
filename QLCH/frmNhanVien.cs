using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DoAnQuanLyPC.DAL; // Namespace chứa class KetNoi

namespace QLCH
{
    public partial class frmNhanVien : Form
    {
        bool isThem = false; // Biến cờ: True = Thêm, False = Sửa

        public frmNhanVien()
        {
            InitializeComponent();
            // Gọi luôn hàm này để vừa chạy lên là khóa nút ngay
            ResetButtons();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            dgvNhanVien.AutoGenerateColumns = false; // Tắt tự tạo cột

            // Load ComboBox Giới tính
            if (cboGioiTinh.Items.Count == 0)
            {
                cboGioiTinh.Items.Add("Nam");
                cboGioiTinh.Items.Add("Nữ");
                cboGioiTinh.Items.Add("Khác");
            }

            LoadData();
            ResetButtons();
        }

        private void LoadData()
        {
            string sql = "SELECT * FROM NhanVien";
            DataTable dt = KetNoi.GetData(sql);
            dgvNhanVien.DataSource = dt;
        }

        // --- HÀM 1: ĐƯA FORM VỀ TRẠNG THÁI BAN ĐẦU (Giống frmLoaiSP) ---
        private void ResetButtons()
        {
            // 1. Xóa trắng dữ liệu
            txtMaNV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            cboGioiTinh.SelectedIndex = -1;
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";
            txtTenDangNhap.Text = "";

            // 2. Khóa các ô nhập liệu (Để đạt yêu cầu "tắt đi khi load")
            txtMaNV.ReadOnly = true; // Mã tự tăng luôn khóa

            SetEnableTextBox(false); // Hàm phụ để khóa nhanh các ô còn lại

            // 3. Cài đặt trạng thái nút (Y hệt mẫu)
            btnThem.Enabled = true;     // Cho phép thêm
            btnLuu.Enabled = false;     // Ẩn nút lưu
            btnSua.Enabled = false;     // Ẩn sửa
            btnXoa.Enabled = false;     // Ẩn xóa
            btnHuy.Enabled = false;
            dgvNhanVien.Enabled = true; // Cho phép bấm vào lưới
        }

        // Hàm phụ để Bật/Tắt các ô nhập liệu cho gọn code
        private void SetEnableTextBox(bool trangThai)
        {
            txtHoTen.Enabled = trangThai;
            dtpNgaySinh.Enabled = trangThai;
            cboGioiTinh.Enabled = trangThai;
            txtSDT.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;
            txtEmail.Enabled = trangThai;
            txtTenDangNhap.Enabled = trangThai;
        }

        // --- HÀM 2: CLICK VÀO LƯỚI (Giống dgvDanhSach_CellClick) ---
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                // Đổ dữ liệu lên
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();

                if (row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                // Logic nút bấm: Đang chọn dòng -> Là chế độ Xem/Sửa
                isThem = false;

                // Mở khóa ô nhập để cho phép sửa
                SetEnableTextBox(true);

                // Điều khiển nút
                btnThem.Enabled = true;
                btnLuu.Enabled = true;  // Cho phép lưu cập nhật
                btnSua.Enabled = true;  // Sáng nút sửa (nếu có)
                btnXoa.Enabled = true;  // Sáng nút xóa
                btnHuy.Enabled = true;
            }
        }

        // --- HÀM 3: NÚT THÊM (Giống btnThem_Click_1) ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Chuyển cờ sang trạng thái THÊM
            isThem = true;

            // 2. Reset để xóa trắng
            ResetButtons();

            // 3. Mở khóa ô nhập liệu
            SetEnableTextBox(true);

            // 4. Khóa nút Thêm, Mở nút Lưu
            btnThem.Enabled = false;
            btnLuu.Enabled = true;

            // Focus vào ô tên
            txtHoTen.Focus();
        }

        // --- HÀM 4: NÚT LƯU (Giống btnLuu_Click - Chứa cả Thêm và Sửa) ---
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra rỗng
            if (txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Họ tên!");
                return;
            }
            if (txtTenDangNhap.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập!");
                return;
            }

            string ngaySinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd");
            string gioiTinh = cboGioiTinh.Text;
            string sql = "";

            try
            {
                if (isThem == true)
                {
                    // --- BƯỚC A: TẠO TÀI KHOẢN TRƯỚC (QUAN TRỌNG) ---
                    // Vì bảng NhanVien nối với TaiKhoan, nên phải có TaiKhoan trước mới thêm được NhanVien.
                    // Mặc định tạo tài khoản mới với Mật khẩu là '1' và Quyền là 0 (Nhân viên)

                    // Kiểm tra xem tên đăng nhập đã tồn tại chưa
                    string checkTk = "SELECT * FROM TaiKhoan WHERE TenDangNhap = '" + txtTenDangNhap.Text + "'";
                    if (KetNoi.GetData(checkTk).Rows.Count > 0)
                    {
                        MessageBox.Show("Tên đăng nhập này đã tồn tại! Vui lòng chọn tên khác.");
                        return;
                    }

                    // Chèn vào bảng TaiKhoan
                    string sqlTaiKhoan = string.Format("INSERT INTO TaiKhoan(TenDangNhap, MatKhau, HoTen, QuyenHan) VALUES('{0}', '{1}', N'{2}', {3})",
                                                        txtTenDangNhap.Text, "1", txtHoTen.Text, 0);
                    KetNoi.ExecuteQuery(sqlTaiKhoan);
                    // -----------------------------------------------

                    // --- BƯỚC B: SAU ĐÓ MỚI THÊM NHÂN VIÊN ---
                    sql = string.Format("INSERT INTO NhanVien(HoTen, NgaySinh, GioiTinh, SDT, DiaChi, Email, TenDangNhap) VALUES(N'{0}', '{1}', N'{2}', '{3}', N'{4}', '{5}', '{6}')",
                                        txtHoTen.Text, ngaySinh, gioiTinh, txtSDT.Text, txtDiaChi.Text, txtEmail.Text, txtTenDangNhap.Text);

                    KetNoi.ExecuteQuery(sql);
                    MessageBox.Show("Thêm nhân viên & Tạo tài khoản thành công!");
                }
                else
                {
                    // UPDATE (Dựa vào MaNV đang hiện trên Textbox)
                    if (txtMaNV.Text == "") return;

                    // Lưu ý: Thường người ta không cho sửa Tên Đăng Nhập ở đây vì dính khóa ngoại phức tạp.
                    // Nên chỉ cập nhật thông tin cá nhân.
                    sql = string.Format("UPDATE NhanVien SET HoTen=N'{0}', NgaySinh='{1}', GioiTinh=N'{2}', SDT='{3}', DiaChi=N'{4}', Email='{5}' WHERE MaNV={6}",
                                        txtHoTen.Text, ngaySinh, gioiTinh, txtSDT.Text, txtDiaChi.Text, txtEmail.Text, txtMaNV.Text);

                    KetNoi.ExecuteQuery(sql);
                    MessageBox.Show("Cập nhật thành công!");
                }

                LoadData();
                ResetButtons(); // Quay về ban đầu
            }
            catch (Exception ex)
            {
                // Nếu lỗi xảy ra (ví dụ trùng tên đăng nhập mà check sót), cần báo lỗi rõ ràng
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- HÀM 5: NÚT XÓA (Giống btnXoa_Click_1) ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Chọn một dòng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM NhanVien WHERE MaNV = " + txtMaNV.Text;
                    KetNoi.ExecuteQuery(sql);
                    LoadData();
                    ResetButtons();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // --- HÀM 6: NÚT HỦY / LÀM MỚI (Giống btnLamMoi_Click_1) ---
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetButtons();
        }
    }
}