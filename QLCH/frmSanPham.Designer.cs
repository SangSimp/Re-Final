namespace QLCH
{
    partial class frmSanPham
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
            dgvSanPham = new DataGridView();
            MaSP = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            DonGiaNhap = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            colAnhSP = new DataGridViewImageColumn();
            colHinhAnh = new DataGridViewImageColumn();
            panel1 = new Panel();
            btnChonAnh = new Button();
            picAnhSP = new PictureBox();
            numSoLuong = new NumericUpDown();
            numGiaBan = new NumericUpDown();
            numGiaNhap = new NumericUpDown();
            cboLoaiSanPham = new ComboBox();
            txtTenSanPham = new TextBox();
            txtMaSanPham = new TextBox();
            btnLuu = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label7 = new Label();
            txtTimKiem = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhSP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToDeleteRows = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Columns.AddRange(new DataGridViewColumn[] { MaSP, TenSP, TenLoai, DonGiaNhap, DonGiaBan, SoLuongTon, colAnhSP, colHinhAnh });
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.Location = new Point(0, 0);
            dgvSanPham.Margin = new Padding(3, 4, 3, 4);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.Size = new Size(1031, 346);
            dgvSanPham.TabIndex = 2;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            dgvSanPham.CellContentClick += dgvSanPham_CellContentClick;
            dgvSanPham.CellFormatting += dgvSanPham_CellFormatting;
            // 
            // MaSP
            // 
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "Mã sản phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            // 
            // TenSP
            // 
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "Tên sản phẩm";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.HeaderText = "Loại sản phẩm";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            TenLoai.ReadOnly = true;
            // 
            // DonGiaNhap
            // 
            DonGiaNhap.DataPropertyName = "DonGiaNhap";
            DonGiaNhap.HeaderText = "Giá nhập";
            DonGiaNhap.MinimumWidth = 6;
            DonGiaNhap.Name = "DonGiaNhap";
            DonGiaNhap.ReadOnly = true;
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            DonGiaBan.ReadOnly = true;
            // 
            // SoLuongTon
            // 
            SoLuongTon.DataPropertyName = "SoLuongTon";
            SoLuongTon.HeaderText = "Số lượng";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            SoLuongTon.ReadOnly = true;
            // 
            // colAnhSP
            // 
            colAnhSP.DataPropertyName = "AnhSP";
            colAnhSP.HeaderText = "Ảnh";
            colAnhSP.MinimumWidth = 6;
            colAnhSP.Name = "colAnhSP";
            colAnhSP.ReadOnly = true;
            colAnhSP.Visible = false;
            // 
            // colHinhAnh
            // 
            colHinhAnh.HeaderText = "Hình ảnh";
            colHinhAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colHinhAnh.MinimumWidth = 6;
            colHinhAnh.Name = "colHinhAnh";
            colHinhAnh.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(btnChonAnh);
            panel1.Controls.Add(picAnhSP);
            panel1.Controls.Add(numSoLuong);
            panel1.Controls.Add(numGiaBan);
            panel1.Controls.Add(numGiaNhap);
            panel1.Controls.Add(cboLoaiSanPham);
            panel1.Controls.Add(txtTenSanPham);
            panel1.Controls.Add(txtMaSanPham);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnLamMoi);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1031, 325);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChonAnh.Location = new Point(806, 200);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(94, 29);
            btnChonAnh.TabIndex = 22;
            btnChonAnh.Text = "Đổi ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // picAnhSP
            // 
            picAnhSP.BorderStyle = BorderStyle.FixedSingle;
            picAnhSP.Location = new Point(780, 29);
            picAnhSP.Name = "picAnhSP";
            picAnhSP.Size = new Size(146, 165);
            picAnhSP.SizeMode = PictureBoxSizeMode.StretchImage;
            picAnhSP.TabIndex = 21;
            picAnhSP.TabStop = false;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(590, 167);
            numSoLuong.Margin = new Padding(3, 4, 3, 4);
            numSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(131, 27);
            numSoLuong.TabIndex = 18;
            numSoLuong.TextAlign = HorizontalAlignment.Right;
            numSoLuong.ThousandsSeparator = true;
            // 
            // numGiaBan
            // 
            numGiaBan.Location = new Point(590, 96);
            numGiaBan.Margin = new Padding(3, 4, 3, 4);
            numGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.Size = new Size(131, 27);
            numGiaBan.TabIndex = 19;
            numGiaBan.TextAlign = HorizontalAlignment.Right;
            numGiaBan.ThousandsSeparator = true;
            // 
            // numGiaNhap
            // 
            numGiaNhap.Location = new Point(590, 29);
            numGiaNhap.Margin = new Padding(3, 4, 3, 4);
            numGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(131, 27);
            numGiaNhap.TabIndex = 20;
            numGiaNhap.TextAlign = HorizontalAlignment.Right;
            numGiaNhap.ThousandsSeparator = true;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(187, 165);
            cboLoaiSanPham.Margin = new Padding(3, 4, 3, 4);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(218, 28);
            cboLoaiSanPham.TabIndex = 17;
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(187, 96);
            txtTenSanPham.Margin = new Padding(3, 4, 3, 4);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(218, 27);
            txtTenSanPham.TabIndex = 15;
            // 
            // txtMaSanPham
            // 
            txtMaSanPham.Location = new Point(187, 29);
            txtMaSanPham.Margin = new Padding(3, 4, 3, 4);
            txtMaSanPham.Name = "txtMaSanPham";
            txtMaSanPham.Size = new Size(218, 27);
            txtMaSanPham.TabIndex = 16;
            // 
            // btnLuu
            // 
            btnLuu.Enabled = false;
            btnLuu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLuu.ForeColor = Color.Green;
            btnLuu.Location = new Point(349, 269);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(92, 31);
            btnLuu.TabIndex = 12;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnLamMoi.ForeColor = SystemColors.ActiveCaption;
            btnLamMoi.Location = new Point(470, 269);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(92, 31);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSua.Location = new Point(214, 269);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(92, 31);
            btnSua.TabIndex = 12;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(590, 269);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(92, 31);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnThem.ForeColor = Color.Blue;
            btnThem.Location = new Point(82, 269);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(92, 31);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(56, 100);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 6;
            label6.Text = "Tên sản phẩm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(514, 100);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 7;
            label5.Text = "Giá bán:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(514, 33);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 8;
            label4.Text = "Giá nhập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(514, 171);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 9;
            label3.Text = "Số lượng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 171);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 10;
            label2.Text = "Loại sản phẩm:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 33);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 11;
            label1.Text = "Mã sản phẩm:";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvSanPham);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 325);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1031, 346);
            panel2.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(56, 222);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 23;
            label7.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(187, 219);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(534, 27);
            txtTimKiem.TabIndex = 24;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 671);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmSanPham";
            Text = "Quản lý Sản phẩm";
            Load += frmSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhSP).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvSanPham;
        private Panel panel1;
        private NumericUpDown numSoLuong;
        private NumericUpDown numGiaBan;
        private NumericUpDown numGiaNhap;
        private ComboBox cboLoaiSanPham;
        private TextBox txtTenSanPham;
        private TextBox txtMaSanPham;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Button btnLuu;
        private Button btnLamMoi;
        private Button btnChonAnh;
        private PictureBox picAnhSP;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn DonGiaNhap;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewImageColumn colAnhSP;
        private DataGridViewImageColumn colHinhAnh;
        private TextBox txtTimKiem;
        private Label label7;
    }
}