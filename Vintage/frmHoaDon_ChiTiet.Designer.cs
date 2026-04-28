namespace Vintage
{
    partial class frmHoaDon_ChiTiet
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
            groupBox2 = new GroupBox();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            numDonGiaBan = new NumericUpDown();
            numSoLuongBan = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cboSanPham = new ComboBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            cboKhachHang = new ComboBox();
            cboNhanVien = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            LabelMaHD = new Label();
            label2 = new Label();
            btnThoat = new Button();
            btnInHoaDon = new Button();
            btnLuuHoaDon = new Button();
            labelLapHoaDon = new Label();
            labelTongTien = new Label();
            label9 = new Label();
            panel1 = new Panel();
            btnThongKe = new Button();
            btnNhapHang = new Button();
            btnHoaDon = new Button();
            btnNhanVien = new Button();
            btnKhachHang = new Button();
            btnSanPham = new Button();
            label7 = new Label();
            pictureBox2 = new PictureBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhanBan);
            groupBox2.Controls.Add(numDonGiaBan);
            groupBox2.Controls.Add(numSoLuongBan);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.ForeColor = Color.FromArgb(128, 64, 0);
            groupBox2.Location = new Point(307, 143);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(659, 93);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hoá đơn";
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(553, 49);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(87, 27);
            btnXoa.TabIndex = 14;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.FlatStyle = FlatStyle.Flat;
            btnXacNhanBan.ForeColor = Color.FromArgb(128, 64, 0);
            btnXacNhanBan.Location = new Point(408, 49);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(139, 27);
            btnXacNhanBan.TabIndex = 15;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(282, 53);
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(109, 23);
            numDonGiaBan.TabIndex = 18;
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(180, 53);
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(96, 23);
            numSoLuongBan.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(282, 35);
            label6.Name = "label6";
            label6.Size = new Size(90, 15);
            label6.TabIndex = 16;
            label6.Text = "Đơn giá bán (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(180, 35);
            label5.Name = "label5";
            label5.Size = new Size(96, 15);
            label5.TabIndex = 15;
            label5.Text = "Số lượng bán (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(13, 34);
            label4.Name = "label4";
            label4.Size = new Size(79, 15);
            label4.TabIndex = 14;
            label4.Text = "Sản phẩm (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(13, 52);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(161, 23);
            cboSanPham.TabIndex = 14;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dataGridView.Location = new Point(307, 253);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(659, 204);
            dataGridView.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 30F;
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.FillWeight = 120F;
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.Name = "TenSanPham";
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.Name = "DonGiaBan";
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            SoLuongBan.FillWeight = 80F;
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.Name = "SoLuongBan";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.Name = "ThanhTien";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.FromArgb(128, 64, 0);
            groupBox1.Location = new Point(307, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(659, 64);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hoá đơn";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(440, 22);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(183, 23);
            cboKhachHang.TabIndex = 13;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(131, 22);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(183, 23);
            cboNhanVien.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(345, 25);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 9;
            label3.Text = "Khách hàng (*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(26, 26);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập (*):";
            // 
            // LabelMaHD
            // 
            LabelMaHD.AutoSize = true;
            LabelMaHD.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelMaHD.ForeColor = Color.Black;
            LabelMaHD.Location = new Point(842, 34);
            LabelMaHD.Name = "LabelMaHD";
            LabelMaHD.Size = new Size(65, 25);
            LabelMaHD.TabIndex = 15;
            LabelMaHD.Text = "MaHD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(758, 42);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 14;
            label2.Text = "Mã Hoá Đơn:";
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Location = new Point(307, 522);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(124, 27);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "← Trở về";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.FlatStyle = FlatStyle.Flat;
            btnInHoaDon.ForeColor = Color.FromArgb(128, 64, 0);
            btnInHoaDon.Location = new Point(842, 511);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(124, 27);
            btnInHoaDon.TabIndex = 6;
            btnInHoaDon.Text = "In hóa đơn… ";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.BackColor = Color.White;
            btnLuuHoaDon.FlatStyle = FlatStyle.Flat;
            btnLuuHoaDon.Font = new Font("Segoe UI", 9F);
            btnLuuHoaDon.ForeColor = Color.FromArgb(128, 64, 0);
            btnLuuHoaDon.Location = new Point(654, 511);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(182, 28);
            btnLuuHoaDon.TabIndex = 5;
            btnLuuHoaDon.Text = "Lưu hóa đơn và Thanh toán";
            btnLuuHoaDon.UseVisualStyleBackColor = false;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // labelLapHoaDon
            // 
            labelLapHoaDon.AutoSize = true;
            labelLapHoaDon.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLapHoaDon.ForeColor = Color.FromArgb(128, 64, 0);
            labelLapHoaDon.Location = new Point(307, 18);
            labelLapHoaDon.Name = "labelLapHoaDon";
            labelLapHoaDon.Size = new Size(236, 45);
            labelLapHoaDon.TabIndex = 21;
            labelLapHoaDon.Text = "LẬP HOÁ ĐƠN";
            // 
            // labelTongTien
            // 
            labelTongTien.AutoSize = true;
            labelTongTien.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTongTien.ForeColor = Color.Black;
            labelTongTien.Location = new Point(839, 476);
            labelTongTien.Name = "labelTongTien";
            labelTongTien.Size = new Size(24, 25);
            labelTongTien.TabIndex = 23;
            labelTongTien.Text = "...";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(752, 479);
            label9.Name = "label9";
            label9.Size = new Size(84, 21);
            label9.TabIndex = 22;
            label9.Text = "Tổng tiền:";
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
            panel1.TabIndex = 35;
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
            btnNhapHang.Font = new Font("Segoe UI", 12F);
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
            btnHoaDon.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnHoaDon.ForeColor = Color.FromArgb(128, 64, 0);
            btnHoaDon.Location = new Point(31, 385);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(215, 43);
            btnHoaDon.TabIndex = 26;
            btnHoaDon.Text = "\U0001f9fe Hoá đơn (Chi tiết)";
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
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(984, 561);
            Controls.Add(panel1);
            Controls.Add(labelTongTien);
            Controls.Add(label9);
            Controls.Add(LabelMaHD);
            Controls.Add(label2);
            Controls.Add(labelLapHoaDon);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(btnThoat);
            Controls.Add(btnInHoaDon);
            Controls.Add(dataGridView);
            Name = "frmHoaDon_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hoá đơn Chi tiết";
            Load += frmHoaDon_ChiTiet_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox2;
        private Label label4;
        private ComboBox cboSanPham;
        private DataGridView dataGridView;
        private GroupBox groupBox1;
        private ComboBox cboKhachHang;
        private ComboBox cboNhanVien;
        private Label label3;
        private Button btnThoat;
        private Button btnInHoaDon;
        private Button btnLuuHoaDon;
        private Label label1;
        private Button btnXoa;
        private Button btnXacNhanBan;
        private NumericUpDown numDonGiaBan;
        private NumericUpDown numSoLuongBan;
        private Label label6;
        private Label label5;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
        private Label LabelMaHD;
        private Label label2;
        private Label labelLapHoaDon;
        private Label labelTongTien;
        private Label label9;
        private Panel panel1;
        private Button btnThongKe;
        private Button btnNhapHang;
        private Button btnHoaDon;
        private Button btnNhanVien;
        private Button btnKhachHang;
        private Button btnSanPham;
        private Label label7;
        private PictureBox pictureBox2;
    }
}