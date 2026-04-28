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
    public partial class frmHangSanXuat_AddEdit : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        HangSanXuat hang;
        bool isEdit = false;
        public frmHangSanXuat_AddEdit()
        {
            InitializeComponent();
        }
        public frmHangSanXuat_AddEdit(HangSanXuat h) : this()
        {
            hang = h;
            isEdit = true;

            txtTenHangSanXuat.Text = h.TenHangSanXuat;
            txtEmail.Text = h.Email;
            txtDiaChi.Text = h.DiaChi;

            labelHeader.Text = "Sửa hãng sản xuất";
        }

        private void frmHangSanXuat_AddEdit_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHangSanXuat.Text))
            {
                MessageBox.Show("Vui lòng nhập tên!");
                return;
            }

            if (isEdit)
            {
                var h = context.HangSanXuat.Find(hang.ID);
                if (h != null)
                {
                    h.TenHangSanXuat = txtTenHangSanXuat.Text;
                    h.Email = txtEmail.Text;
                    h.DiaChi = txtDiaChi.Text;
                }
            }
            else
            {
                HangSanXuat h = new HangSanXuat()
                {
                    TenHangSanXuat = txtTenHangSanXuat.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text
                };

                context.HangSanXuat.Add(h);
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
    }
}
