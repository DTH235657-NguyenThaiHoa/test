using ClosedXML.Excel;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using Vintage.Data;

namespace Vintage
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }
        Color mauChu = Color.FromArgb(128, 64, 0);
        QLVintageDContext context = new QLVintageDContext();
        public NhanVien NhanVienDangNhap { get; set; }
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            LoadTongDoanhThuThang();
            LoadPhanTramDoanhThu();
            LoadThongKeHoaDon();

            cboThoiGian.Items.Add("Tháng này");
            cboThoiGian.Items.Add("Tháng trước");
            cboThoiGian.Items.Add("3 tháng gần đây");
            cboThoiGian.Items.Add("1 năm gần đây");
            cboThoiGian.SelectedIndex = 0;
            cboThoiGian1.Items.Add("Tháng này");
            cboThoiGian1.Items.Add("Tháng trước");
            cboThoiGian1.Items.Add("3 tháng gần đây");
            cboThoiGian1.Items.Add("1 năm gần đây");
            cboThoiGian1.SelectedIndex = 0;
            cboThoiGian2.Items.Add("Tháng này");
            cboThoiGian2.Items.Add("Tháng trước");
            cboThoiGian2.Items.Add("3 tháng gần đây");
            cboThoiGian2.Items.Add("1 năm gần đây");
            cboThoiGian2.SelectedIndex = 0;
            cboThoiGian3.Items.Add("Tháng này");
            cboThoiGian3.Items.Add("Tháng trước");
            cboThoiGian3.Items.Add("3 tháng gần đây");
            cboThoiGian3.Items.Add("1 năm gần đây");
            cboThoiGian3.SelectedIndex = 0;

            LoadChartTopSanPham();
            LoadSanPhamMoi();
            panelSanPhamMoi.BackColor = Color.White;
            BoGocPanel(panelSanPhamMoi, 15);
            panelSanPhamMoi.Paint += VeBorderPanel;

            LoadChartNhanVien();

            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.Appearance = TabAppearance.Normal;
            tabControl.ItemSize = new Size(120, 30);
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.Padding = new Point(20, 5);
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.DrawItem += tabControl_DrawItem;

            LoadChartDoanhThu();
            LoadChartTiLeThanhToan();
            LoadChartTrangThaiTonKho();
            LoadChartTrangThaiTonKho2();
            LoadTongTonKho();
            LoadChartLoaiSanPham();
            LoadChartDoanhThuTheoLoai();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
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
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            f.NhanVienDangNhap = NhanVienDangNhap;
            f.Show();
            this.Close();
        }
        private void btnThongKe_Click(object sender, EventArgs e){}
        private void label1_Click(object sender, EventArgs e) { }
        private void chartDoanhThu_Click(object sender, EventArgs e) { }
        void LoadTongDoanhThuThang()
        {
            DateTime now = DateTime.Now;

            DateTime dauThang = new DateTime(now.Year, now.Month, 1);
            DateTime cuoiThang = dauThang.AddMonths(1);

            var tong = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= dauThang
                         && h.NgayLap < cuoiThang)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            labelTongDoanhThu.Text = tong.ToString("N0") + " VNĐ";
        }
        void LoadChartDoanhThu()
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas.Clear();
            chartDoanhThu.Titles.Clear();

            chartDoanhThu.BackColor = Color.White;

            Title title = new Title();
            title.Text = "Biểu đồ thông kê doanh thu";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;

            chartDoanhThu.Titles.Add(title);

            ChartArea area = new ChartArea();
            area.BackColor = Color.White;

            area.AxisX.LabelStyle.Format = "dd/MM";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 7;
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.LabelStyle.Format = "N0";

            chartDoanhThu.ChartAreas.Add(area);

            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = mauChu;
            series.XValueType = ChartValueType.DateTime;

            chartDoanhThu.Series.Add(series);

            // ===== XÁC ĐỊNH KHOẢNG THỜI GIAN =====
            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;

            switch (cboThoiGian.SelectedIndex)
            {
                case 0: // tháng này
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 1: // tháng trước
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 2: // 3 tháng gần đây
                    fromDate = DateTime.Today.AddMonths(-3);
                    break;

                case 3: // 1 năm
                    fromDate = DateTime.Today.AddYears(-1);
                    break;
            }

            // ===== QUERY DATA =====
            var data = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= fromDate
                         && h.NgayLap <= toDate)
                .SelectMany(h => h.HoaDon_ChiTiet, (h, ct) => new
                {
                    Date = h.NgayLap.Date,
                    ThanhTien = ct.SoLuong * ct.DonGia
                })
                .ToList()
                .GroupBy(x => x.Date)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.ThanhTien));

            if (data.Count == 0) return;

            // ===== VẼ CHART =====
            for (DateTime d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                int doanhThu = data.ContainsKey(d) ? data[d] : 0;
                series.Points.AddXY(d, doanhThu);
            }
        }
        private void tabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tab = sender as TabControl;
            Graphics g = e.Graphics;
            Rectangle rect = tab.GetTabRect(e.Index);
            bool selected = (e.Index == tab.SelectedIndex);
            using (SolidBrush br = new SolidBrush(Color.White))
            {
                g.FillRectangle(br, rect);
            }
            string text = tab.TabPages[e.Index].Text;
            Color textColor = selected ? mauChu : Color.Gray;
            using (Font font = new Font("Segoe UI", 10, selected ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush br = new SolidBrush(textColor))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                g.DrawString(text, font, br, rect, sf);
            }
            if (selected)
            {
                using (Pen pen = new Pen(mauChu, 3))
                {
                    g.DrawLine(pen, rect.Left + 15, rect.Bottom - 2, rect.Right - 15, rect.Bottom - 2);
                }
            }
        }
        protected override void WndProc(ref Message m)
        {
            const int TCM_ADJUSTRECT = 0x1328;

            if (m.Msg == TCM_ADJUSTRECT && !DesignMode)
            {
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDoanhThu();
        }

        private void labelPhanTram_Click(object sender, EventArgs e)
        {

        }
        void LoadPhanTramDoanhThu()
        {
            DateTime now = DateTime.Now;

            // ===== THÁNG NÀY =====
            DateTime dauThangNay = new DateTime(now.Year, now.Month, 1);
            DateTime dauThangSau = dauThangNay.AddMonths(1);

            // ===== THÁNG TRƯỚC =====
            DateTime dauThangTruoc = dauThangNay.AddMonths(-1);
            DateTime cuoiThangTruoc = dauThangNay;

            // ===== DOANH THU =====
            var thangNay = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= dauThangNay
                         && h.NgayLap < dauThangSau)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            var thangTruoc = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= dauThangTruoc
                         && h.NgayLap < cuoiThangTruoc)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            // ===== TÍNH % =====
            double phanTram = 0;

            if (thangTruoc == 0)
            {
                if (thangNay > 0)
                    phanTram = 100; // từ 0 lên có doanh thu
                else
                    phanTram = 0;
            }
            else
            {
                phanTram = ((double)(thangNay - thangTruoc) / thangTruoc) * 100;
            }

            // ===== HIỂN THỊ =====
            labelPhanTram.Text = (phanTram >= 0 ? "+" : "") + phanTram.ToString("0.##") + "% so với tháng trước";

            // ===== MÀU SẮC =====
            if (phanTram > 0)
                labelPhanTram.ForeColor = Color.Green;
            else if (phanTram < 0)
                labelPhanTram.ForeColor = Color.Red;
            else
                labelPhanTram.ForeColor = Color.Gray;
        }
        void LoadThongKeHoaDon()
        {
            DateTime now = DateTime.Now;

            DateTime dauThang = new DateTime(now.Year, now.Month, 1);
            DateTime cuoiThang = dauThang.AddMonths(1);

            // ===== QUERY GỐC (lọc 1 lần) =====
            var query = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= dauThang
                         && h.NgayLap < cuoiThang);

            // ===== 1. TỔNG HÓA ĐƠN =====
            int tongHoaDon = query.Count();

            labelTongHoaDon.Text = tongHoaDon.ToString();

            // ===== 2. TỔNG DOANH THU =====
            var tongTien = query
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            // ===== 3. TRUNG BÌNH =====
            double trungBinh = tongHoaDon > 0
                ? (double)tongTien / tongHoaDon
                : 0;

            labelTrungBinh.Text = trungBinh.ToString("N0") + " VNĐ/đơn";
        }

        private void chartTiLeThanhToan_Click(object sender, EventArgs e)
        {

        }
        void LoadChartTiLeThanhToan()
        {
            chartTiLeThanhToan.Series.Clear();
            chartTiLeThanhToan.ChartAreas.Clear();
            chartTiLeThanhToan.Legends.Clear();
            chartTiLeThanhToan.Titles.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "Tỷ lệ thanh toán hóa đơn";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(128, 64, 0);
            title.Alignment = ContentAlignment.TopLeft;

            chartTiLeThanhToan.Titles.Add(title);

            // ===== LEGEND =====
            Legend legend = new Legend();
            legend.Docking = Docking.Left;
            legend.Alignment = StringAlignment.Near;
            legend.LegendStyle = LegendStyle.Column;

            chartTiLeThanhToan.Legends.Add(legend);

            // ===== CHART AREA =====
            ChartArea area = new ChartArea();
            area.Position = new ElementPosition(35, 20, 60, 60);

            chartTiLeThanhToan.ChartAreas.Add(area);

            // ===== SERIES =====
            Series series = new Series("Thanh toán");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.Label = "#PERCENT{P0}";
            series.LegendText = "#VALX";

            chartTiLeThanhToan.Series.Add(series);

            // ===== MÀU VINTAGE =====
            Color[] colors = new Color[]
            {
                Color.FromArgb(139, 94, 60),   // nâu đậm
                Color.FromArgb(200, 170, 140)  // beige
            };

            // ===== DATA =====
            int daThanhToan = context.HoaDon.Count(h => h.TrangThai == 1);
            int daHuy = context.HoaDon.Count(h => h.TrangThai == 0);

            series.Points.AddXY("Đã thanh toán", daThanhToan);
            series.Points.AddXY("Đã huỷ", daHuy);

            // ===== GÁN MÀU =====
            for (int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].Color = colors[i % colors.Length];
            }

            // ===== TOOLTIP =====
            series.ToolTip = "#VALX: #VALY hóa đơn";
        }
        void LoadChartTopSanPham()
        {
            chartTopSanPham.Series.Clear();
            chartTopSanPham.ChartAreas.Clear();
            chartTopSanPham.Titles.Clear();
            chartTopSanPham.Legends.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "Top sản phẩm bán chạy";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;
            chartTopSanPham.Titles.Add(title);

            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.IsMarginVisible = true;

            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.LabelStyle.Format = "N0"; // không có số lẻ
            area.AxisY.Interval = 1; // chỉ số nguyên

            chartTopSanPham.ChartAreas.Add(area);

            Series series = new Series("Top sản phẩm");
            series.ChartType = SeriesChartType.Bar;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;
            series["PointWidth"] = "0.6";
            series.Label = "#VALY";

            chartTopSanPham.Series.Add(series);

            // ===== LỌC THỜI GIAN =====
            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;

            switch (cboThoiGian1.SelectedIndex)
            {
                case 0: // tháng này
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 1: // tháng trước
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 2: // 3 tháng
                    fromDate = DateTime.Today.AddMonths(-3);
                    break;

                case 3: // 1 năm
                    fromDate = DateTime.Today.AddYears(-1);
                    break;
            }

            // ===== QUERY DATA THẬT =====
            var topSanPham = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= fromDate
                         && h.NgayLap <= toDate)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .GroupBy(ct => new
                {
                    ct.SanPhamID,
                    ct.SanPham.TenSanPham
                })
                .Select(g => new
                {
                    TenSanPham = g.Key.TenSanPham,
                    TongSoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(5)
                .ToList();

            // nếu không có data
            if (topSanPham.Count == 0)
            {
                series.Points.AddXY("Không có dữ liệu", 0);
                return;
            }

            // ===== ĐỔ DỮ LIỆU VÀO CHART =====
            foreach (var sp in topSanPham)
            {
                series.Points.AddXY(sp.TenSanPham, sp.TongSoLuong);
            }

            // ===== MÀU VINTAGE =====
            Color[] colors = {
                Color.FromArgb(139, 94, 60),
                Color.FromArgb(160, 120, 80),
                Color.FromArgb(181, 140, 100),
                Color.FromArgb(200, 170, 140),
                Color.FromArgb(120, 80, 50)
            };

            for (int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].Color = colors[i % colors.Length];
            }
        }

        private void cboThoiGian1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartTopSanPham();
        }
        void LoadSanPhamMoi()
        {
            // ===== LẤY SẢN PHẨM MỚI NHẤT =====
            var spMoi = context.SanPham
                .OrderByDescending(sp => sp.ID) // hoặc NgayThem nếu có
                .FirstOrDefault();

            if (spMoi == null)
            {
                labelTenSPMoi.Text = "Không có dữ liệu";
                labelSoLuongBanRa.Text = "0";
                labelDoanhThuSanPhamMoi.Text = "0 VNĐ";
                labelTonKhoSanPhamMoi.Text = "0";
                return;
            }

            // ===== TÍNH SỐ LƯỢNG BÁN =====
            var dataBan = context.HoaDon
                .Where(h => h.TrangThai == 1)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Where(ct => ct.SanPhamID == spMoi.ID);

            int soLuongBan = dataBan.Sum(ct => (int?)ct.SoLuong) ?? 0;

            // ===== TÍNH DOANH THU =====
            int doanhThu = dataBan.Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            // ===== HIỂN THỊ =====
            labelTenSPMoi.Text = spMoi.TenSanPham;
            labelSoLuongBanRa.Text = soLuongBan.ToString("N0");
            labelDoanhThuSanPhamMoi.Text = doanhThu.ToString("N0") + " VNĐ";
            labelTonKhoSanPhamMoi.Text = spMoi.SoLuong.ToString("N0");
        }
        void BoGocPanel(Panel p, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(p.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(p.Width - radius, p.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, p.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();
            p.Region = new Region(path);
        }

        void VeBorderPanel(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            Color mauVien = Color.FromArgb(128, 64, 0);

            int borderRadius = 15;
            int borderSize = 3;

            using (GraphicsPath path = new GraphicsPath())
            using (Pen pen = new Pen(mauVien, borderSize))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);

                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Right - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Right - borderRadius, rect.Bottom - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseAllFigures();

                e.Graphics.DrawPath(pen, path);
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        void LoadChartNhanVien()
        {
            chartNhanVien.Series.Clear();
            chartNhanVien.ChartAreas.Clear();
            chartNhanVien.Titles.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "Hiệu suất nhân viên";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;

            chartNhanVien.Titles.Add(title);

            // ===== CHART AREA =====
            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -30;
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Title = "Số lượng / Doanh thu (triệu)";
            chartNhanVien.ChartAreas.Add(area);

            // ===== SERIES =====
            Series seriesHoaDon = new Series("Số hóa đơn");
            seriesHoaDon.ChartType = SeriesChartType.Column;
            seriesHoaDon.IsValueShownAsLabel = true;
            seriesHoaDon.IsXValueIndexed = true;

            Series seriesDoanhThu = new Series("Doanh thu (triệu)");
            seriesDoanhThu.ChartType = SeriesChartType.Column;
            seriesDoanhThu.IsValueShownAsLabel = true;
            seriesDoanhThu.IsXValueIndexed = true;

            seriesHoaDon.IsValueShownAsLabel = true;
            seriesHoaDon.LabelForeColor = Color.Black;
            seriesHoaDon.SmartLabelStyle.Enabled = true;
            seriesHoaDon.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes;

            seriesDoanhThu.IsValueShownAsLabel = true;
            seriesDoanhThu.LabelForeColor = Color.Black;
            seriesDoanhThu.SmartLabelStyle.Enabled = true;
            seriesDoanhThu.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes;

            chartNhanVien.Series.Add(seriesHoaDon);
            chartNhanVien.Series.Add(seriesDoanhThu);

            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;

            switch (cboThoiGian2.SelectedIndex)
            {
                case 0: // tháng này
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 1: // tháng trước
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 2: // 3 tháng
                    fromDate = DateTime.Today.AddMonths(-3);
                    break;

                case 3: // 1 năm
                    fromDate = DateTime.Today.AddYears(-1);
                    break;
            }
            // ===== DATA =====
            var data = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= fromDate
                         && h.NgayLap <= toDate)
                .GroupBy(h => new { h.NhanVienID, h.NhanVien.TenNhanVien })
                .Select(g => new
                {
                    TenNV = g.Key.TenNhanVien,
                    SoHoaDon = g.Count(),
                    DoanhThu = g.SelectMany(h => h.HoaDon_ChiTiet)
                                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0
                })
                .OrderByDescending(x => x.DoanhThu)
                .Take(5)
                .ToList();

            if (data.Count == 0)
            {
                seriesHoaDon.Points.AddXY("Không có dữ liệu", 0);
                seriesDoanhThu.Points.AddXY("Không có dữ liệu", 0);
                return;
            }

            // ===== ĐỔ DỮ LIỆU =====
            int index = 0;
            foreach (var nv in data)
            {
                double doanhThuTrieu = nv.DoanhThu / 1_000_000.0;

                seriesHoaDon.Points.AddXY(index, nv.SoHoaDon);
                seriesDoanhThu.Points.AddXY(index, doanhThuTrieu);

                // label tên
                seriesHoaDon.Points[index].AxisLabel = nv.TenNV;

                // label hiển thị đẹp
                seriesHoaDon.Points[index].Label = nv.SoHoaDon.ToString();
                seriesDoanhThu.Points[index].Label = doanhThuTrieu.ToString("0.#") + "tr";

                index++;
            }

            seriesHoaDon.Color = Color.FromArgb(139, 94, 60);
            seriesDoanhThu.Color = Color.FromArgb(200, 170, 140);

            seriesHoaDon["PointWidth"] = "0.35";
            seriesDoanhThu["PointWidth"] = "0.35";

            seriesHoaDon["PixelPointWidth"] = "30";
            seriesDoanhThu["PixelPointWidth"] = "30";
        }

        private void cboThoiGian2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartNhanVien();
        }
        void LoadChartTrangThaiTonKho()
        {
            chartTrangThaiTonKho.Series.Clear();
            chartTrangThaiTonKho.ChartAreas.Clear();
            chartTrangThaiTonKho.Legends.Clear();
            chartTrangThaiTonKho.Titles.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "Trạng thái tồn kho";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;

            chartTrangThaiTonKho.Titles.Add(title);

            // ===== LEGEND =====
            Legend legend = new Legend();
            legend.Docking = Docking.Left;
            legend.Alignment = StringAlignment.Near;

            chartTrangThaiTonKho.Legends.Add(legend);

            // ===== CHART AREA =====
            ChartArea area = new ChartArea();
            area.Position = new ElementPosition(35, 20, 60, 60);

            chartTrangThaiTonKho.ChartAreas.Add(area);

            // ===== SERIES =====
            Series series = new Series("Tồn kho");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.Label = "#PERCENT{P0}";
            series.LegendText = "#VALX";

            chartTrangThaiTonKho.Series.Add(series);

            // ===== PHÂN LOẠI =====
            int hetHang = context.SanPham.Count(sp => sp.SoLuong == 0);
            int sapHet = context.SanPham.Count(sp => sp.SoLuong > 0 && sp.SoLuong <= 5);
            int conHang = context.SanPham.Count(sp => sp.SoLuong > 5);

            // ===== ADD DATA =====
            series.Points.AddXY("Hết hàng", hetHang);
            series.Points.AddXY("Sắp hết", sapHet);
            series.Points.AddXY("Còn hàng", conHang);

            // ===== MÀU VINTAGE =====
            Color[] colors = new Color[]
            {
                Color.FromArgb(180, 80, 80),    // đỏ nâu (hết hàng)
                Color.FromArgb(220, 170, 80),   // vàng nâu (sắp hết)
                Color.FromArgb(120, 160, 100)   // xanh vintage (còn hàng)
            };

            for (int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].Color = colors[i];
            }

            // ===== TOOLTIP =====
            series.ToolTip = "#VALX: #VALY sản phẩm";
        }
        void LoadTongTonKho()
        {
            int tongTonKho = context.SanPham
                .Sum(sp => (int?)sp.SoLuong) ?? 0;

            labelTongTonKho.Text = tongTonKho.ToString("N0");
        }
        void LoadChartTrangThaiTonKho2()
        {
            chartTrangThaiTonKho2.Series.Clear();
            chartTrangThaiTonKho2.ChartAreas.Clear();
            chartTrangThaiTonKho2.Legends.Clear();
            chartTrangThaiTonKho2.Titles.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;

            chartTrangThaiTonKho2.Titles.Add(title);

            // ===== CHART AREA =====
            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Title = "Số sản phẩm";

            chartTrangThaiTonKho2.ChartAreas.Add(area);

            // ===== SERIES =====
            Series series = new Series("Tồn kho");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            // 🔥 QUAN TRỌNG: tránh dính cột
            series.IsXValueIndexed = true;
            series["PointWidth"] = "0.5"; // độ rộng cột (0.3 - 0.6 là đẹp)

            chartTrangThaiTonKho2.Series.Add(series);

            // ===== DATA =====
            int hetHang = context.SanPham.Count(sp => sp.SoLuong == 0);
            int sapHet = context.SanPham.Count(sp => sp.SoLuong > 0 && sp.SoLuong <= 5);
            int conHang = context.SanPham.Count(sp => sp.SoLuong > 5);

            series.Points.AddXY("Hết hàng", hetHang);
            series.Points.AddXY("Sắp hết", sapHet);
            series.Points.AddXY("Còn hàng", conHang);

            // ===== MÀU =====
            Color[] colors = {
                Color.FromArgb(180, 80, 80),
                Color.FromArgb(220, 170, 80),
                Color.FromArgb(120, 160, 100)
            };

            for (int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].Color = colors[i];
            }

            // ===== TOOLTIP =====
            series.ToolTip = "#VALX: #VALY sản phẩm";

            // ===== TRÁNH NULL =====
            if (hetHang + sapHet + conHang == 0)
            {
                series.Points.Clear();
                series.Points.AddXY("Không có dữ liệu", 0);
            }
        }
        void LoadChartLoaiSanPham()
        {
            chartLoaiSanPham.Series.Clear();
            chartLoaiSanPham.ChartAreas.Clear();
            chartLoaiSanPham.Legends.Clear();
            chartLoaiSanPham.Titles.Clear();

            // ===== TITLE (căn trái) =====
            Title title = new Title();
            title.Text = "Thống kê sản phẩm theo loại";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(128, 64, 0);
            title.Alignment = ContentAlignment.TopLeft;

            chartLoaiSanPham.Titles.Add(title);

            // ===== LEGEND (bên trái) =====
            Legend legend = new Legend();
            legend.Docking = Docking.Left;
            legend.Alignment = StringAlignment.Near;
            legend.LegendStyle = LegendStyle.Column;

            chartLoaiSanPham.Legends.Add(legend);

            // ===== CHART AREA (pie sang phải) =====
            ChartArea area = new ChartArea();
            area.Position = new ElementPosition(20, 25, 60, 80);

            chartLoaiSanPham.ChartAreas.Add(area);

            Series series = new Series("Loại sản phẩm");
            series.ChartType = SeriesChartType.Doughnut;
            series.IsValueShownAsLabel = true;
            series.Label = "#PERCENT{P0}";
            series.LegendText = "#VALX";

            chartLoaiSanPham.Series.Add(series);
            Color[] vintageColors = new Color[]
            {
                Color.FromArgb(101, 67, 33),
                Color.FromArgb(139, 94, 60),
                Color.FromArgb(160, 120, 90),
                Color.FromArgb(210, 180, 140),
                Color.FromArgb(222, 184, 135),
                Color.FromArgb(245, 222, 179)
            };

            // ===== DATA =====
            var data = context.LoaiSanPham
                .Select(l => new
                {
                    TenLoai = l.TenLoai,
                    SoLuong = l.SanPham.Count()
                })
                .ToList();

            foreach (var item in data)
            {
                series.Points.AddXY(item.TenLoai, item.SoLuong);
            }
            int i = 0;
            foreach (var point in series.Points)
            {
                point.Color = vintageColors[i % vintageColors.Length];
                i++;
            }

            // ===== STYLE =====
            series.ToolTip = "#VALX: #VALY sản phẩm";
        }

        private void cboThoiGian3_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDoanhThuTheoLoai();
        }
        void LoadChartDoanhThuTheoLoai()
        {
            chartDoanhThuTheoLoai.Series.Clear();
            chartDoanhThuTheoLoai.ChartAreas.Clear();
            chartDoanhThuTheoLoai.Legends.Clear();
            chartDoanhThuTheoLoai.Titles.Clear();

            Title title = new Title();
            title.Text = "Doanh thu theo loại sản phẩm";
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.ForeColor = mauChu;
            title.Alignment = ContentAlignment.TopLeft;

            chartDoanhThuTheoLoai.Titles.Add(title);

            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Angle = -30;

            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.LabelStyle.Format = "N0";

            chartDoanhThuTheoLoai.ChartAreas.Add(area);

            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.Label = "#VALY{N0}";
            series.IsXValueIndexed = true;
            series["PointWidth"] = "0.5";

            chartDoanhThuTheoLoai.Series.Add(series);

            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;

            switch (cboThoiGian3.SelectedIndex)
            {
                case 0:
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 1:
                    fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case 2:
                    fromDate = DateTime.Today.AddMonths(-3);
                    break;

                case 3:
                    fromDate = DateTime.Today.AddYears(-1);
                    break;
            }

            // ===== QUERY =====
            var data = context.HoaDon
                .Where(h => h.TrangThai == 1
                         && h.NgayLap >= fromDate
                         && h.NgayLap <= toDate)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .GroupBy(ct => ct.SanPham.LoaiSanPham.TenLoai)
                .Select(g => new
                {
                    TenLoai = g.Key,
                    DoanhThu = g.Sum(x => (int?)x.SoLuong * x.DonGia) ?? 0
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToList();

            if (data.Count == 0)
            {
                series.Points.AddXY("Không có dữ liệu", 0);
                return;
            }

            // ===== ADD DATA =====
            foreach (var item in data)
            {
                series.Points.AddXY(item.TenLoai, item.DoanhThu);
            }

            // ===== MÀU VINTAGE =====
            Color[] colors = new Color[]
            {
                Color.FromArgb(101, 67, 33),
                Color.FromArgb(139, 94, 60),
                Color.FromArgb(160, 120, 90),
                Color.FromArgb(210, 180, 140),
                Color.FromArgb(222, 184, 135),
                Color.FromArgb(245, 222, 179)
            };

            for (int i = 0; i < series.Points.Count; i++)
            {
                series.Points[i].Color = colors[i % colors.Length];
            }

            // ===== TOOLTIP =====
            series.ToolTip = "#VALX: #VALY{N0} VNĐ";
        }
        void XuatExcel(string tenFile, DataTable table, string tieuDe)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";
            save.FileName = tenFile + ".xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Data");

                    int row = 1;

                    // ===== TITLE =====
                    ws.Cell(row, 1).Value = tieuDe;
                    ws.Range(row, 1, row, table.Columns.Count).Merge();
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    ws.Cell(row, 1).Style.Font.FontSize = 16;
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    row += 2;

                    // ===== HEADER =====
                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        ws.Cell(row, i + 1).Value = table.Columns[i].ColumnName;
                    }

                    ws.Range(row, 1, row, table.Columns.Count).Style.Font.Bold = true;
                    ws.Range(row, 1, row, table.Columns.Count).Style.Fill.BackgroundColor = XLColor.LightGray;

                    row++;

                    // ===== DATA =====
                    foreach (DataRow r in table.Rows)
                    {
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            ws.Cell(row, i + 1).Value = r[i]?.ToString();
                        }
                        row++;
                    }

                    ws.Columns().AdjustToContents();

                    wb.SaveAs(save.FileName);
                }
            }
        }
        private void btnXuat1_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            // ===== CỘT =====
            table.Columns.Add("Nội dung");
            table.Columns.Add("Giá trị");

            DateTime now = DateTime.Now;

            DateTime dauThang = new DateTime(now.Year, now.Month, 1);
            DateTime cuoiThang = dauThang.AddMonths(1);

            DateTime dauThangTruoc = dauThang.AddMonths(-1);

            // ===== DOANH THU =====
            var thangNay = context.HoaDon
                .Where(h => h.TrangThai == 1 && h.NgayLap >= dauThang && h.NgayLap < cuoiThang)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            var thangTruoc = context.HoaDon
                .Where(h => h.TrangThai == 1 && h.NgayLap >= dauThangTruoc && h.NgayLap < dauThang)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            // ===== % TĂNG =====
            double phanTram = 0;
            if (thangTruoc == 0)
                phanTram = thangNay > 0 ? 100 : 0;
            else
                phanTram = ((double)(thangNay - thangTruoc) / thangTruoc) * 100;

            // ===== HÓA ĐƠN =====
            var query = context.HoaDon
                .Where(h => h.TrangThai == 1 && h.NgayLap >= dauThang && h.NgayLap < cuoiThang);

            int tongHoaDon = query.Count();

            var tongTien = query
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            double trungBinh = tongHoaDon > 0 ? (double)tongTien / tongHoaDon : 0;

            //TỔNG QUAN
            table.Rows.Add("=== TỔNG QUAN ===", "");
            table.Rows.Add("Tổng doanh thu tháng", thangNay.ToString("N0") + " VNĐ");
            table.Rows.Add("So với tháng trước", (phanTram >= 0 ? "+" : "") + phanTram.ToString("0.##") + "%");
            table.Rows.Add("", "");

            //HÓA ĐƠN
            table.Rows.Add("=== HÓA ĐƠN ===", "");
            table.Rows.Add("Tổng hóa đơn", tongHoaDon);
            table.Rows.Add("Giá trị trung bình", trungBinh.ToString("N0") + " VNĐ/đơn");
            table.Rows.Add("", "");

            //DOANH THU THEO NGÀY
            table.Rows.Add("=== DOANH THU THEO NGÀY ===", "");

            var data = context.HoaDon
                .Where(h => h.TrangThai == 1)
                .SelectMany(h => h.HoaDon_ChiTiet, (h, ct) => new
                {
                    Ngay = h.NgayLap.Date,
                    Tien = ct.SoLuong * ct.DonGia
                })
                .ToList()
                .GroupBy(x => x.Ngay)
                .Select(g => new
                {
                    Ngay = g.Key,
                    Tong = g.Sum(x => x.Tien)
                });

            foreach (var item in data)
            {
                table.Rows.Add(item.Ngay.ToString("dd/MM/yyyy"), item.Tong);
            }

            XuatExcel("ThongKe_DoanhThu", table, "THỐNG KÊ DOANH THU");
        }

        private void btnXuat2_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Sản phẩm");
            table.Columns.Add("Số lượng bán");

            var data = context.HoaDon
                .Where(h => h.TrangThai == 1)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .GroupBy(x => x.SanPham.TenSanPham)
                .Select(g => new
                {
                    Ten = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong)
                });

            foreach (var item in data)
            {
                table.Rows.Add(item.Ten, item.SoLuong);
            }

            XuatExcel("ThongKe_SanPham", table, "TOP SẢN PHẨM");
        }

        private void btnXuat3_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Nhân viên");
            table.Columns.Add("Số hóa đơn");
            table.Columns.Add("Doanh thu");

            var data = context.HoaDon
                .Where(h => h.TrangThai == 1)
                .GroupBy(h => h.NhanVien.TenNhanVien)
                .Select(g => new
                {
                    Ten = g.Key,
                    SoHD = g.Count(),
                    DoanhThu = g.SelectMany(x => x.HoaDon_ChiTiet)
                                .Sum(x => x.SoLuong * x.DonGia)
                });

            foreach (var item in data)
            {
                table.Rows.Add(item.Ten, item.SoHD, item.DoanhThu);
            }

            XuatExcel("ThongKe_NhanVien", table, "HIỆU SUẤT NHÂN VIÊN");
        }
        private void btnXuat4_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Sản phẩm");
            table.Columns.Add("Tồn kho");

            var data = context.SanPham.ToList();

            int hetHang = data.Count(sp => sp.SoLuong == 0);
            int sapHet = data.Count(sp => sp.SoLuong > 0 && sp.SoLuong <= 5);
            int conHang = data.Count(sp => sp.SoLuong > 5);

            table.Rows.Add("=== TỔNG QUAN ===", "");
            table.Rows.Add("Hết hàng", hetHang);
            table.Rows.Add("Sắp hết", sapHet);
            table.Rows.Add("Còn hàng", conHang);
            table.Rows.Add("", "");

            foreach (var sp in data)
            {
                table.Rows.Add(sp.TenSanPham, sp.SoLuong);
            }

            XuatExcel("ThongKe_TonKho", table, "TỒN KHO SẢN PHẨM");
        }
        private void btnXuat5_Click(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Loại");
            table.Columns.Add("Số sản phẩm");
            table.Columns.Add("Doanh thu"); // thêm cột

            var data = context.LoaiSanPham
                .Select(l => new
                {
                    Ten = l.TenLoai,
                    SoLuong = l.SanPham.Count(),

                    DoanhThu = l.SanPham
                        .SelectMany(sp => sp.HoaDon_ChiTiet)
                        .Where(ct => ct.HoaDon.TrangThai == 1)
                        .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0
                })
                .ToList();
            foreach (var item in data)
            {
                table.Rows.Add(
                    item.Ten,
                    item.SoLuong,
                    item.DoanhThu
                );
            }
            XuatExcel("ThongKe_LoaiSanPham", table, "THỐNG KÊ LOẠI SẢN PHẨM");
        }
    }
}
