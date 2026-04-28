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
    public partial class frmKhachHang : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        bool xuLyThem = false;
        int id;
        public NhanVien NhanVienDangNhap { get; set; }
        private bool laNhapHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 2;
        }
        private bool laBanHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        private bool KhongPhailaAdmin()
        {
            return NhanVienDangNhap == null || NhanVienDangNhap.QuyenHan != 3;
        }
        public frmKhachHang()
        {
            InitializeComponent();
        }
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            List<KhachHang> kh = new List<KhachHang>();
            kh = context.KhachHang.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;
            // In InitializeComponent or designer: set DataPropertyName = "TenKhachHang" for the column
            HoVaTen.DataPropertyName = "TenKhachHang";

            txtTimKiem.Text = "Tìm kiếm theo tên khách hàng";
            txtTimKiem.ForeColor = Color.Gray;
            dataGridView.DataSource = bindingSource;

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

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (laNhapHang())
            {
                MessageBox.Show("Bạn không có quyền thêm dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmKhachHang_AddEdit f = new frmKhachHang_AddEdit();

            if (f.ShowDialog() == DialogResult.OK)
            {
                frmKhachHang_Load(sender, e); // reload lại data
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (laNhapHang())
            {
                MessageBox.Show("Bạn không có quyền sửa dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            KhachHang kh = context.KhachHang.Find(id);
            if (kh == null) return;
            frmKhachHang_AddEdit f = new frmKhachHang_AddEdit(kh);
            if (f.ShowDialog() == DialogResult.OK)
            {
                frmKhachHang_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (laNhapHang())
            {
                MessageBox.Show("Bạn không có quyền sửa dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            string tenKH = dataGridView.CurrentRow.Cells["HoVaTen"].Value.ToString();
            if (MessageBox.Show($"Xác nhận xóa khách hàng {tenKH}?",
                "Xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                KhachHang kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                    context.SaveChanges();
                }
                frmKhachHang_Load(sender, e);
            }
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
                                KhachHang lsp = new KhachHang();
                                lsp.TenKhachHang = r["TenKhachHang"].ToString();
                                context.KhachHang.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmKhachHang_Load(sender, e);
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
            saveFileDialog.FileName = "KhachHang_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenKhachHang", typeof(string))
                    });
                    var khachHang = context.KhachHang.ToList();
                    if (khachHang != null)
                    {
                        foreach (var p in khachHang)
                            table.Rows.Add(p.ID, p.TenKhachHang);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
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
        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua_Click(sender, e);
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim().ToLower();

            var list = context.KhachHang
                .Where(kh =>
                    kh.TenKhachHang.ToLower().Contains(key) ||
                    kh.DienThoai.Contains(key))
                .ToList();

            dataGridView.DataSource = list;
        }
        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "Tìm kiếm theo tên khách hàng")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }
        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = "Tìm kiếm theo tên khách hàng";
                txtTimKiem.ForeColor = Color.Gray;
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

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
        private void btnKhachHang_Click(object sender, EventArgs e){}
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
