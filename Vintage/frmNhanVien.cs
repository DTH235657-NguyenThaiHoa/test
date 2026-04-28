using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;
using ClosedXML.Excel;
using Vintage.Data;

namespace Vintage
{
    public partial class frmNhanVien : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        BindingSource bs = new BindingSource();
        bool xuLyThem = false;
        int id;
        public NhanVien NhanVienDangNhap { get; set; }
        public frmNhanVien()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            dataGridView.AutoGenerateColumns = false;

            var list = context.NhanVien
                .Select(nv => new
                {
                    nv.ID,
                    nv.TenNhanVien,
                    nv.DienThoai,
                    nv.DiaChi,
                    nv.TenDangNhap,
                    ChucVu = nv.QuyenHan == 0 ? "Nhân viên bán hàng"
                        : nv.QuyenHan == 1 ? "Nhân viên nhập hàng"
                        : "Quản lý"
                })
                .ToList();

            bs.DataSource = list;
            dataGridView.DataSource = bs;
            txtTimKiem.Text = "Tìm kiếm theo tên nhân viên";
            txtTimKiem.ForeColor = Color.Gray;

        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();

            dataGridView.AutoGenerateColumns = false;
            if (dataGridView.Columns.Contains("ID"))
            {
                dataGridView.Columns["ID"].DataPropertyName = "ID";
            }
            else
            {
                var idCol = new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID", DataPropertyName = "ID" };
                dataGridView.Columns.Insert(0, idCol);
            }
            dataGridView.Columns["HoVaTen"].DataPropertyName = "TenNhanVien";
            dataGridView.AutoGenerateColumns = false;

            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.Columns["ID"].FillWeight = 30;
            dataGridView.Columns["HoVaTen"].FillWeight = 120;
            dataGridView.Columns["DienThoai"].FillWeight = 90;
            dataGridView.Columns["DiaChi"].FillWeight = 90;
            dataGridView.Columns["TenDangNhap"].FillWeight = 110;
            dataGridView.Columns["QuyenHan"].DataPropertyName = "ChucVu";
            dataGridView.Columns["QuyenHan"].HeaderText = "Chức vụ";
            dataGridView.Columns["QuyenHan"].FillWeight = 120;

            txtTimKiem.Text = "Tìm kiếm theo tên nhân viên";
            txtTimKiem.ForeColor = Color.Gray;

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
            frmNhanVien_AddEdit f = new frmNhanVien_AddEdit();

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            NhanVien nv = context.NhanVien.Find(id);

            if (nv == null) return;

            frmNhanVien_AddEdit f = new frmNhanVien_AddEdit(nv);

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
            string ten = dataGridView.CurrentRow.Cells["HoVaTen"].Value?.ToString();

            if (MessageBox.Show($"Xác nhận xóa nhân viên {ten}?",
                "Xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                    context.SaveChanges();
                }

                LoadData();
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
                                NhanVien lsp = new NhanVien();
                                lsp.TenNhanVien = r["TenNhanVien"].ToString();
                                context.NhanVien.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmNhanVien_Load(sender, e);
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
            saveFileDialog.FileName = "NhanVien_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenNhanVien", typeof(string))
                    });
                    var nhanVien = context.NhanVien.ToList();
                    if (nhanVien != null)
                    {
                        foreach (var p in nhanVien)
                            table.Rows.Add(p.ID, p.TenNhanVien);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhanVien");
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
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim().ToLower();

            var list = context.NhanVien
                .Where(nv =>
                    nv.TenNhanVien.ToLower().Contains(key) ||
                    nv.DienThoai.Contains(key) ||
                    nv.TenDangNhap.ToLower().Contains(key))
                .ToList();

            bs.DataSource = list;
            dataGridView.DataSource = bs;
        }
        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "Tìm kiếm theo tên nhân viên")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }
        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = "Tìm kiếm theo tên nhân viên";
                txtTimKiem.ForeColor = Color.Gray;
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

        private void btnNhanVien_Click(object sender, EventArgs e){}

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
    }
}
