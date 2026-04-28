using DocumentFormat.OpenXml.InkML;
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
    public partial class frmNhanVien_AddEdit : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        NhanVien nhanVien;
        bool isEdit = false;
        public frmNhanVien_AddEdit()
        {
            InitializeComponent();
        }
        public frmNhanVien_AddEdit(NhanVien nv) : this()
        {
            nhanVien = nv;
            isEdit = true;

            txtHoVaTen.Text = nv.TenNhanVien;
            txtDienThoai.Text = nv.DienThoai;
            txtDiaChi.Text = nv.DiaChi;
            txtTenDangNhap.Text = nv.TenDangNhap;

            cboQuyenHan.Items.Clear();
            cboQuyenHan.Items.Add("Nhân viên bán hàng");
            cboQuyenHan.Items.Add("Nhân viên nhập hàng");
            cboQuyenHan.Items.Add("Quản lý");

            txtHoVaTen.Text = nv.TenNhanVien;
            txtDienThoai.Text = nv.DienThoai;
            txtDiaChi.Text = nv.DiaChi;
            txtTenDangNhap.Text = nv.TenDangNhap;

            nv.QuyenHan = cboQuyenHan.SelectedIndex +1;

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            labelHeader.Text = "Sửa thông tin nhân viên";
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                return;
            }

            if (string.IsNullOrWhiteSpace(cboQuyenHan.Text))
            {
                MessageBox.Show("Vui lòng chọn quyền hạn!");
                return;
            }

            if (isEdit)
            {
                var nv = context.NhanVien.Find(nhanVien.ID);
                if (nv != null)
                {
                    nv.TenNhanVien = txtHoVaTen.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.TenDangNhap = txtTenDangNhap.Text;
                    nv.QuyenHan = cboQuyenHan.SelectedIndex;

                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);
                    }
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    return;
                }

                NhanVien nv = new NhanVien()
                {
                    TenNhanVien = txtHoVaTen.Text,
                    DienThoai = txtDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    TenDangNhap = txtTenDangNhap.Text,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text),
                    QuyenHan = cboQuyenHan.SelectedIndex
                };

                context.NhanVien.Add(nv);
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

        private void frmNhanVien_AddEdit_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            cboQuyenHan.Items.Clear();
            cboQuyenHan.Items.Add("Nhân viên bán hàng");
            cboQuyenHan.Items.Add("Nhân viên nhập hàng");
            cboQuyenHan.Items.Add("Quản lý");
        }
    }
}
