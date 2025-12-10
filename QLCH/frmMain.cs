using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLCH
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            frmDangNhap f = new frmDangNhap();
            f.Show();
        }

        private void loạiSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoaiSP f = new frmLoaiSP();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void sảnPhẩmVàLinhKiệnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSanPham f = new frmSanPham();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void bánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBanHang f = new frmBanHang();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.Text = "Phần mềm quản lý - Xin chào: " + Program.TenHienThi;

            // Phân quyền
            if (Program.QuyenHan == 0) // Là Nhân viên
            {
                // Ẩn các menu quan trọng
                quảnLýToolStripMenuItem.Visible = false;  // Menu Quản lý (SP, Loại, KH, NV)
                thốngKêToolStripMenuItem.Visible = false; // Menu Thống kê

                // Chỉ để lại Menu Bán hàng và Hệ thống
            }
            else if (Program.QuyenHan == 1) // Là Admin
            {
                // Hiện tất cả (Mặc định đã hiện rồi nên ko cần code)
            }
        }

        private void lịchSửĐơnHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyHoaDon f = new frmQuanLyHoaDon();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }
    }
}
