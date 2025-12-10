namespace QLCH
{
    partial class frmBanHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnInHoaDon = new Button();
            lblTongTien = new Label();
            btnThanhToan = new Button();
            btnThem = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtDonGia = new TextBox();
            numSoLuong = new NumericUpDown();
            cboSanPham = new ComboBox();
            dtpNgayLap = new DateTimePicker();
            cboKhachHang = new ComboBox();
            panel2 = new Panel();
            dgvGioHang = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnInHoaDon);
            panel1.Controls.Add(lblTongTien);
            panel1.Controls.Add(btnThanhToan);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtDonGia);
            panel1.Controls.Add(numSoLuong);
            panel1.Controls.Add(cboSanPham);
            panel1.Controls.Add(dtpNgayLap);
            panel1.Controls.Add(cboKhachHang);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(700, 323);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Enabled = false;
            btnInHoaDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInHoaDon.Location = new Point(413, 277);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(120, 29);
            btnInHoaDon.TabIndex = 8;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.BackColor = SystemColors.Control;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.Red;
            lblTongTien.Location = new Point(464, 215);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(69, 28);
            lblTongTien.TabIndex = 7;
            lblTongTien.Text = "0 VNĐ";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.OliveDrab;
            btnThanhToan.Location = new Point(553, 272);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(135, 35);
            btnThanhToan.TabIndex = 6;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.Blue;
            btnThem.Location = new Point(553, 24);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(144, 38);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm vào giỏ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 263);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 5;
            label5.Text = "Đơn giá";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 200);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 5;
            label4.Text = "Số lượng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 144);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 5;
            label3.Text = "Tên sản phẩm:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 85);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 5;
            label2.Text = "Ngày lập:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 35);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 5;
            label1.Text = "Khách hàng:";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(143, 260);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.ReadOnly = true;
            txtDonGia.Size = new Size(199, 27);
            txtDonGia.TabIndex = 4;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(143, 198);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(199, 27);
            numSoLuong.TabIndex = 3;
            numSoLuong.TextAlign = HorizontalAlignment.Right;
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(143, 141);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(390, 28);
            cboSanPham.TabIndex = 2;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(143, 80);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(199, 27);
            dtpNgayLap.TabIndex = 1;
            dtpNgayLap.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // cboKhachHang
            // 
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(143, 32);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(390, 28);
            cboKhachHang.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvGioHang);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 323);
            panel2.Name = "panel2";
            panel2.Size = new Size(700, 215);
            panel2.TabIndex = 1;
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AllowUserToDeleteRows = false;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDonGia, colSoLuong, colThanhTien });
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.Location = new Point(0, 0);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowHeadersWidth = 51;
            dgvGioHang.Size = new Size(700, 215);
            dgvGioHang.TabIndex = 0;
            // 
            // colMaSP
            // 
            colMaSP.DataPropertyName = "colMaSP";
            colMaSP.HeaderText = "Mã sản phẩm";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.ReadOnly = true;
            // 
            // colTenSP
            // 
            colTenSP.DataPropertyName = "colTenSP";
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "colDonGia";
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "colSoLuong";
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "colThanhTien";
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // frmBanHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 538);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmBanHang";
            Text = "Quản lý Bán hàng";
            Load += frmBanHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DateTimePicker dtpNgayLap;
        private ComboBox cboKhachHang;
        private TextBox txtDonGia;
        private NumericUpDown numSoLuong;
        private ComboBox cboSanPham;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnThanhToan;
        private Button btnThem;
        private DataGridView dgvGioHang;
        private Label lblTongTien;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colThanhTien;
        private Button btnInHoaDon;
    }
}