using DoAnQuanLyPC.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace QLCH
{
    public partial class frmSanPham : Form
    {
        string duongDanAnh = "";
        bool isThem = false;
        public frmSanPham()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.RowTemplate.Height = 60;
            LoadComboBox(); // Load danh sách loại trước
            LoadData();
            ResetValues();
        }
        private void LoadComboBox()
        {
            DataTable dt = KetNoi.GetData("SELECT * FROM LoaiSanPham");
            cboLoaiSanPham.DataSource = dt;
            cboLoaiSanPham.DisplayMember = "TenLoai";
            cboLoaiSanPham.ValueMember = "MaLoai";
        }
        private void ResetValues()
        {
            // 1. Xóa trắng dữ liệu
            txtMaSanPham.Text = "";
            txtTenSanPham.Text = "";
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuong.Value = 0;
            // ... xóa tiếp các ô khác nếu có ...

            // 2. KHÓA (LÀM MỜ) CÁC Ô NHẬP LIỆU
            // Dùng Enabled = false thì nó sẽ mờ đi (xám xịt)
            txtMaSanPham.Enabled = false;
            txtTenSanPham.Enabled = false;
            cboLoaiSanPham.Enabled = false;
            numGiaNhap.Enabled = false;
            numGiaBan.Enabled = false;
            numSoLuong.Enabled = false;

            // 3. Cài đặt nút bấm (Chỉ nút Thêm được sáng)
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
        }
        private void LoadData()
        {
            // Chú ý các chữ sau chữ "AS" hoặc tên cột sau dấu chấm
            string sql = @"SELECT 
                            sp.MaSP,       -- Khớp với DataPropertyName='MaSP'
                            sp.TenSP,      -- Khớp với DataPropertyName='TenSP'
                            l.TenLoai,     -- Khớp với DataPropertyName='TenLoai'
                            sp.DonGiaNhap, -- Khớp với DataPropertyName='DonGiaNhap'
                            sp.DonGiaBan,  -- Khớp với DataPropertyName='DonGiaBan'
                            sp.SoLuongTon,  -- Khớp với DataPropertyName='SoLuongTon'
                            sp.AnhSP       -- Khớp với DataPropertyName='AnhSP'
                           FROM SanPham sp, LoaiSanPham l 
                           WHERE sp.MaLoai = l.MaLoai";

            dgvSanPham.DataSource = KetNoi.GetData(sql);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;

            // 2. XÓA TRẮNG TOÀN BỘ DỮ LIỆU (Dù đang hiển thị dòng nào cũng xóa hết)
            txtMaSanPham.Text = "";
            txtTenSanPham.Text = "";
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuong.Value = 0;
            cboLoaiSanPham.SelectedIndex = -1; // Bỏ chọn combobox

            // 3. MỞ KHÓA CÁC Ô ĐỂ NHẬP
            // (Nếu dùng Panel thì chỉ cần panel.Enabled = true)
            txtMaSanPham.Enabled = true;   // Cho phép bấm vào
            txtMaSanPham.ReadOnly = false;
            txtTenSanPham.Enabled = true;
            cboLoaiSanPham.Enabled = true;
            numGiaNhap.Enabled = true;
            numGiaBan.Enabled = true;
            numSoLuong.Enabled = true;

            // 4. CẤU HÌNH NÚT BẤM
            btnThem.Enabled = false; // Đang thêm rồi thì tắt nút Thêm đi (để người dùng tập trung nhập)
            btnSua.Enabled = false;  // Tắt sửa
            btnXoa.Enabled = false;  // Tắt xóa
            btnLuu.Enabled = true;   // Bật nút Lưu để xác nhận thêm

            // Đưa con trỏ chuột vào ô đầu tiên
            txtMaSanPham.Focus();
        }

        // Dùng sự kiện CellClick (Click bất cứ đâu trên dòng)
        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaSanPham.Text == "" || txtTenSanPham.Text == "")
            {
                MessageBox.Show("Nhập thiếu thông tin!");
                return;
            }

            // ==========================================================
            // --- BƯỚC 1: XỬ LÝ ẢNH TRƯỚC (ĐƯA LÊN ĐẦU) ---
            // ==========================================================
            string tenFileAnh = ""; // Khởi tạo rỗng

            if (duongDanAnh != "") // Nếu người dùng có chọn ảnh mới
            {
                try
                {
                    // a. Lấy tên file
                    tenFileAnh = Path.GetFileName(duongDanAnh);

                    // b. Tạo đường dẫn đích
                    string folderPath = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                    string destPath = Path.Combine(folderPath, tenFileAnh);

                    // c. Copy file
                    File.Copy(duongDanAnh, destPath, true);
                }
                catch { }
            }
            // ==========================================================


            // --- BƯỚC 2: SAU ĐÓ MỚI VIẾT CÂU LỆNH SQL ---
            string sql = "";
            string maLoai = cboLoaiSanPham.SelectedValue.ToString();

            if (isThem)
            {
                // INSERT: Lúc này tenFileAnh đã có dữ liệu từ Bước 1
                sql = string.Format("INSERT INTO SanPham(MaSP, TenSP, MaLoai, DonGiaNhap, DonGiaBan, SoLuongTon, AnhSP) " +
                                    "VALUES(N'{0}', N'{1}', {2}, {3}, {4}, {5}, N'{6}')",
                                    txtMaSanPham.Text, txtTenSanPham.Text, maLoai,
                                    numGiaNhap.Value, numGiaBan.Value, numSoLuong.Value,
                                    tenFileAnh);
            }
            else // UPDATE
            {
                if (tenFileAnh != "")
                {
                    // Có ảnh mới -> Cập nhật cả cột AnhSP
                    sql = string.Format("UPDATE SanPham SET TenSP = N'{0}', MaLoai={1}, DonGiaNhap={2}, DonGiaBan={3}, SoLuongTon={4}, AnhSP=N'{5}' WHERE MaSP='{6}'",
                                   txtTenSanPham.Text, maLoai,
                                   numGiaNhap.Value, numGiaBan.Value, numSoLuong.Value,
                                   tenFileAnh, txtMaSanPham.Text);
                }
                else
                {
                    // Không chọn ảnh mới -> Giữ nguyên ảnh cũ (Không đụng vào cột AnhSP)
                    sql = string.Format("UPDATE SanPham SET TenSP = N'{0}', MaLoai={1}, DonGiaNhap={2}, DonGiaBan={3}, SoLuongTon={4} WHERE MaSP='{5}'",
                                   txtTenSanPham.Text, maLoai,
                                   numGiaNhap.Value, numGiaBan.Value, numSoLuong.Value,
                                   txtMaSanPham.Text);
                }
            }

            // --- BƯỚC 3: THỰC THI SQL ---
            try
            {
                KetNoi.ExecuteQuery(sql);
                LoadData();
                MessageBox.Show("Thành công!");

                // Reset lại
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Reset dữ liệu
            txtMaSanPham.Text = "";
            txtTenSanPham.Text = "";
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuong.Value = 0;

            // Reset trạng thái nút
            txtMaSanPham.ReadOnly = false; // Cho phép nhập mã (để chuẩn bị thêm mới)
            btnThem.Enabled = true;   // Hiện nút Thêm
            btnLuu.Enabled = false;   // Ẩn nút Lưu

            // Reset cờ (mặc định coi như đang chờ thêm)
            isThem = false;
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Tránh lỗi khi bấm vào tiêu đề cột
            if (e.RowIndex < 0) return;

            // 2. Lấy dòng hiện tại
            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

            // 3. Đổ dữ liệu lên (Thêm try-catch để tránh lỗi nếu tên cột sai)
            try
            {
                txtMaSanPham.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSanPham.Text = row.Cells["TenSP"].Value.ToString();

                // Ép kiểu số cẩn thận cho NumericUpDown
                numGiaNhap.Value = Convert.ToDecimal(row.Cells["DonGiaNhap"].Value);
                numGiaBan.Value = Convert.ToDecimal(row.Cells["DonGiaBan"].Value);
                numSoLuong.Value = Convert.ToDecimal(row.Cells["SoLuongTon"].Value);

                cboLoaiSanPham.Text = row.Cells["TenLoai"].Value.ToString();

                // 4. Bật chế độ Sửa
                isThem = false; // Đang sửa
                txtMaSanPham.ReadOnly = true; // Khóa mã
                btnThem.Enabled = true; // Tắt thêm
                btnLuu.Enabled = true;   // Bật lưu
            }
            catch (Exception ex)
            {
                // Nếu lỗi này hiện ra, hãy xem Nguyên nhân 2 bên dưới
                MessageBox.Show("Lỗi lấy dữ liệu: " + ex.Message);
            }
            try
            {
                // Lấy tên ảnh từ cột ẩn colAnhSP
                // Kiểm tra null để tránh lỗi nếu sản phẩm chưa có ảnh
                string tenAnh = "";
                if (row.Cells["colAnhSP"].Value != null)
                {
                    tenAnh = row.Cells["colAnhSP"].Value.ToString();
                }
                else
                {
                    tenAnh = ""; // Gán chuỗi rỗng để không bị lỗi ở các dòng sau
                }

                // Nếu có tên ảnh thì mới đi tìm
                if (tenAnh != "")
                {
                    // Tạo đường dẫn đến thư mục Images trong máy
                    string folderPath = Path.Combine(Application.StartupPath, "Images");
                    string fullPath = Path.Combine(folderPath, tenAnh);

                    // Kiểm tra xem file ảnh có thật sự tồn tại trong ổ cứng không?
                    if (File.Exists(fullPath))
                    {
                        picAnhSP.Image = Image.FromFile(fullPath); // Load ảnh lên
                    }
                    else
                    {
                        picAnhSP.Image = null; // Có tên trong SQL nhưng mất file -> Xóa trắng
                    }
                }
                else
                {
                    picAnhSP.Image = null; // Không có tên ảnh -> Xóa trắng
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi thì cứ xóa trắng ảnh cho an toàn, không làm crash phần mềm
                picAnhSP.Image = null;
            }

            // Reset đường dẫn tạm
            duongDanAnh = "";
            txtTenSanPham.Enabled = true;
            cboLoaiSanPham.Enabled = true;
            numGiaNhap.Enabled = true;
            numGiaBan.Enabled = true;
            numSoLuong.Enabled = true;

            // Riêng Mã SP thì vẫn phải khóa (vì là khóa chính không được sửa)
            txtMaSanPham.Enabled = false;

            // 2. Bật nút
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = true; // Cho phép lưu cập nhật
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Ảnh JPG/PNG|*.jpg;*.png;*.jpeg"; // Chỉ cho chọn file ảnh

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                // 1. Hiện ảnh lên form
                picAnhSP.Image = Image.FromFile(dlg.FileName);

                // 2. Lưu đường dẫn file vào biến để lát nữa nút Lưu dùng
                duongDanAnh = dlg.FileName;
            }
        }

        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // 1. Kiểm tra xem có phải cột Hình Ảnh không?
            if (dgvSanPham.Columns[e.ColumnIndex].Name == "colHinhAnh")
            {
                // 2. Lấy dòng hiện tại
                var row = dgvSanPham.Rows[e.RowIndex];

                // 3. Lấy tên file từ cột ẩn (colAnhSP)
                // (Cột này chứa dữ liệu từ SQL mà mình đã làm ở bước trước)
                string tenFile = "";
                if (row.Cells["colAnhSP"].Value != null)
                {
                    tenFile = row.Cells["colAnhSP"].Value.ToString();
                }

                // 4. Nếu có tên file thì load ảnh
                if (tenFile != "")
                {
                    string path = Path.Combine(Application.StartupPath, "Images", tenFile);

                    if (File.Exists(path))
                    {
                        // Load ảnh từ file và gán vào giá trị hiển thị (e.Value)
                        e.Value = Image.FromFile(path);
                    }
                    else
                    {
                        e.Value = null; // Không thấy file thì để trống
                    }
                }
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string sql = "";

            if (tuKhoa == "")
            {
                // Nếu ô tìm kiếm rỗng thì load lại tất cả
                LoadData();
                return;
            }
            else
            {
                // --- LOGIC MỚI: TÌM THEO TÊN SP HOẶC TÊN LOẠI ---
                // sp.TenSP: Tên sản phẩm
                // l.TenLoai: Tên loại (RAM, CPU, Laptop...)

                sql = string.Format(@"SELECT sp.MaSP, sp.TenSP, l.TenLoai, sp.DonGiaNhap, sp.DonGiaBan, sp.SoLuongTon, sp.AnhSP 
                              FROM SanPham sp, LoaiSanPham l 
                              WHERE sp.MaLoai = l.MaLoai 
                              AND (sp.TenSP LIKE N'%{0}%' OR l.TenLoai LIKE N'%{0}%')", tuKhoa);
            }

            // Đổ dữ liệu vào lưới
            DataTable dt = KetNoi.GetData(sql);
            dgvSanPham.DataSource = dt;
        }
    }
}
