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
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLVintageDContext context = new QLVintageDContext();
        int id;
        bool isViewOnly = false;
        string tenNhanVienDangNhap = "";
        int trangThai = 0;
        public NhanVien NhanVienDangNhap { get; set; }
        private bool laBanHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        private bool KhongPhailaAdmin()
        {
            return NhanVienDangNhap == null || NhanVienDangNhap.QuyenHan != 3;
        }

        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();
        public frmHoaDon_ChiTiet(int maHoaDon = 0, bool viewOnly = false, string tenNV = "", int trangThai = 0)
        {
            InitializeComponent();
            id = maHoaDon;
            isViewOnly = viewOnly;
            tenNhanVienDangNhap = tenNV;
            this.trangThai = trangThai;
        }
        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "TenNhanVien";
        }
        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "TenKhachHang";
        }
        public void LaySanPhamVaoComboBox()
        {
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";

            cboSanPham.DrawMode = DrawMode.OwnerDrawFixed;
            cboSanPham.DrawItem += cboSanPham_DrawItem;
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0) // Thêm
            {
                // Xóa trắng các trường
                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboSanPham.Text = "";
                numSoLuongBan.Value = 1;
                numDonGiaBan.Value = 0;
            }
            // Nút lưu và xóa chỉ sáng khi có sản phẩm
            btnLuuHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }
        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            LayNhanVienVaoComboBox();
            LayKhachHangVaoComboBox();
            LaySanPhamVaoComboBox();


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
            var col = new DataGridViewTextBoxColumn
            {
                Name = "SanPhamID",
                DataPropertyName = "SanPhamID",
                Visible = false
            };
            dataGridView.Columns.Add(col);
            if (id != 0) // Đã tồn tại chi tiết
            {
                var hoaDon = context.HoaDon.Where(r => r.ID == id).SingleOrDefault();
                cboNhanVien.SelectedValue = hoaDon.NhanVienID;
                cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuong = r.SoLuong,
                    DonGia = r.DonGia,
                    ThanhTien = Convert.ToInt32(r.SoLuong * r.DonGia)
                }).ToList();
                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }
            dataGridView.DataSource = hoaDonChiTiet;
            BatTatChucNang();
            dataGridView.Columns["DonGiaBan"].DataPropertyName = "DonGia";
            dataGridView.Columns["SoLuongBan"].DataPropertyName = "SoLuong";

            dataGridView.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
            dataGridView.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            btnInHoaDon.Enabled = false;
            if (isViewOnly)
            {
                cboNhanVien.Enabled = false;
                cboKhachHang.Enabled = false;
                cboSanPham.Enabled = false;
                numSoLuongBan.Enabled = false;
                numDonGiaBan.Enabled = false;

                btnXacNhanBan.Enabled = false;
                btnXoa.Enabled = false;
                btnLuuHoaDon.Enabled = false;
                btnInHoaDon.Enabled = true;
                if (trangThai == 1)
                {
                    btnLuuHoaDon.Text = "Đã thanh toán";
                }
                else
                {
                    btnLuuHoaDon.Text = "Đã huỷ";
                }
            }
            if (id != 0)
            {
                LabelMaHD.Text = "Đơn hàng " + id.ToString();
                labelLapHoaDon.Text = "Xem chi tiết hóa đơn";
                labelTongTien.Text = hoaDonChiTiet.Sum(x => x.ThanhTien).ToString("N0") + " VND";
            }
            else
            {
                LabelMaHD.Text = "...";
            }
            if (id == 0 && !string.IsNullOrEmpty(tenNhanVienDangNhap))
            {
                cboNhanVien.Text = tenNhanVienDangNhap;
            }
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (numSoLuongBan.Value <= 0)
            {
                MessageBox.Show("Số lượng bán phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (numDonGiaBan.Value <= 0)
            {
                MessageBox.Show("Đơn giá bán sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
            var sanPham = context.SanPham.Find(maSanPham);
            if (sanPham != null && sanPham.SoLuong < numSoLuongBan.Value)
            {
                MessageBox.Show(
                    "Sản phẩm \"" + sanPham.TenSanPham + "\" chỉ còn: " + sanPham.SoLuong,
                    "Thiếu hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            var chiTiet = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);

            if (chiTiet != null)
            {
                chiTiet.SoLuong = Convert.ToInt16(numSoLuongBan.Value);
                chiTiet.DonGia = Convert.ToInt32(numDonGiaBan.Value);
                chiTiet.ThanhTien = Convert.ToInt32(numSoLuongBan.Value * numDonGiaBan.Value);
                dataGridView.Refresh();
            }
            else
            {
                DanhSachHoaDon_ChiTiet ct = new DanhSachHoaDon_ChiTiet
                {
                    ID = 0,
                    HoaDonID = id,
                    SanPhamID = maSanPham,
                    TenSanPham = cboSanPham.Text,
                    SoLuong = Convert.ToInt16(numSoLuongBan.Value),
                    DonGia = Convert.ToInt32(numDonGiaBan.Value),
                    ThanhTien = Convert.ToInt32(numSoLuongBan.Value * numDonGiaBan.Value)
                };
                hoaDonChiTiet.Add(ct);
            }
            BatTatChucNang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is DanhSachHoaDon_ChiTiet dto)
            {
                int maSanPham = dto.SanPhamID;
                var chiTiet = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);
                if (chiTiet != null) hoaDonChiTiet.Remove(chiTiet);
            }
            BatTatChucNang();
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboNhanVien.Text))
                MessageBox.Show("Vui lòng chọn nhân viên lập hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboKhachHang.Text))
                MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (id != 0) // Đã tồn tại chi tiết thì chỉ cập nhật
                {
                    HoaDon hd = context.HoaDon.Find(id);
                    if (hd != null)
                    {
                        hd.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                        hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                        context.HoaDon.Update(hd);
                        // Xóa chi tiết cũ
                        // Lấy chi tiết cũ
                        var old = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).ToList();

                        foreach (var oldItem in old)
                        {
                            var sp = context.SanPham.Find(oldItem.SanPhamID);
                            if (sp != null)
                            {
                                sp.SoLuong += oldItem.SoLuong;
                            }
                        }

                        context.HoaDon_ChiTiet.RemoveRange(old);

                        foreach (var item in hoaDonChiTiet.ToList())
                        {
                            HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                            ct.HoaDonID = id;
                            ct.SanPhamID = item.SanPhamID;
                            ct.SoLuong = item.SoLuong;
                            ct.DonGia = item.DonGia;
                            context.HoaDon_ChiTiet.Add(ct);

                            var sp = context.SanPham.Find(item.SanPhamID);
                            if (sp != null)
                            {
                                if (sp.SoLuong < item.SoLuong)
                                {
                                    MessageBox.Show(
                                        "Sản phẩm \"" + sp.TenSanPham + "\" chỉ còn: " + sp.SoLuong,
                                        "Thiếu hàng",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );
                                    return;
                                }
                            }
                        }
                        context.SaveChanges();

                    }
                }
                else // Thêm mới
                {
                    HoaDon hd = new HoaDon();
                    hd.NhanVienID = Convert.ToInt32(cboNhanVien.SelectedValue.ToString());
                    hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                    hd.NgayLap = DateTime.Now;
                    hd.TrangThai = 0;
                    context.HoaDon.Add(hd);
                    context.SaveChanges();
                    // Thêm chi tiết
                    foreach (var item in hoaDonChiTiet.ToList())
                    {
                        HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                        ct.HoaDonID = hd.ID;
                        ct.SanPhamID = item.SanPhamID;
                        ct.SoLuong = item.SoLuong;
                        ct.DonGia = item.DonGia;
                        context.HoaDon_ChiTiet.Add(ct);

                        //Trừ kho
                        var sp = context.SanPham.Find(item.SanPhamID);
                        if (sp != null)
                        {
                            if (sp.SoLuong < item.SoLuong)
                            {
                                MessageBox.Show(
                                    "Sản phẩm \"" + sp.TenSanPham + "\" chỉ còn: " + sp.SoLuong,
                                    "Thiếu hàng",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                                return;
                            }
                        }
                    }
                    context.SaveChanges();
                    btnInHoaDon.Enabled = true;
                    LabelMaHD.Text = "Đơn hàng " + hd.ID.ToString();
                    labelTongTien.Text = hoaDonChiTiet.Sum(x => x.ThanhTien).ToString("N0") + " VND";
                }
                var hoaDonThanhToan = context.HoaDon
                    .Where(x => x.ID == (id == 0 ? context.HoaDon.Max(h => h.ID) : id))
                    .FirstOrDefault();

                // Mở form thanh toán
                frmHoaDon_ThanhToan f = new frmHoaDon_ThanhToan(hoaDonThanhToan, hoaDonChiTiet.ToList());
                var result = f.ShowDialog();

                if (result == DialogResult.OK || result == DialogResult.Cancel)
                {
                    this.Close();
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + id + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("TenLoai", typeof(string))
                    });
                    var loaiSanPham = context.LoaiSanPham.ToList();
                    if (loaiSanPham != null)
                    {
                        foreach (var p in loaiSanPham)
                            table.Rows.Add(p.ID, p.TenLoai);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("HoaDon");

                        int row = 1;

                        // ================= HEADER =================
                        ws.Cell(row, 1).Value = "Thời trang Vintage";
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row, 1).Style.Font.FontSize = 16;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        row += 1;
                        ws.Cell(row, 1).Value = "1980s";
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row, 1).Style.Font.Bold = true;
                        ws.Cell(row, 1).Style.Font.FontSize = 18;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row += 2;

                        ws.Cell(row, 1).Value = "HÓA ĐƠN BÁN HÀNG";
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row, 1).Style.Font.Bold = true;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row += 2;

                        // ================= INFO =================
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row++, 1).Value = "Mã HD: " + id;
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row++, 1).Value = "Nhân viên: " + cboNhanVien.Text;
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row++, 1).Value = "Khách hàng: " + cboKhachHang.Text;
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row++, 1).Value = "Ngày: " + DateTime.Now.ToString("dd/MM/yyyy");
                        ws.Range(row, 1, row, 4).Merge();

                        row++;

                        // ================= TABLE HEADER =================
                        int headerRow = row;

                        ws.Cell(row, 1).Value = "Sản phẩm";
                        ws.Cell(row, 2).Value = "SL";
                        ws.Cell(row, 3).Value = "Đơn giá";
                        ws.Cell(row, 4).Value = "Thành tiền";

                        ws.Range(row, 1, row, 4).Style.Font.Bold = true;
                        ws.Range(row, 1, row, 4).Style.Fill.BackgroundColor = XLColor.LightGray;
                        ws.Range(row, 1, row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row++;

                        // ================= DATA =================
                        int tongTien = 0;

                        foreach (var item in hoaDonChiTiet)
                        {
                            ws.Cell(row, 1).Value = item.TenSanPham;
                            ws.Cell(row, 2).Value = item.SoLuong;
                            ws.Cell(row, 3).Value = item.DonGia;
                            ws.Cell(row, 4).Value = item.ThanhTien;

                            tongTien += item.ThanhTien;
                            row++;
                        }

                        // ================= TOTAL =================
                        row++;

                        ws.Cell(row, 3).Value = "TỔNG TIỀN:";
                        ws.Cell(row, 4).Value = tongTien;
                        ws.Cell(row, 4).Style.Font.Bold = true;

                        row++;
                        ws.Cell(row, 1).Value = "Cảm ơn quý khách!";
                        ws.Range(row, 1, row, 4).Merge();
                        ws.Cell(row, 1).Style.Font.FontSize = 16;
                        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // ================= FORMAT BILL =================
                        var range = ws.Range(1, 1, row, 4);

                        // BORDER giống bill thật
                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        range.Style.Border.InsideBorder = XLBorderStyleValues.Dotted;

                        // FONT giống hóa đơn
                        range.Style.Font.FontName = "Arial";
                        range.Style.Font.FontSize = 11;

                        // Căn chỉnh
                        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        ws.Columns().AdjustToContents();

                        // format tiền
                        ws.Column(3).Style.NumberFormat.Format = "#,##0";
                        ws.Column(4).Style.NumberFormat.Format = "#,##0";


                        wb.SaveAs(saveFileDialog.FileName);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            f.NhanVienDangNhap = NhanVienDangNhap;
            this.Close();
            f.Show();
        }
        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int maSanPham = Convert.ToInt32(cboSanPham.SelectedValue.ToString());
            var sanPham = context.SanPham.Find(maSanPham);
            decimal price = sanPham.DonGia;
            if (price > numDonGiaBan.Maximum)
                numDonGiaBan.Maximum = price; // expand bounds dynamically
            if (price < numDonGiaBan.Minimum)
                numDonGiaBan.Minimum = price;
            numDonGiaBan.Value = price;
        }
        private void cboSanPham_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var combo = sender as ComboBox;
            var item = combo.Items[e.Index] as SanPham;

            e.DrawBackground();

            Color color = Color.Black;

            if (item != null && item.SoLuong == 0)
            {
                color = Color.Red;
            }

            using (Brush brush = new SolidBrush(color))
            {
                e.Graphics.DrawString(item.TenSanPham, e.Font, brush, e.Bounds);
            }

            e.DrawFocusRectangle();
        }

        private void groupBox1_Enter(object sender, EventArgs e){}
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
        private void btnHoaDon_Click(object sender, EventArgs e){}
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