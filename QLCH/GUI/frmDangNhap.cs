using DoAnQuanLyPC.DAL;
using System.Data;

namespace QLCH
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                System.Data.DataTable dt = DoAnQuanLyPC.DAL.KetNoi.GetData("SELECT * FROM TaiKhoan");

                if (dt != null && dt.Rows.Count > 0)
                {
                    MessageBox.Show("Kết nối OK! Admin là: " + dt.Rows[0]["TenDangNhap"].ToString());
                }
                else
                {
                    MessageBox.Show("Kết nối được nhưng chưa có dữ liệu hoặc lỗi SQL.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Toang rồi: " + ex.Message);
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string u = txtTenDangNhap.Text;
            string p = txtMatKhau.Text;

            if (u == "") { MessageBox.Show("Nhập tên đăng nhập!"); return; }
            if (p == "") { MessageBox.Show("Nhập mật khẩu!"); return; }

            // Kiểm tra trong SQL
            string sql = string.Format("SELECT * FROM TaiKhoan WHERE TenDangNhap='{0}' AND MatKhau='{1}'", u, p);
            DataTable dt = KetNoi.GetData(sql);

            if (dt.Rows.Count > 0)
            {
                // Đăng nhập thành công!
                MessageBox.Show("Đăng nhập thành công!");

                // Lưu thông tin người dùng lại để phân quyền
                Program.QuyenHan = int.Parse(dt.Rows[0]["QuyenHan"].ToString());
                Program.TenHienThi = dt.Rows[0]["HoTen"].ToString();

                // Mở form chính
                frmMain f = new frmMain();
                this.Hide(); // Ẩn form đăng nhập đi
                f.ShowDialog();

                // Khi form chính đóng thì đóng luôn app
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
