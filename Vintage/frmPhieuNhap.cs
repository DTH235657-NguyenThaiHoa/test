using ClosedXML.Excel;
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
    public partial class FrmPhieuNhap : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        int id;
        List<DanhSachPhieuNhap> pn = new List<DanhSachPhieuNhap>();
        public FrmPhieuNhap()
        {
            InitializeComponent();
        }
        public NhanVien NhanVienDangNhap { get; set; }
        private bool laNhapHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 2;
        }
        private bool KhongPhailaAdmin()
        {
            return NhanVienDangNhap == null || NhanVienDangNhap.QuyenHan != 3;
        }

        private void FrmPhieuNhap_Load(object sender, EventArgs e)
        {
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

            pn = context.PhieuNhap.Select(r => new DanhSachPhieuNhap
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.TenNhanVien,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                NgayNhap = r.NgayNhap,
                XemChiTiet = "Xem",
                TrangThai = r.TrangThai,
                TrangThaiText = r.TrangThai == 1 ? "Đã nhập" : "Đã huỷ"
            }).ToList();

            dataGridView.DataSource = pn;

            // ID
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID",
                DataPropertyName = "ID"
            });
            dataGridView.Columns["ID"].DisplayIndex = 0;

            // Format giao diện giống hóa đơn
            dataGridView.Columns["ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.Columns["XemChiTiet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView.Columns["ID"].Width = 40;
            dataGridView.Columns["HoVaTenNhanVien"].Width = 100;
            dataGridView.Columns["TenHangSanXuat"].Width = 120;
            dataGridView.Columns["NgayNhap"].Width = 120;
            dataGridView.Columns["XemChiTiet"].Width = 70;
            dataGridView.Columns["TrangThaiText"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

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

            if (dataGridView.Columns["XemChiTiet"] is DataGridViewLinkColumn col)
            {
                col.LinkColor = Color.FromArgb(139, 94, 60);
                col.ActiveLinkColor = Color.FromArgb(120, 80, 50);
                col.VisitedLinkColor = Color.FromArgb(139, 94, 60);
            }
            cboLoc.Items.Clear();
            cboLoc.Items.Add("Tất cả");
            cboLoc.Items.Add("Nhân viên");
            cboLoc.Items.Add("Hãng sản xuất");
            cboLoc.SelectedIndex = 0;
        }

        private void btnLapPhieuNhap_Click(object sender, EventArgs e)
        {
            frmMain main = (frmMain)Application.OpenForms["frmMain"];
            frmPhieuNhap_ChiTiet f = new frmPhieuNhap_ChiTiet(0, false, main.TenNhanVienDangNhap);
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất Phiếu Nhập";
            saveFileDialog.Filter = "Excel|*.xlsx";
            saveFileDialog.FileName = "PhieuNhap_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var data = context.PhieuNhap.Select(p => new
                    {
                        p.ID,
                        TenNhanVien = p.NhanVien.TenNhanVien,
                        TenHang = p.HangSanXuat.TenHangSanXuat,
                        p.NgayNhap,
                        TrangThai = p.TrangThai == 1 ? "Đã nhập" : "Đã huỷ"
                    }).ToList();

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("PhieuNhap");

                        ws.Cell(1, 1).Value = "ID";
                        ws.Cell(1, 2).Value = "Nhân viên";
                        ws.Cell(1, 3).Value = "Hãng";
                        ws.Cell(1, 4).Value = "Ngày nhập";
                        ws.Cell(1, 5).Value = "Trạng thái";

                        for (int i = 0; i < data.Count; i++)
                        {
                            ws.Cell(i + 2, 1).Value = data[i].ID;
                            ws.Cell(i + 2, 2).Value = data[i].TenNhanVien;
                            ws.Cell(i + 2, 3).Value = data[i].TenHang;
                            ws.Cell(i + 2, 4).Value = data[i].NgayNhap;
                            ws.Cell(i + 2, 5).Value = data[i].TrangThai;
                        }

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Xuất Excel thành công!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LocDuLieu();
        }
        private void LocDuLieu()
        {
            string keyword = (txtTimKiem.Text ?? "").ToLower();
            string loc = cboLoc.Text;

            var ketQua = pn.AsEnumerable();

            if (loc == "Nhân viên")
            {
                ketQua = ketQua.Where(x =>
                    (x.HoVaTenNhanVien ?? "").ToLower().Contains(keyword));
            }
            else if (loc == "Hãng sản xuất")
            {
                ketQua = ketQua.Where(x =>
                    (x.TenHangSanXuat ?? "").ToLower().Contains(keyword));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    ketQua = ketQua.Where(x =>
                        x.ID.ToString().Contains(keyword) ||
                        (x.HoVaTenNhanVien ?? "").ToLower().Contains(keyword) ||
                        (x.TenHangSanXuat ?? "").ToLower().Contains(keyword));
                }
            }

            dataGridView.DataSource = ketQua.ToList();
        }

        private void btnInPhieuNhap_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách phiếu nhập";
            saveFileDialog.Filter = "Excel Workbook|*.xlsx";
            saveFileDialog.FileName = "DanhSachPhieuNhap_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var data = context.PhieuNhap.Select(p => new
                    {
                        p.ID,
                        NhanVien = p.NhanVien.TenNhanVien,
                        HangSanXuat = p.HangSanXuat.TenHangSanXuat,
                        p.NgayNhap,
                        TongSoLuong = p.PhieuNhap_ChiTiet.Sum(ct => ct.SoLuong),
                        TrangThai = p.TrangThai == 1 ? "Đã nhập" : "Đã huỷ"
                    }).ToList();

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("DanhSachPhieuNhap");

                        // ===== TITLE =====
                        ws.Cell(1, 1).Value = "DANH SÁCH PHIẾU NHẬP";
                        ws.Range(1, 1, 1, 6).Merge();
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 16;
                        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // ===== HEADER TABLE =====
                        ws.Cell(3, 1).Value = "Mã PN";
                        ws.Cell(3, 2).Value = "Nhân viên";
                        ws.Cell(3, 3).Value = "Hãng sản xuất";
                        ws.Cell(3, 4).Value = "Ngày nhập";
                        ws.Cell(3, 5).Value = "Tổng SL";
                        ws.Cell(3, 6).Value = "Trạng thái";

                        var header = ws.Range(3, 1, 3, 6);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.LightGray;
                        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int row = 4;

                        foreach (var item in data)
                        {
                            ws.Cell(row, 1).Value = item.ID;
                            ws.Cell(row, 2).Value = item.NhanVien;
                            ws.Cell(row, 3).Value = item.HangSanXuat;
                            ws.Cell(row, 4).Value = item.NgayNhap;
                            ws.Cell(row, 5).Value = item.TongSoLuong;
                            ws.Cell(row, 6).Value = item.TrangThai;
                            row++;
                        }

                        ws.Columns().AdjustToContents();

                        // ===== BORDER =====
                        var range = ws.Range(3, 1, row - 1, 6);
                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        range.Style.Border.InsideBorder = XLBorderStyleValues.Dotted;

                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất danh sách phiếu nhập thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView.Columns[e.ColumnIndex].Name != "XemChiTiet") return;

            var item = dataGridView.Rows[e.RowIndex].DataBoundItem as DanhSachPhieuNhap;
            if (item == null) return;

            var f = new frmPhieuNhap_ChiTiet(item.ID, true, "", item.TrangThai);
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "TrangThaiText")
            {
                if (e.Value != null)
                {
                    if (e.Value.ToString() == "Đã nhập")
                        e.CellStyle.ForeColor = Color.Black;
                    else
                        e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            frmSanPham f = new frmSanPham();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnNhapHang_Click(object sender, EventArgs e) { }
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

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
