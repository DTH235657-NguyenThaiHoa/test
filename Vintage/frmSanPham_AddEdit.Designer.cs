namespace Vintage
{
    partial class frmSanPham_AddEdit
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
            labelHeader = new Label();
            btnLuu = new Button();
            btnHuyBo = new Button();
            numDonGia = new NumericUpDown();
            cboLoaiSanPham = new ComboBox();
            cboHangSanXuat = new ComboBox();
            txtTenSanPham = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            SuspendLayout();
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.FromArgb(128, 64, 0);
            labelHeader.Location = new Point(24, 27);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(148, 25);
            labelHeader.TabIndex = 41;
            labelHeader.Text = "Thêm sản phẩm";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(128, 64, 0);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(421, 245);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(121, 29);
            btnLuu.TabIndex = 39;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.White;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.ForeColor = Color.Black;
            btnHuyBo.Location = new Point(294, 246);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(121, 27);
            btnHuyBo.TabIndex = 40;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(190, 179);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(179, 23);
            numDonGia.TabIndex = 51;
            numDonGia.ThousandsSeparator = true;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(190, 63);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(352, 23);
            cboLoaiSanPham.TabIndex = 49;
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Location = new Point(190, 95);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(352, 23);
            cboHangSanXuat.TabIndex = 48;
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(190, 141);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(352, 23);
            txtTenSanPham.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(28, 94);
            label6.Name = "label6";
            label6.Size = new Size(132, 21);
            label6.TabIndex = 46;
            label6.Text = "Hãng sản xuất (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(28, 179);
            label5.Name = "label5";
            label5.Size = new Size(89, 21);
            label5.TabIndex = 45;
            label5.Text = "Đơn giá (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(28, 141);
            label2.Name = "label2";
            label2.Size = new Size(129, 21);
            label2.TabIndex = 43;
            label2.Text = "Tên sản phẩm (*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(28, 61);
            label1.Name = "label1";
            label1.Size = new Size(98, 21);
            label1.TabIndex = 42;
            label1.Text = "Phân loại (*):";
            // 
            // frmSanPham_AddEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(584, 461);
            Controls.Add(numDonGia);
            Controls.Add(cboLoaiSanPham);
            Controls.Add(cboHangSanXuat);
            Controls.Add(txtTenSanPham);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelHeader);
            Controls.Add(btnLuu);
            Controls.Add(btnHuyBo);
            Name = "frmSanPham_AddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Thời trang Vintage";
            Load += frmSanPham_AddEdit_Load;
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeader;
        private Button btnLuu;
        private Button btnHuyBo;
        private NumericUpDown numDonGia;
        private ComboBox cboLoaiSanPham;
        private ComboBox cboHangSanXuat;
        private TextBox txtTenSanPham;
        private Label label6;
        private Label label5;
        private Label label2;
        private Label label1;
    }
}