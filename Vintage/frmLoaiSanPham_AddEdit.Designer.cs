namespace Vintage
{
    partial class frmLoaiSanPham_AddEdit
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
            btnLuu = new Button();
            btnHuyBo = new Button();
            labelHeader = new Label();
            txtTenLoai = new TextBox();
            label1 = new Label();
            txtMoTa = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(128, 64, 0);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(421, 138);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(121, 29);
            btnLuu.TabIndex = 35;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.ForeColor = Color.Black;
            btnHuyBo.Location = new Point(294, 138);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(121, 27);
            btnHuyBo.TabIndex = 36;
            btnHuyBo.Text = "Huỷ bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.FromArgb(128, 64, 0);
            labelHeader.Location = new Point(24, 27);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(184, 25);
            labelHeader.TabIndex = 34;
            labelHeader.Text = "Thêm loại sản phẩm";
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(192, 61);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(350, 23);
            txtTenLoai.TabIndex = 38;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(28, 61);
            label1.Name = "label1";
            label1.Size = new Size(158, 21);
            label1.TabIndex = 37;
            label1.Text = "Tên loại sản phẩm (*):";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(192, 90);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(350, 23);
            txtMoTa.TabIndex = 39;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(28, 90);
            label2.Name = "label2";
            label2.Size = new Size(53, 21);
            label2.TabIndex = 40;
            label2.Text = "Mô tả:";
            // 
            // frmLoaiSanPham_AddEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(584, 311);
            Controls.Add(label2);
            Controls.Add(txtMoTa);
            Controls.Add(txtTenLoai);
            Controls.Add(label1);
            Controls.Add(btnLuu);
            Controls.Add(btnHuyBo);
            Controls.Add(labelHeader);
            Name = "frmLoaiSanPham_AddEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "1980s - Thời trang Vintage";
            Load += frmLoaiSanPham_AddEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLuu;
        private Button btnHuyBo;
        private Label labelHeader;
        private TextBox txtTenLoai;
        private Label label1;
        private TextBox txtMoTa;
        private Label label2;
    }
}