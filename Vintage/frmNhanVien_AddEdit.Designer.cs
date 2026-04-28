namespace Vintage
{
    partial class frmNhanVien_AddEdit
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
            cboQuyenHan = new ComboBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtHoVaTen = new TextBox();
            label1 = new Label();
            btnLuu = new Button();
            btnHuyBo = new Button();
            labelHeader = new Label();
            SuspendLayout();
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboQuyenHan.Location = new Point(169, 221);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(373, 23);
            cboQuyenHan.TabIndex = 35;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(169, 192);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(373, 23);
            txtMatKhau.TabIndex = 34;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(169, 163);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(373, 23);
            txtTenDangNhap.TabIndex = 32;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(28, 219);
            label6.Name = "label6";
            label6.Size = new Size(90, 21);
            label6.TabIndex = 31;
            label6.Text = "Chức vụ (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(28, 190);
            label5.Name = "label5";
            label5.Size = new Size(99, 21);
            label5.TabIndex = 30;
            label5.Text = "Mật khẩu (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(28, 161);
            label4.Name = "label4";
            label4.Size = new Size(135, 21);
            label4.TabIndex = 29;
            label4.Text = "Tên đăng nhập (*):";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(169, 117);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(373, 23);
            txtDiaChi.TabIndex = 28;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(169, 88);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(373, 23);
            txtDienThoai.TabIndex = 27;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(28, 90);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 26;
            label3.Text = "Điện thoại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(28, 119);
            label2.Name = "label2";
            label2.Size = new Size(60, 21);
            label2.TabIndex = 25;
            label2.Text = "Địa chỉ:";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(169, 61);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(373, 23);
            txtHoVaTen.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(28, 61);
            label1.Name = "label1";
            label1.Size = new Size(100, 21);
            label1.TabIndex = 21;
            label1.Text = "Họ và tên (*):";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(128, 64, 0);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(421, 267);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(121, 29);
            btnLuu.TabIndex = 36;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.White;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.ForeColor = Color.Black;
            btnHuyBo.Location = new Point(294, 268);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(121, 27);
            btnHuyBo.TabIndex = 37;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.FromArgb(128, 64, 0);
            labelHeader.Location = new Point(24, 27);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(149, 25);
            labelHeader.TabIndex = 38;
            labelHeader.Text = "Thêm nhân viên";
            // 
            // frmNhanVien_AddEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(584, 461);
            Controls.Add(labelHeader);
            Controls.Add(btnLuu);
            Controls.Add(btnHuyBo);
            Controls.Add(cboQuyenHan);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtDiaChi);
            Controls.Add(txtDienThoai);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtHoVaTen);
            Controls.Add(label1);
            Name = "frmNhanVien_AddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Thời trang Vintage";
            Load += frmNhanVien_AddEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboQuyenHan;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label3;
        private Label label2;
        private TextBox txtHoVaTen;
        private Label label1;
        private Button btnLuu;
        private Button btnHuyBo;
        private Label labelHeader;
    }
}