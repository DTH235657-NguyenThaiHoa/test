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
    public partial class frmKhachHang_AddEdit : Form
    {

        QLVintageDContext context = new QLVintageDContext();
        KhachHang khachHang;
        bool isEdit = false;
        public frmKhachHang_AddEdit()
        {
            InitializeComponent();
        }
        public frmKhachHang_AddEdit(KhachHang kh) : this()
        {
            khachHang = kh;
            isEdit = true;

            txtHoVaTen.Text = kh.TenKhachHang;
            txtDienThoai.Text = kh.DienThoai;
            txtDiaChi.Text = kh.DiaChi;

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            labelHeader.Text = "Sửa thông tin khách hàng";
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên!");
                return;
            }

            if (isEdit)
            {
                var kh = context.KhachHang.Find(khachHang.ID);
                if (kh != null)
                {
                    kh.TenKhachHang = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.DiaChi = txtDiaChi.Text;
                }
            }
            else
            {
                KhachHang kh = new KhachHang()
                {
                    TenKhachHang = txtHoVaTen.Text,
                    DienThoai = txtDienThoai.Text,
                    DiaChi = txtDiaChi.Text
                };

                context.KhachHang.Add(kh);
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

        private void frmKhachHang_AddEdit_Load_1(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void txtDienThoai_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
