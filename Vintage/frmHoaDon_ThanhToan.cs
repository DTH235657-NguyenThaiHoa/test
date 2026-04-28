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
    public partial class frmHoaDon_ThanhToan : Form
    {
        HoaDon hoaDon;
        List<DanhSachHoaDon_ChiTiet> chiTietList;
        private bool daThanhToan = false;
        public frmHoaDon_ThanhToan(HoaDon hd, List<DanhSachHoaDon_ChiTiet> list)
        {
            InitializeComponent();
            hoaDon = hd;
            chiTietList = list;
        }

        private void frmHoaDon_ThanhToan_Load(object sender, EventArgs e)
        {
            // ===== INFO =====
            labelMaHD.Text = hoaDon.ID.ToString();
            labelTenKhachHang.Text = hoaDon.KhachHang.TenKhachHang;
            labelSDTKH.Text = hoaDon.KhachHang.DienThoai ?? "";
            labelTenNhanVien.Text = hoaDon.NhanVien.TenNhanVien;
            labelNgayLap.Text = hoaDon.NgayLap.ToString("dd/MM/yyyy");

            labelTongTien.Text = chiTietList.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";

            // ===== GRID SETUP =====
            dataGridView.AutoGenerateColumns = false;
            dataGridView.DataSource = chiTietList;
            dataGridView.Columns["SoLuongBan"].DataPropertyName = "SoLuong";
            dataGridView.Columns["DonGiaBan"].DataPropertyName = "DonGia";
            dataGridView.Columns["ThanhTien"].DataPropertyName = "ThanhTien";
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.Columns["ID"].Visible = false;
            dataGridView.Columns["TenSanPham"].FillWeight = 120;
            dataGridView.Columns["DonGiaBan"].FillWeight = 100;
            dataGridView.Columns["SoLuongBan"].FillWeight = 100;
            dataGridView.Columns["ThanhTien"].FillWeight = 120;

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

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            var db = new QLVintageDContext();
            var hdDB = db.HoaDon.Find(hoaDon.ID);

            if (hdDB != null)
            {
                var chiTietDB = db.HoaDon_ChiTiet
                    .Where(x => x.HoaDonID == hoaDon.ID)
                    .ToList();

                foreach (var item in chiTietDB)
                {
                    var sp = db.SanPham.Find(item.SanPhamID);
                    if (sp != null)
                    {
                        sp.SoLuong -= item.SoLuong; // ✔️ chỉ trừ ở đây
                    }
                }

                hdDB.TrangThai = 1; // đã thanh toán
                db.SaveChanges();
            }

            daThanhToan = true;
            MessageBox.Show("Thanh toán thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (!daThanhToan)
            {
                var db = new QLVintageDContext();
                var hdDB = db.HoaDon.Find(hoaDon.ID);

                if (hdDB != null)
                {
                    hdDB.TrangThai = 0; // huỷ
                    db.SaveChanges();
                }
                this.DialogResult = DialogResult.Cancel;
            }
        }
    }
}
