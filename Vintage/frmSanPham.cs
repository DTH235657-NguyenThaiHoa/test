using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using Vintage.Data;

namespace Vintage
{
    public partial class frmSanPham : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        bool xuLyThem = false;
        int id;
        List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
        public NhanVien NhanVienDangNhap { get; set; }
        private bool KhongDuocChinhSua()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        public frmSanPham()
        {
            InitializeComponent();
        }
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                TenSanPham = r.TenSanPham,
                TenLoai = r.LoaiSanPham.TenLoai,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia
            }).ToList();

            dataGridView.DataSource = sp;

            TenSanPham.DataPropertyName = "TenSanPham";
            TenLoai.DataPropertyName = "TenLoai";
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            SoLuong.DataPropertyName = "SoLuong";
            DonGia.DataPropertyName = "DonGia";
            dataGridView.Columns["HangSanXuatID"].Visible = false;
            dataGridView.Columns["LoaiSanPhamID"].Visible = false;

            dataGridView.Columns["ID"].Width = 40;
            dataGridView.Columns["TenSanPham"].Width = 190;
            dataGridView.Columns["TenLoai"].Width = 90;
            dataGridView.Columns["TenHangSanXuat"].Width = 120;
            dataGridView.Columns["SoLuong"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView.Columns["DonGia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridView.Columns["DonGia"].DefaultCellStyle.Format = "N0";

            // Placeholder tìm kiếm
            txtTimKiem.Text = "Tìm kiếm sản phẩm";
            txtTimKiem.ForeColor = Color.Gray;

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
        }
        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e){}
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (KhongDuocChinhSua())
            {
                MessageBox.Show("Bạn không có quyền thêm dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmSanPham_AddEdit f = new frmSanPham_AddEdit();

            if (f.ShowDialog() == DialogResult.OK)
            {
                frmSanPham_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (KhongDuocChinhSua())
            {
                MessageBox.Show("Bạn không có quyền sửa dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            var sp = context.SanPham.Find(id);

            if (sp == null) return;

            frmSanPham_AddEdit f = new frmSanPham_AddEdit(sp);

            if (f.ShowDialog() == DialogResult.OK)
            {
                frmSanPham_Load(sender, e);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (KhongDuocChinhSua())
            {
                MessageBox.Show("Bạn không có quyền sửa dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            string tenSP = dataGridView.CurrentRow.Cells["TenSanPham"].Value.ToString();

            if (MessageBox.Show($"Xác nhận xóa sản phẩm {tenSP}?",
                "Xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var sp = context.SanPham.Find(id);

                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                    context.SaveChanges();
                }

                frmSanPham_Load(sender, e); // reload lại
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                SanPham lsp = new SanPham();
                                lsp.TenSanPham = r["TenSanPham"].ToString();
                                context.SanPham.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmSanPham_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "SanPham_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenSanPham", typeof(string))
                    });
                    var sanPham = context.SanPham.ToList();
                    if (sanPham != null)
                    {
                        foreach (var p in sanPham)
                            table.Rows.Add(p.ID, p.TenSanPham);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "SanPham");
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

        private void button7_Click(object sender, EventArgs e)
        {
            frmLoaiSanPham f = new frmLoaiSanPham();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            frmHangSanXuat f = new frmHangSanXuat();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LocDuLieu();
        }
        private void LocDuLieu()
        {
            string keyword = (txtTimKiem.Text ?? "").ToLower();

            var ketQua = sp.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(keyword) && txtTimKiem.Text != "Tìm kiếm sản phẩm")
            {
                ketQua = ketQua.Where(x =>
                    (x.TenSanPham ?? "").ToLower().Contains(keyword) ||
                    (x.TenLoai ?? "").ToLower().Contains(keyword) ||
                    (x.TenHangSanXuat ?? "").ToLower().Contains(keyword));
            }

            dataGridView.DataSource = ketQua.ToList();
        }
        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "Tìm kiếm sản phẩm")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }
        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = "Tìm kiếm sản phẩm";
                txtTimKiem.ForeColor = Color.Gray;
            }
        }
        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua_Click(sender, e);
        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            var ketQua = sp.Where(x => x.SoLuong <= 5).ToList();

            dataGridView.DataSource = ketQua;

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không có sản phẩm tồn kho thấp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }
    }
}
