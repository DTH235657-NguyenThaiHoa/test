using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vintage.Data;

namespace Vintage
{
    public partial class frmPhieuNhap_XacNhan : Form
    {
        PhieuNhap phieuNhap;
        List<DanhSachPhieuNhap_ChiTiet> chiTietList;
        private bool daXacNhan = false;
        public frmPhieuNhap_XacNhan(PhieuNhap pn, List<DanhSachPhieuNhap_ChiTiet> list)
        {
            InitializeComponent();
            phieuNhap = pn;
            chiTietList = list;
        }

        private void frmPhieuNhap_XacNhan_Load(object sender, EventArgs e)
        {
            // ===== INFO =====
            labelMaPN.Text = phieuNhap.ID.ToString();
            labelTenNhanVien.Text = phieuNhap.NhanVien.TenNhanVien;
            labelTenHangSanXuat.Text = phieuNhap.HangSanXuat.TenHangSanXuat;
            labelEmail.Text = phieuNhap.HangSanXuat.Email;
            labelNgayNhap.Text = phieuNhap.NgayNhap.ToString("dd/MM/yyyy");

            // ===== GRID =====
            dataGridView.AutoGenerateColumns = false;
            dataGridView.DataSource = chiTietList;

            dataGridView.Columns["SoLuong"].DataPropertyName = "SoLuong";
            dataGridView.Columns["TenSanPham"].DataPropertyName = "TenSanPham";

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView.Columns["ID"].Visible = false;
            dataGridView.Columns["TenSanPham"].FillWeight = 150;
            dataGridView.Columns["SoLuong"].FillWeight = 80;

            // style giống hóa đơn
            dataGridView.RowHeadersVisible = false;
            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 170, 140);
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dataGridView.BorderStyle = BorderStyle.None;

            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 25;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 94, 60);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);

            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            var db = new QLVintageDContext();
            var pnDB = db.PhieuNhap.Find(phieuNhap.ID);

            if (pnDB != null)
            {
                var chiTietDB = db.PhieuNhap_ChiTiet
                    .Where(x => x.PhieuNhapID == phieuNhap.ID)
                    .ToList();

                foreach (var item in chiTietDB)
                {
                    var sp = db.SanPham.Find(item.SanPhamID);
                    if (sp != null)
                    {
                        sp.SoLuong += item.SoLuong;
                    }
                }

                pnDB.TrangThai = 1;
                db.SaveChanges();
            }

            daXacNhan = true;
            MessageBox.Show("Nhập hàng thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (!daXacNhan)
            {
                var db = new QLVintageDContext();
                var pnDB = db.PhieuNhap.Find(phieuNhap.ID);

                if (pnDB != null)
                {
                    pnDB.TrangThai = 0; // huỷ
                    db.SaveChanges();
                }

                this.DialogResult = DialogResult.Cancel;
            }
        }
    }
}
