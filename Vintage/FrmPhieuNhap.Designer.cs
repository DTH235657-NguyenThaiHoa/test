namespace Vintage
{
    partial class FrmPhieuNhap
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
            btnThoat = new Button();
            label2 = new Label();
            dataGridView = new DataGridView();
            HoVaTenNhanVien = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            NgayNhap = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            TrangThaiText = new DataGridViewTextBoxColumn();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnInPhieuNhap = new Button();
            btnLapPhieuNhap = new Button();
            panel1 = new Panel();
            btnThongKe = new Button();
            btnNhapHang = new Button();
            btnHoaDon = new Button();
            btnNhanVien = new Button();
            btnKhachHang = new Button();
            btnSanPham = new Button();
            label7 = new Label();
            pictureBox2 = new PictureBox();
            cboLoc = new ComboBox();
            txtTimKiem = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Location = new Point(313, 516);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(103, 27);
            btnThoat.TabIndex = 30;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(128, 64, 0);
            label2.Location = new Point(313, 23);
            label2.Name = "label2";
            label2.Size = new Size(210, 45);
            label2.TabIndex = 28;
            label2.Text = "NHẬP HÀNG";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { HoVaTenNhanVien, TenHangSanXuat, NgayNhap, XemChiTiet, TrangThaiText });
            dataGridView.Location = new Point(313, 178);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(659, 321);
            dataGridView.TabIndex = 23;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            dataGridView.CellFormatting += dataGridView_CellFormatting;
            // 
            // HoVaTenNhanVien
            // 
            HoVaTenNhanVien.DataPropertyName = "HoVaTenNhanVien";
            HoVaTenNhanVien.HeaderText = "Nhân viên";
            HoVaTenNhanVien.Name = "HoVaTenNhanVien";
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            TenHangSanXuat.HeaderText = "Nhà cung cấp";
            TenHangSanXuat.Name = "TenHangSanXuat";
            // 
            // NgayNhap
            // 
            NgayNhap.DataPropertyName = "NgayNhap";
            NgayNhap.HeaderText = "Ngày nhập";
            NgayNhap.Name = "NgayNhap";
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.Name = "XemChiTiet";
            // 
            // TrangThaiText
            // 
            TrangThaiText.DataPropertyName = "TrangThaiText";
            TrangThaiText.HeaderText = "Trạng thái";
            TrangThaiText.Name = "TrangThaiText";
            // 
            // btnXuat
            // 
            btnXuat.FlatStyle = FlatStyle.Flat;
            btnXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuat.ForeColor = Color.Green;
            btnXuat.Location = new Point(844, 516);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(128, 27);
            btnXuat.TabIndex = 27;
            btnXuat.Text = "Xuất Excel…";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.ForeColor = Color.FromArgb(128, 64, 0);
            btnTimKiem.Location = new Point(853, 137);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(119, 24);
            btnTimKiem.TabIndex = 26;
            btnTimKiem.Text = "Tìm kiếm…";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnInPhieuNhap
            // 
            btnInPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnInPhieuNhap.ForeColor = Color.FromArgb(128, 64, 0);
            btnInPhieuNhap.Location = new Point(481, 92);
            btnInPhieuNhap.Name = "btnInPhieuNhap";
            btnInPhieuNhap.Size = new Size(134, 27);
            btnInPhieuNhap.TabIndex = 25;
            btnInPhieuNhap.Text = "In phiếu nhập...";
            btnInPhieuNhap.UseVisualStyleBackColor = true;
            btnInPhieuNhap.Click += btnInPhieuNhap_Click;
            // 
            // btnLapPhieuNhap
            // 
            btnLapPhieuNhap.BackColor = Color.FromArgb(139, 94, 60);
            btnLapPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnLapPhieuNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLapPhieuNhap.ForeColor = Color.White;
            btnLapPhieuNhap.Location = new Point(313, 91);
            btnLapPhieuNhap.Name = "btnLapPhieuNhap";
            btnLapPhieuNhap.Size = new Size(162, 29);
            btnLapPhieuNhap.TabIndex = 24;
            btnLapPhieuNhap.Text = "Lập phiếu nhập mới…";
            btnLapPhieuNhap.UseVisualStyleBackColor = false;
            btnLapPhieuNhap.Click += btnLapPhieuNhap_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 64, 0);
            panel1.Controls.Add(btnThongKe);
            panel1.Controls.Add(btnNhapHang);
            panel1.Controls.Add(btnHoaDon);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnKhachHang);
            panel1.Controls.Add(btnSanPham);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(289, 560);
            panel1.TabIndex = 31;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.White;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 12F);
            btnThongKe.Location = new Point(31, 448);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(215, 43);
            btnThongKe.TabIndex = 28;
            btnThongKe.Text = "📊 Thống kê - Báo cáo";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.BackColor = Color.White;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnNhapHang.ForeColor = Color.FromArgb(128, 64, 0);
            btnNhapHang.Location = new Point(31, 200);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Size = new Size(215, 43);
            btnNhapHang.TabIndex = 27;
            btnNhapHang.Text = "📦 Nhập hàng";
            btnNhapHang.UseVisualStyleBackColor = false;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.Snow;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 12F);
            btnHoaDon.Location = new Point(31, 385);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(215, 43);
            btnHoaDon.TabIndex = 26;
            btnHoaDon.Text = "\U0001f9fe Hoá đơn";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.Snow;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 12F);
            btnNhanVien.Location = new Point(31, 322);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(215, 43);
            btnNhanVien.TabIndex = 25;
            btnNhanVien.Text = "\U0001f9d1‍ Nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.Snow;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI", 12F);
            btnKhachHang.Location = new Point(31, 261);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(215, 43);
            btnKhachHang.TabIndex = 24;
            btnKhachHang.Text = "\U0001f9d1‍\U0001f91d‍\U0001f9d1 Khách hàng";
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.BackColor = Color.Snow;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI", 12F);
            btnSanPham.Location = new Point(31, 137);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(215, 43);
            btnSanPham.TabIndex = 23;
            btnSanPham.Text = "👕 Sản phẩm";
            btnSanPham.UseVisualStyleBackColor = false;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.FlatStyle = FlatStyle.System;
            label7.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(37, 53);
            label7.Name = "label7";
            label7.Size = new Size(199, 30);
            label7.TabIndex = 17;
            label7.Text = "Thời trang Vintage";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.banner;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(289, 557);
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // cboLoc
            // 
            cboLoc.FormattingEnabled = true;
            cboLoc.Location = new Point(660, 137);
            cboLoc.Name = "cboLoc";
            cboLoc.Size = new Size(187, 23);
            cboLoc.TabIndex = 32;
            cboLoc.SelectedIndexChanged += cboLoc_SelectedIndexChanged;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(313, 137);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(341, 23);
            txtTimKiem.TabIndex = 33;
            // 
            // FrmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(984, 561);
            Controls.Add(txtTimKiem);
            Controls.Add(cboLoc);
            Controls.Add(panel1);
            Controls.Add(btnThoat);
            Controls.Add(label2);
            Controls.Add(dataGridView);
            Controls.Add(btnXuat);
            Controls.Add(btnTimKiem);
            Controls.Add(btnInPhieuNhap);
            Controls.Add(btnLapPhieuNhap);
            Name = "FrmPhieuNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Nhập hàng";
            Load += FrmPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnThoat;
        private Label label2;
        private DataGridView dataGridView;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnInPhieuNhap;
        private Button btnLapPhieuNhap;
        private Panel panel1;
        private Label label7;
        private PictureBox pictureBox2;
        private DataGridViewTextBoxColumn HoVaTenNhanVien;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn NgayNhap;
        private DataGridViewLinkColumn XemChiTiet;
        private DataGridViewTextBoxColumn TrangThaiText;
        private Button btnThongKe;
        private Button btnNhapHang;
        private Button btnHoaDon;
        private Button btnNhanVien;
        private Button btnKhachHang;
        private Button btnSanPham;
        private ComboBox cboLoc;
        private TextBox txtTimKiem;
    }
}