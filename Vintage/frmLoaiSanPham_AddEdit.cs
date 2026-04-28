using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vintage.Data;

namespace Vintage
{
    public partial class frmLoaiSanPham_AddEdit : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        LoaiSanPham loaiSanPham;
        bool isEdit = false;
        public frmLoaiSanPham_AddEdit()
        {
            InitializeComponent();
        }
        public frmLoaiSanPham_AddEdit(LoaiSanPham lsp) : this()
        {
            loaiSanPham = lsp;
            isEdit = true;

            txtTenLoai.Text = lsp.TenLoai;
            txtMoTa.Text = lsp.MoTa;

            labelHeader.Text = "Sửa loại sản phẩm";
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại!");
                return;
            }

            if (isEdit)
            {
                var lsp = context.LoaiSanPham.Find(loaiSanPham.ID);
                if (lsp != null)
                {
                    lsp.TenLoai = txtTenLoai.Text;
                    lsp.MoTa = txtMoTa.Text;
                }
            }
            else
            {
                LoaiSanPham lsp = new LoaiSanPham()
                {
                    TenLoai = txtTenLoai.Text,
                    MoTa = txtMoTa.Text
                };

                context.LoaiSanPham.Add(lsp);
            }

            context.SaveChanges();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmLoaiSanPham_AddEdit_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }
    }
}
