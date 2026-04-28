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
    public partial class frmHangSanXuat : Form
    {
        public frmHangSanXuat()
        {
            InitializeComponent();
        }
        QLVintageDContext context = new QLVintageDContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false;                              // Kiểm tra có nhấn vào nút Thêm hay không?
        int id;
        public NhanVien NhanVienDangNhap { get; set; }
        private bool KhongDuocChinhSua()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            List<HangSanXuat> list = context.HangSanXuat.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = list;

            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";

            txtTimKiem.Text = "Tìm kiếm theo tên hãng sản xuất";
            txtTimKiem.ForeColor = Color.Gray;

            dataGridView.DataSource = bindingSource;

            dataGridView.Columns["ID"].DisplayIndex = 0;
            dataGridView.Columns["TenHangSanXuat"].DisplayIndex = 1;
            dataGridView.Columns["Email"].DisplayIndex = 2;
            dataGridView.Columns["DiaChi"].DisplayIndex = 3;
            dataGridView.Columns["ID"].Width = 80;
            dataGridView.Columns["TenHangSanXuat"].Width = 150;
            dataGridView.Columns["Email"].Width = 150;
            dataGridView.Columns["DiaChi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Style giống KhachHang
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
            if (KhongDuocChinhSua())
            {
                MessageBox.Show("Bạn không có quyền thêm dữ liệu!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            frmHangSanXuat_AddEdit f = new frmHangSanXuat_AddEdit();
            if (f.ShowDialog() == DialogResult.OK)
            {
                frmHangSanXuat_Load(sender, e);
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
            HangSanXuat h = context.HangSanXuat.Find(id);
            if (h == null) return;
            frmHangSanXuat_AddEdit f = new frmHangSanXuat_AddEdit(h);
            if (f.ShowDialog() == DialogResult.OK)
            {
                frmHangSanXuat_Load(sender, e);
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
            string ten = dataGridView.CurrentRow.Cells["TenHangSanXuat"].Value.ToString();
            if (MessageBox.Show($"Xóa hãng {ten}?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var h = context.HangSanXuat.Find(id);
                if (h != null)
                {
                    context.HangSanXuat.Remove(h);
                    context.SaveChanges();
                }
                frmHangSanXuat_Load(sender, e);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HangSanXuat_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenHangSanXuat", typeof(string))
                    });
                    var hangSanXuat = context.HangSanXuat.ToList();
                    if (hangSanXuat != null)
                    {
                        foreach (var p in hangSanXuat)
                            table.Rows.Add(p.ID, p.TenHangSanXuat);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HangSanXuat");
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
                                HangSanXuat lsp = new HangSanXuat();
                                lsp.TenHangSanXuat = r["TenHangSanXuat"].ToString();
                                context.HangSanXuat.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmHangSanXuat_Load(sender, e);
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
        private void button6_Click(object sender, EventArgs e)
        {
            frmLoaiSanPham f = new frmLoaiSanPham();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            frmSanPham f = new frmSanPham();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua_Click(sender, e);
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim().ToLower();

            var list = context.HangSanXuat
                .Where(h =>
                    h.TenHangSanXuat.ToLower().Contains(key) ||
                    h.Email.ToLower().Contains(key) ||
                    h.DiaChi.ToLower().Contains(key))
                .ToList();

            dataGridView.DataSource = list;
        }
        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "Tìm kiếm theo tên hãng sản xuất")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }
        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = "Tìm kiếm theo tên hãng sản xuất";
                txtTimKiem.ForeColor = Color.Gray;
            }
        }
    }
}
