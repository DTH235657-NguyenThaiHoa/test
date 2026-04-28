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
    public partial class frmSanPham_AddEdit : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        SanPham sanPham;
        bool isEdit = false;

        public frmSanPham_AddEdit()
        {
            InitializeComponent();
            LoadComboBox();
        }
        public frmSanPham_AddEdit(SanPham sp) : this()
        {
            sanPham = sp;
            isEdit = true;

            cboLoaiSanPham.SelectedValue = sp.LoaiSanPhamID;
            cboHangSanXuat.SelectedValue = sp.HangSanXuatID;
            txtTenSanPham.Text = sp.TenSanPham;
            numDonGia.Value = sp.DonGia;

            labelHeader.Text = "Sửa sản phẩm";
        }
        private void LoadComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";

            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void frmSanPham_AddEdit_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboLoaiSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!");
                return;
            }
            if (cboHangSanXuat.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                return;
            }        
            if (numDonGia.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải > 0!");
                return;
            }

            if (isEdit)
            {
                var sp = context.SanPham.Find(sanPham.ID);
                if (sp != null)
                {
                    sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                    sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                    sp.TenSanPham = txtTenSanPham.Text;
                    sp.DonGia = Convert.ToInt32(numDonGia.Value);
                }
            }
            else
            {
                SanPham sp = new SanPham()
                {
                    LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue),
                    HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue),
                    TenSanPham = txtTenSanPham.Text,
                    DonGia = Convert.ToInt32(numDonGia.Value)
                };

                context.SanPham.Add(sp);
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
