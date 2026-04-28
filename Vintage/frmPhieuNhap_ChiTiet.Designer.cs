namespace Vintage
{
    partial class frmPhieuNhap_ChiTiet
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
            cboHangSanXuat = new ComboBox();
            LabelMaPN = new Label();
            label2 = new Label();
            btnLuu = new Button();
            btnThoat = new Button();
            btnInHoaDon = new Button();
            labelLapHoaDon = new Label();
            cboNhanVien = new ComboBox();
            groupBox2 = new GroupBox();
            btnXoa = new Button();
            btnXacNhan = new Button();
            numSoLuong = new NumericUpDown();
            label5 = new Label();
            label4 = new Label();
            cboSanPham = new ComboBox();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label1 = new Label();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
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
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Location = new Point(438, 22);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(183, 23);
            cboHangSanXuat.TabIndex = 13;
            cboHangSanXuat.SelectionChangeCommitted += cboHangSanXuat_SelectionChangeCommitted;
            // 
            // LabelMaPN
            // 
            LabelMaPN.AutoSize = true;
            LabelMaPN.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelMaPN.ForeColor = Color.Black;
            LabelMaPN.Location = new Point(862, 34);
            LabelMaPN.Name = "LabelMaPN";
            LabelMaPN.Size = new Size(64, 25);
            LabelMaPN.TabIndex = 31;
            LabelMaPN.Text = "MaPN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(796, 42);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 30;
            label2.Text = "Mã Phiếu:";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F);
            btnLuu.ForeColor = Color.FromArgb(128, 64, 0);
            btnLuu.Location = new Point(654, 511);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(182, 28);
            btnLuu.TabIndex = 25;
            btnLuu.Text = "Lưu phiếu nhập";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuuHoaDon_Click;
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Location = new Point(307, 522);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(124, 27);
            btnThoat.TabIndex = 28;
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
            btnInHoaDon.TabIndex = 26;
            btnInHoaDon.Text = "In phiếu nhập… ";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // labelLapHoaDon
            // 
            labelLapHoaDon.AutoSize = true;
            labelLapHoaDon.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLapHoaDon.ForeColor = Color.FromArgb(128, 64, 0);
            labelLapHoaDon.Location = new Point(307, 18);
            labelLapHoaDon.Name = "labelLapHoaDon";
            labelLapHoaDon.Size = new Size(275, 45);
            labelLapHoaDon.TabIndex = 33;
            labelLapHoaDon.Text = "LẬP PHIẾU NHẬP";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(129, 22);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(183, 23);
            cboNhanVien.TabIndex = 12;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhan);
            groupBox2.Controls.Add(numSoLuong);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.ForeColor = Color.FromArgb(128, 64, 0);
            groupBox2.Location = new Point(307, 143);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(659, 93);
            groupBox2.TabIndex = 29;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết phiếu nhập";
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(551, 49);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(87, 27);
            btnXoa.TabIndex = 14;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.ForeColor = Color.FromArgb(128, 64, 0);
            btnXacNhan.Location = new Point(406, 49);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(139, 27);
            btnXacNhan.TabIndex = 15;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(228, 53);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(156, 23);
            numSoLuong.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(228, 35);
            label5.Name = "label5";
            label5.Size = new Size(103, 15);
            label5.TabIndex = 15;
            label5.Text = "Số lượng nhập (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(11, 34);
            label4.Name = "label4";
            label4.Size = new Size(79, 15);
            label4.TabIndex = 14;
            label4.Text = "Sản phẩm (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(11, 52);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(200, 23);
            cboSanPham.TabIndex = 14;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboHangSanXuat);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.FromArgb(128, 64, 0);
            groupBox1.Location = new Point(307, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(659, 64);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phiếu nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(337, 25);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 9;
            label3.Text = "Nhà cung cấp (*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(24, 26);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập (*):";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenSanPham, SoLuong });
            dataGridView.Location = new Point(307, 253);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(659, 204);
            dataGridView.TabIndex = 24;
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
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.FillWeight = 80F;
            SoLuong.HeaderText = "Số lượng bán";
            SoLuong.Name = "SoLuong";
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
            panel1.TabIndex = 34;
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
            btnNhapHang.Text = "📦 Phiếu nhập (Chi tiết)";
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
            // frmPhieuNhap_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(984, 561);
            Controls.Add(panel1);
            Controls.Add(LabelMaPN);
            Controls.Add(label2);
            Controls.Add(btnLuu);
            Controls.Add(btnThoat);
            Controls.Add(btnInHoaDon);
            Controls.Add(labelLapHoaDon);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView);
            Name = "frmPhieuNhap_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Chi tiết phiếu nhập";
            Load += frmPhieuNhap_ChiTiet_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboHangSanXuat;
        private Label LabelMaPN;
        private Label label2;
        private Button btnLuu;
        private Button btnThoat;
        private Button btnInHoaDon;
        private Label labelLapHoaDon;
        private ComboBox cboNhanVien;
        private GroupBox groupBox2;
        private Button btnXoa;
        private Button btnXacNhan;
        private NumericUpDown numSoLuong;
        private Label label5;
        private Label label4;
        private ComboBox cboSanPham;
        private GroupBox groupBox1;
        private Label label3;
        private Label label1;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoLuong;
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