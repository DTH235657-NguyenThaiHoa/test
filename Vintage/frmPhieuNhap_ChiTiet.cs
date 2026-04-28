using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using Vintage.Data;

namespace Vintage
{
    public partial class frmPhieuNhap_ChiTiet : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        int id;
        bool isViewOnly = false;
        string tenNhanVienDangNhap = "";
        int trangThai = 0;
        public NhanVien NhanVienDangNhap { get; set; }
        private bool laNhapHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 2;
        }
        private bool KhongPhailaAdmin()
        {
            return NhanVienDangNhap == null || NhanVienDangNhap.QuyenHan != 3;
        }
        BindingList<DanhSachPhieuNhap_ChiTiet> phieuNhapChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>();

        public frmPhieuNhap_ChiTiet(int maPhieuNhap = 0, bool viewOnly = false, string tenNV = "", int trangThai = 0)
        {
            InitializeComponent();
            id = maPhieuNhap;
            isViewOnly = viewOnly;
            tenNhanVienDangNhap = tenNV;
            this.trangThai = trangThai;
        }
        public void LayNhanVien()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "TenNhanVien";
        }

        public void LayHang()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        public void LaySanPham()
        {
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";
        }
        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboNhanVien.Text) || string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
            {
                MessageBox.Show("Thiếu dữ liệu");
                return;
            }

            PhieuNhap pn;

            if (id != 0)
            {
                pn = context.PhieuNhap.Find(id);
                pn.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue);
                pn.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);

                context.PhieuNhap_ChiTiet.RemoveRange(
                    context.PhieuNhap_ChiTiet.Where(x => x.PhieuNhapID == id)
                );

                foreach (var item in phieuNhapChiTiet)
                {
                    context.PhieuNhap_ChiTiet.Add(new PhieuNhap_ChiTiet
                    {
                        PhieuNhapID = id,
                        SanPhamID = item.SanPhamID,
                        SoLuong = item.SoLuong
                    });
                }
            }
            else
            {
                pn = new PhieuNhap
                {
                    NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue),
                    HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue),
                    NgayNhap = DateTime.Now,
                    TrangThai = 0 // CHƯA NHẬP
                };

                context.PhieuNhap.Add(pn);
                context.SaveChanges();

                foreach (var item in phieuNhapChiTiet)
                {
                    context.PhieuNhap_ChiTiet.Add(new PhieuNhap_ChiTiet
                    {
                        PhieuNhapID = pn.ID,
                        SanPhamID = item.SanPhamID,
                        SoLuong = item.SoLuong
                    });
                }
            }

            context.SaveChanges();

            var pnDB = context.PhieuNhap
                .FirstOrDefault(x => x.ID == (id != 0 ? id : pn.ID));

            frmPhieuNhap_XacNhan f = new frmPhieuNhap_XacNhan(pnDB, phieuNhapChiTiet.ToList());

            if (f.ShowDialog() == DialogResult.OK)
            {
                this.Close();
            }
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0) // Thêm
            {
                // Xóa trắng các trường
                cboHangSanXuat.Text = "";
                cboNhanVien.Text = "";
                cboSanPham.Text = "";
                numSoLuong.Value = 1;
            }
            // Nút lưu và xóa chỉ sáng khi có sản phẩm
            btnLuu.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }
        private void frmPhieuNhap_ChiTiet_Load(object sender, EventArgs e)
        {
            LayNhanVien();
            LayHang();
            BatTatChucNang();
            cboSanPham.DataSource = null;

            dataGridView.AutoGenerateColumns = false;
            dataGridView.RowHeadersVisible = false;
            dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 170, 140);
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dataGridView.BorderStyle = BorderStyle.None;

            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 30;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 94, 60);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            if (id != 0)
            {
                var pn = context.PhieuNhap.Find(id);
                cboNhanVien.SelectedValue = pn.NhanVienID;
                cboHangSanXuat.SelectedValue = pn.HangSanXuatID;

                var ct = context.PhieuNhap_ChiTiet
                    .Where(x => x.PhieuNhapID == id)
                    .Select(x => new DanhSachPhieuNhap_ChiTiet
                    {
                        ID = x.ID,
                        PhieuNhapID = x.PhieuNhapID,
                        SanPhamID = x.SanPhamID,
                        TenSanPham = x.SanPham.TenSanPham,
                        SoLuong = x.SoLuong
                    }).ToList();

                phieuNhapChiTiet = new BindingList<DanhSachPhieuNhap_ChiTiet>(ct);
            }

            dataGridView.DataSource = phieuNhapChiTiet;

            if (id == 0 && !string.IsNullOrEmpty(tenNhanVienDangNhap))
            {
                cboNhanVien.Text = tenNhanVienDangNhap;
            }

            if (isViewOnly)
            {
                cboNhanVien.Enabled = false;
                cboHangSanXuat.Enabled = false;
                cboSanPham.Enabled = false;
                numSoLuong.Enabled = false;

                btnXacNhan.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = false;
                btnInHoaDon.Enabled = true;

                btnLuu.Text = trangThai == 1 ? "Đã nhập" : "Đã huỷ";
            }
            if (id != 0)
            {
                LabelMaPN.Text = "Phiếu " + id.ToString();
                labelLapHoaDon.Text = "Xem chi tiết phiếu nhập";
            }
            else
            {
                LabelMaPN.Text = "...";
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất phiếu nhập ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "PhieuNhap_" + id + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("PhieuNhap");

                        int row = 1;

                        // ===== HEADER =====
                        ws.Cell(row, 1).Value = "Thời trang Vintage";
                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row, 1).Style.Font.FontSize = 16;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        row++;

                        ws.Cell(row, 1).Value = "PHIẾU NHẬP HÀNG";
                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row, 1).Style.Font.Bold = true;
                        ws.Cell(row, 1).Style.Font.FontSize = 18;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row += 2;

                        // ===== INFO =====
                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row++, 1).Value = "Mã PN: " + id;

                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row++, 1).Value = "Nhân viên: " + cboNhanVien.Text;

                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row++, 1).Value = "Hãng SX: " + cboHangSanXuat.Text;

                        ws.Range(row, 1, row, 3).Merge();
                        ws.Cell(row++, 1).Value = "Ngày nhập: " + DateTime.Now.ToString("dd/MM/yyyy");

                        row++;

                        // ===== TABLE HEADER =====
                        ws.Cell(row, 1).Value = "Sản phẩm";
                        ws.Cell(row, 2).Value = "Số lượng";

                        ws.Range(row, 1, row, 2).Style.Font.Bold = true;
                        ws.Range(row, 1, row, 2).Style.Fill.BackgroundColor = XLColor.LightGray;
                        ws.Range(row, 1, row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row++;

                        // ===== DATA =====
                        foreach (var item in phieuNhapChiTiet) // BindingList giống hóa đơn
                        {
                            ws.Cell(row, 1).Value = item.TenSanPham;
                            ws.Cell(row, 2).Value = item.SoLuong;
                            row++;
                        }

                        row++;

                        // ===== FOOTER =====
                        ws.Cell(row, 1).Value = "Đã nhập hàng";
                        ws.Range(row, 1, row, 2).Merge();
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // ===== FORMAT =====
                        var range = ws.Range(1, 1, row, 2);

                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        range.Style.Border.InsideBorder = XLBorderStyleValues.Dotted;

                        range.Style.Font.FontName = "Arial";
                        range.Style.Font.FontSize = 11;

                        ws.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất phiếu nhập thành công!", "OK");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            FrmPhieuNhap f = new FrmPhieuNhap();
            f.NhanVienDangNhap = NhanVienDangNhap;
            this.Close();
            f.Show();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboSanPham.Text))
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            if (numSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải > 0");
                return;
            }

            int maSP = Convert.ToInt32(cboSanPham.SelectedValue);

            var exist = phieuNhapChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (exist != null)
            {
                exist.SoLuong += (int)numSoLuong.Value;
                dataGridView.Refresh();
            }
            else
            {
                phieuNhapChiTiet.Add(new DanhSachPhieuNhap_ChiTiet
                {
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuong = (int)numSoLuong.Value
                });
            }
            BatTatChucNang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is DanhSachPhieuNhap_ChiTiet item)
            {
                phieuNhapChiTiet.Remove(item);
            }
        }
        private void cboHangSanXuat_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboHangSanXuat.SelectedValue == null) return;

            int maHang = Convert.ToInt32(cboHangSanXuat.SelectedValue);

            var sanPhamTheoHang = context.SanPham
                .Where(x => x.HangSanXuatID == maHang)
                .ToList();

            cboSanPham.DataSource = sanPhamTheoHang;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "ID";
            cboSanPham.Enabled = true;
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHangSanXuat.SelectedValue == null)
            {
                MessageBox.Show("Chọn hãng trước");
                return;
            }
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            frmSanPham f = new frmSanPham();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnNhapHang_Click(object sender, EventArgs e){}
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (KhongPhailaAdmin())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmNhanVien f = new frmNhanVien();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            if (laNhapHang())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmHoaDon f = new frmHoaDon();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (KhongPhailaAdmin())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmThongKe f = new frmThongKe();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
    }
}
