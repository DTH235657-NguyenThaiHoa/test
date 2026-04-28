namespace Vintage
{
    partial class frmKhachHang_AddEdit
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
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtHoVaTen = new TextBox();
            label1 = new Label();
            labelHeader = new Label();
            btnLuu = new Button();
            btnHuyBo = new Button();
            SuspendLayout();
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(169, 119);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(373, 23);
            txtDiaChi.TabIndex = 24;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(169, 90);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(373, 23);
            txtDienThoai.TabIndex = 23;
            txtDienThoai.TextChanged += txtDienThoai_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(28, 91);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 22;
            label3.Text = "Điện thoại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(28, 121);
            label2.Name = "label2";
            label2.Size = new Size(60, 21);
            label2.TabIndex = 21;
            label2.Text = "Địa chỉ:";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(169, 61);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(373, 23);
            txtHoVaTen.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(28, 61);
            label1.Name = "label1";
            label1.Size = new Size(100, 21);
            label1.TabIndex = 19;
            label1.Text = "Họ và tên (*):";
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.FromArgb(128, 64, 0);
            labelHeader.Location = new Point(24, 27);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(164, 25);
            labelHeader.TabIndex = 25;
            labelHeader.Text = "Thêm khách hàng";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(128, 64, 0);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(421, 167);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(121, 29);
            btnLuu.TabIndex = 26;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.ForeColor = Color.Black;
            btnHuyBo.Location = new Point(294, 168);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(121, 27);
            btnHuyBo.TabIndex = 27;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // frmKhachHang_AddEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(584, 311);
            Controls.Add(btnLuu);
            Controls.Add(btnHuyBo);
            Controls.Add(labelHeader);
            Controls.Add(txtDiaChi);
            Controls.Add(txtDienThoai);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtHoVaTen);
            Controls.Add(label1);
            ForeColor = Color.FromArgb(128, 64, 0);
            Name = "frmKhachHang_AddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Thời trang Vintage";
            Load += frmKhachHang_AddEdit_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label3;
        private Label label2;
        private TextBox txtHoVaTen;
        private Label label1;
        private Label labelHeader;
        private Button btnLuu;
        private Button btnHuyBo;
    }
}