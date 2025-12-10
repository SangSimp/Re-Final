using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DoAnQuanLyPC.DAL;

namespace QLCH
{
    public partial class frmLoaiSP : Form
    {
        bool isThem = false;
        public frmLoaiSP()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            string sql = "SELECT * FROM LoaiSanPham";
            DataTable dt = KetNoi.GetData(sql);
            dgvDanhSach.DataSource = dt;
        }

        private void frmLoaiSP_Load(object sender, EventArgs e)
        {
            LoadData();
            ResetButtons();
        }
        private void ResetButtons()
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";

            // 2. LÀM MỜ (KHÓA) Ô NHẬP
            // Mã loại luôn khóa (vì tự tăng)
            txtMaLoai.Enabled = false;
            // Tên loại khóa lại, chờ bấm nút mới mở
            txtTenLoai.Enabled = false;

            // 3. Cài đặt nút bấm
            btnThem.Enabled = true;   // Chỉ nút Thêm sáng
            btnSua.Enabled = false;   // Nút Sửa tắt
            btnXoa.Enabled = false;   // Nút Xóa tắt
            btnLuu.Enabled = false;
        }


        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();

                isThem = false;
                btnLuu.Enabled = true;
                btnThem.Enabled = false;

               
            }
            txtTenLoai.Enabled = true;

            // Mã loại vẫn khóa (Enabled = false) vì không được sửa ID

            // 2. Bật các nút chức năng
            isThem = false; // Chuyển sang chế độ Sửa
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = true;

            // (Tùy chọn) Tắt nút Thêm để tránh bấm nhầm
            btnThem.Enabled = true; // Hoặc false tùy bạn
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra rỗng cả Mã và Tên
            if (txtTenLoai.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đủ Mã và Tên loại!");
                return;
            }

            string sql = "";

            if (isThem == true)
            {
                // --- SỬA ĐOẠN NÀY: Thêm MaLoai vào câu lệnh INSERT ---
                // Lưu ý: Nếu Mã Loại trong SQL là số (INT) thì bỏ dấu nháy đơn ' đi
                // Nếu Mã Loại là chữ (NVARCHAR) thì giữ nguyên dấu nháy đơn '

                // Cách viết cho Mã là CHỮ hoặc SỐ đều chạy được (tạm thời):
                sql = "INSERT INTO LoaiSanPham(TenLoai) VALUES (N'" + txtTenLoai.Text + "')";
            }
            else
            {
                if (txtMaLoai.Text == "") return;
                sql = "UPDATE LoaiSanPham SET TenLoai = N'" + txtTenLoai.Text + "' WHERE MaLoai = " + txtMaLoai.Text;
            }

            try
            {
                KetNoi.ExecuteQuery(sql);
                LoadData();

                if (isThem) MessageBox.Show("Thêm thành công!");
                else MessageBox.Show("Cập nhật thành công!");

                ResetButtons();
            }
            catch (Exception ex)
            {
                // Bắt lỗi trùng khóa chính (Ví dụ nhập mã 1 rồi nhập tiếp 1 nữa)
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void txtTenLoai_TextChanged(object sender, EventArgs e)
        {
            KiemTraNutLuu();
        }
        private void KiemTraNutLuu()
        {
            // Nếu cả 2 ô đều không rỗng thì mới cho Lưu
            if (txtTenLoai.Text.Trim() != "")
                btnLuu.Enabled = true;
           
        }

        private void txtMaLoai_TextChanged(object sender, EventArgs e)
        {
            KiemTraNutLuu();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            isThem = true;

            // 1. Xóa trắng
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";

            // 2. MỞ KHÓA Ô TÊN (Mã vẫn khóa vì tự tăng)
            txtTenLoai.Enabled = true;

            // 3. Xử lý nút bấm
            btnThem.Enabled = false; // Tắt nút Thêm
            btnLuu.Enabled = true;   // Bật nút Lưu

            txtTenLoai.Focus(); // Đưa chuột vào ô Tên nhập cho lẹ
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == "")
            {
                MessageBox.Show("Chọn một dòng để sửa!");
                return;
            }

            string sql = "UPDATE LoaiSanPham SET TenLoai = N'" + txtTenLoai.Text + "' WHERE MaLoai = " + txtMaLoai.Text;

            KetNoi.ExecuteQuery(sql);
            LoadData();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == "")
            {
                MessageBox.Show("Chọn một dòng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string sql = "DELETE FROM LoaiSanPham WHERE MaLoai = " + txtMaLoai.Text;
                KetNoi.ExecuteQuery(sql);
                LoadData();

                // Xóa xong thì làm sạch ô nhập
                txtMaLoai.Text = "";
                txtTenLoai.Text = "";
            }
        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            ResetButtons();
        }
    }
}
