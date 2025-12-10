using DoAnQuanLyPC.DAL;
using System;
using System.Windows.Forms;

namespace QLCH
{
    public partial class frmKhachHang : Form
    {
        bool isThem = false; // Cờ để biết đang Thêm hay đang Sửa

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            dgvKhachHang.AutoGenerateColumns = false;

            // 1. Load dữ liệu lên lưới
            LoadData();

            // 2. Đưa form về trạng thái ban đầu (Khóa hết ô nhập)
            ResetValues();
        }

        // --- HÀM DÙNG CHUNG QUAN TRỌNG NHẤT ---
        private void ResetValues()
        {
            // 1. Xóa trắng các ô textbox
            txtMaKH.Text = "";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";

            // 2. Khóa (Disable) các ô nhập liệu
            txtMaKH.Enabled = false;
            txtHoTen.Enabled = false;
            txtSDT.Enabled = false;
            txtDiaChi.Enabled = false;
            txtEmail.Enabled = false;

            // 3. Thiết lập trạng thái các nút bấm
            btnThem.Enabled = true;   // Cho phép thêm
            btnSua.Enabled = false;   // Chưa chọn dòng nào nên tắt Sửa
            btnXoa.Enabled = false;   // Chưa chọn dòng nào nên tắt Xóa
            btnLuu.Enabled = false;   // Chưa nhập gì nên tắt Lưu
            // btnBoQua.Enabled = false; // Nếu bạn có nút Bỏ qua
        }

        // Hàm này dùng để mở khóa khi bấm nút Thêm hoặc Sửa
        private void UnLockControl()
        {
            txtHoTen.Enabled = true;
            txtSDT.Enabled = true;
            txtDiaChi.Enabled = true;
            txtEmail.Enabled = true;

            // txtMaKH luôn khóa vì là IDENTITY tự tăng

            btnLuu.Enabled = true; // Cho phép lưu
            btnThem.Enabled = false; // Đang nhập thì tắt nút Thêm
        }

        private void LoadData()
        {
            string sql = "SELECT * FROM KhachHang";
            dgvKhachHang.DataSource = KetNoi.GetData(sql);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Khi click vào lưới, ta đổ dữ liệu lên nhưng VẪN KHÓA (chế độ xem)
            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

            txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtSDT.Text = row.Cells["SDT"].Value.ToString();

            // Xử lý null
            txtDiaChi.Text = row.Cells["DiaChi"].Value != DBNull.Value ? row.Cells["DiaChi"].Value.ToString() : "";
            txtEmail.Text = row.Cells["Email"].Value != DBNull.Value ? row.Cells["Email"].Value.ToString() : "";

            // Lúc này mới Bật nút Sửa và Xóa lên
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThem.Enabled = true; // Có thể bấm thêm người khác
            btnLuu.Enabled = false; // Chưa sửa gì thì chưa cho Lưu

            // Lưu ý: Các ô Textbox VẪN BỊ KHÓA (Enabled = false)
            // Người dùng phải bấm nút "Sửa" mới được sửa.
        }

        // Nếu bạn có nút Sửa riêng (Code thêm nút Sửa)
        private void btnSua_Click(object sender, EventArgs e)
        {

        }

        // Nút Bỏ qua / Làm mới
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            // Quay về trạng thái ban đầu
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            isThem = true;     // Đánh dấu là đang Thêm mới
            ResetValues();     // Xóa trắng dữ liệu cũ
            UnLockControl();   // Mở khóa các ô để bắt đầu nhập

            txtHoTen.Focus();  // Đặt con trỏ chuột vào ô Tên
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "") return;

            isThem = false;    // Đang là chế độ Sửa
            UnLockControl();   // Mở khóa textbox cho người dùng sửa

            btnSua.Enabled = false; // Đang sửa rồi
            btnXoa.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn khách nào chưa
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn khách hàng nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận (Rất quan trọng để tránh xóa nhầm)
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng: " + txtHoTen.Text + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // 3. Viết câu lệnh SQL Xóa
                    // Lưu ý: MaKH là số nên không cần dấu nháy đơn ' '
                    string sql = "DELETE FROM KhachHang WHERE MaKH = " + txtMaKH.Text;

                    // 4. Thực thi
                    KetNoi.ExecuteQuery(sql);

                    // 5. Nạp lại dữ liệu và Xóa trắng form
                    LoadData();
                    ResetValues();
                    MessageBox.Show("Đã xóa thành công!");
                }
                catch (Exception ex)
                {
                    // Lỗi thường gặp: Khách này đã mua hàng (có trong bảng HoaDon) nên không xóa được
                    MessageBox.Show("Không thể xóa khách hàng này vì họ đã có lịch sử mua hàng!\nLỗi chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu
            if (txtHoTen.Text == "")
            {
                MessageBox.Show("Chưa nhập tên!");
                txtHoTen.Focus();
                return;
            }

            string sql = "";

            // Xử lý Thêm hoặc Sửa
            if (isThem)
            {
                // INSERT (Không chèn MaKH)
                sql = string.Format("INSERT INTO KhachHang(HoTen, SDT, DiaChi, Email) VALUES(N'{0}', '{1}', N'{2}', '{3}')",
                                    txtHoTen.Text, txtSDT.Text, txtDiaChi.Text, txtEmail.Text);
            }
            else
            {
                // UPDATE
                sql = string.Format("UPDATE KhachHang SET HoTen=N'{0}', SDT='{1}', DiaChi=N'{2}', Email='{3}' WHERE MaKH={4}",
                                    txtHoTen.Text, txtSDT.Text, txtDiaChi.Text, txtEmail.Text, txtMaKH.Text);
            }

            try
            {
                KetNoi.ExecuteQuery(sql);
                LoadData();       // Nạp lại bảng
                ResetValues();    // Lưu xong thì khóa lại như lúc đầu
                MessageBox.Show("Thao tác thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}