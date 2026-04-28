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
    public partial class frmHoaDon : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        int id;
        public NhanVien NhanVienDangNhap { get; set; }
        private bool laBanHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        private bool KhongPhailaAdmin()
        {
            return NhanVienDangNhap == null || NhanVienDangNhap.QuyenHan != 3;
        }
        List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {      
            dataGridView.AutoGenerateColumns = false;
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.TenNhanVien,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.TenKhachHang,
                NgayLap = r.NgayLap,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (int)ct.SoLuong * ct.DonGia),
                XemChiTiet = "Xem",
                TrangThai = r.TrangThai,
                TrangThaiText = r.TrangThai == 1 ? "Đã thanh toán" : "Đã huỷ",
            }).ToList();
            dataGridView.DataSource = hd;

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID",
                DataPropertyName = "ID"
            });
            dataGridView.Columns["ID"].DisplayIndex = 0;

            dataGridView.Columns["TongTienHoaDon"].DefaultCellStyle.Format = "N0";

            dataGridView.Columns["ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.Columns["TongTienHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.Columns["XemChiTiet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.Columns["ID"].Width = 40;
            dataGridView.Columns["HoVaTenNhanVien"].Width = 90;
            dataGridView.Columns["HoVaTenKhachHang"].Width = 90;
            dataGridView.Columns["NgayLap"].Width = 110;
            dataGridView.Columns["TongTienHoaDon"].Width = 90;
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
            cboLoc.Items.Add("Khách hàng");
            cboLoc.SelectedIndex = 0;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            frmMain main = (frmMain)Application.OpenForms["frmMain"];
            frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(0, false, main.TenNhanVienDangNhap);
            chiTiet.NhanVienDangNhap = NhanVienDangNhap;
            chiTiet.Show();
            this.Close();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách hóa đơn ra Excel";
            saveFileDialog.Filter = "Excel Workbook|*.xlsx";
            saveFileDialog.FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var hoaDonList = context.HoaDon.Select(r => new
                    {
                        r.ID,
                        NhanVien = r.NhanVien.TenNhanVien,
                        KhachHang = r.KhachHang.TenKhachHang,
                        r.NgayLap,
                        TongTien = r.HoaDon_ChiTiet.Sum(ct => ct.SoLuong * ct.DonGia),
                        TrangThai = r.TrangThai == 1 ? "Đã thanh toán" : "Đã huỷ"
                    }).ToList();

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("DanhSachHoaDon");

                        ws.Cell(1, 1).Value = "DANH SÁCH HÓA ĐƠN";
                        ws.Range(1, 1, 1, 6).Merge();
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 16;
                        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(3, 1).Value = "Mã HD";
                        ws.Cell(3, 2).Value = "Nhân viên";
                        ws.Cell(3, 3).Value = "Khách hàng";
                        ws.Cell(3, 4).Value = "Ngày lập";
                        ws.Cell(3, 5).Value = "Tổng tiền";
                        ws.Cell(3, 6).Value = "Trạng thái";

                        var headerRange = ws.Range(3, 1, 3, 6);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int row = 4;

                        foreach (var hd in hoaDonList)
                        {
                            ws.Cell(row, 1).Value = hd.ID;
                            ws.Cell(row, 2).Value = hd.NhanVien;
                            ws.Cell(row, 3).Value = hd.KhachHang;
                            ws.Cell(row, 4).Value = hd.NgayLap;
                            ws.Cell(row, 5).Value = hd.TongTien;
                            ws.Cell(row, 6).Value = hd.TrangThai;
                            row++;
                        }
                        ws.Column(5).Style.NumberFormat.Format = "#,##0";

                        ws.Columns().AdjustToContents();

                        var range = ws.Range(3, 1, row - 1, 6);
                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        range.Style.Border.InsideBorder = XLBorderStyleValues.Dotted;

                        wb.SaveAs(saveFileDialog.FileName);
                    }
                    MessageBox.Show("Xuất danh sách hóa đơn thành công!");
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

            var ketQua = hd.AsEnumerable();

            if (loc == "Nhân viên")
            {
                ketQua = ketQua.Where(x => (x.HoVaTenNhanVien ?? "").ToLower().Contains(keyword));
            }
            else if (loc == "Khách hàng")
            {
                ketQua = ketQua.Where(x => (x.HoVaTenKhachHang ?? "").ToLower().Contains(keyword));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    ketQua = ketQua.Where(x =>
                        x.ID.ToString().Contains(keyword) ||
                        (x.HoVaTenNhanVien ?? "").ToLower().Contains(keyword) ||
                        (x.HoVaTenKhachHang ?? "").ToLower().Contains(keyword)
                    );
                }
            }

            dataGridView.DataSource = ketQua.ToList();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("HoaDon_ChiTiet", typeof(string))
                    });
                    var hoaDon = context.HoaDon.ToList();
                    if (hoaDon != null)
                    {
                        foreach (var p in hoaDon)
                            table.Rows.Add(p.ID, p.HoaDon_ChiTiet);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HoaDon");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView.Columns[e.ColumnIndex].Name != "XemChiTiet") return;

            var item = dataGridView.Rows[e.RowIndex].DataBoundItem as DanhSachHoaDon;
            if (item == null) return;
            int id = item.ID;
            int trangThai = item.TrangThai;

            var f = new frmHoaDon_ChiTiet(id, true, "", trangThai);
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "TrangThaiText")
            {
                if (e.Value != null)
                {
                    if (e.Value.ToString() == "Đã thanh toán")
                    {
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.Red;
                    }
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

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            if (laBanHang())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            FrmPhieuNhap f = new FrmPhieuNhap();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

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

        private void btnHoaDon_Click(object sender, EventArgs e) { }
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
        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e) {}
        private void txtTimKiem_TextChanged(object sender, EventArgs e){}
    }
}

