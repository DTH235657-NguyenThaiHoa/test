using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Vintage.Data;
using BC = BCrypt.Net.BCrypt;

namespace Vintage
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        QLVintageDContext context = new QLVintageDContext();
        Color mauChu = Color.FromArgb(128, 64, 0);
        frmLoaiSanPham loaiSanPham = null;
        frmHangSanXuat hangSanXuat = null;
        frmSanPham sanPham = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmDangNhap dangNhap = null;
        FrmPhieuNhap phieuNhap = null;
        frmThongKe thongKe = null;

        string hoVaTenNhanVien = "";
        public string TenNhanVienDangNhap { get; set; }
        public NhanVien NhanVienDangNhap { get; set; }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            var result = dangNhap.ShowDialog();

            // ❗ Nếu không đăng nhập mà thoát → tắt app luôn
            if (result != DialogResult.OK)
            {
                Application.Exit();
                return;
            }

            string tenDangNhap = dangNhap.txtTenDangNhap.Text;
            string matKhau = dangNhap.txtMatKhau.Text;

            if (tenDangNhap.Trim() == "")
            {
                MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dangNhap.txtTenDangNhap.Focus();
                goto LamLai;
            }
            else if (matKhau.Trim() == "")
            {
                MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dangNhap.txtMatKhau.Focus();
                goto LamLai;
            }

            var nhanVien = context.NhanVien.SingleOrDefault(r => r.TenDangNhap == tenDangNhap);

            if (nhanVien == null)
            {
                MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dangNhap.txtTenDangNhap.Focus();
                goto LamLai;
            }

            // ===== CHECK PASSWORD =====
            bool dungMatKhau = false;

            if (nhanVien.MatKhau.StartsWith("$2"))
            {
                dungMatKhau = BC.Verify(matKhau, nhanVien.MatKhau);
            }
            else
            {
                if (matKhau == nhanVien.MatKhau)
                {
                    nhanVien.MatKhau = BC.HashPassword(matKhau);
                    context.SaveChanges();
                    dungMatKhau = true;
                }
            }

            if (!dungMatKhau)
            {
                MessageBox.Show("Mật khẩu không chính xác!");
                goto LamLai;
            }

            hoVaTenNhanVien = nhanVien.TenNhanVien;
            TenNhanVienDangNhap = nhanVien.TenNhanVien;
            NhanVienDangNhap = nhanVien;

            if (nhanVien.QuyenHan == 2)
                QuyenQuanLy();
            else
                QuyenNhanVien();
        }
        public void ChuaDangNhap()
        {
            NguoiDangNhap.Text = "Chưa đăng nhập.";
            LinkDangXuat.Visible = false;
        }
        public void QuyenQuanLy()
        {
            NguoiDangNhap.Text = hoVaTenNhanVien;
            LinkDangXuat.Visible = true;
        }
        public void QuyenNhanVien()
        {
            NguoiDangNhap.Text = hoVaTenNhanVien;
            LinkDangXuat.Visible = true;
        }
        private bool LaAdmin()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 3;
        }
        private bool LaNVBanHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 1;
        }
        private bool LaNVNhapHang()
        {
            return NhanVienDangNhap != null && NhanVienDangNhap.QuyenHan == 2;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
            SetupDashboard();
            chartDoanhThu.Paint += ChartDoanhThu_Paint;
            LoadChartDoanhThuTheoGio();
        }
        private void btnSanPham_Click(object sender, EventArgs e)
        {
            if (sanPham == null || sanPham.IsDisposed)
            {
                sanPham = new frmSanPham();
                sanPham.NhanVienDangNhap = NhanVienDangNhap;
                sanPham.Show();
            }
            else
                sanPham.Activate();
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                khachHang = new frmKhachHang();
                khachHang.NhanVienDangNhap = NhanVienDangNhap;
                khachHang.Show();
            }
            else
                khachHang.Activate();
        }
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.NhanVienDangNhap = NhanVienDangNhap;
                nhanVien.Show();
            }
            else
                nhanVien.Activate();
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            if (LaNVNhapHang())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                hoaDon = new frmHoaDon();
                hoaDon.NhanVienDangNhap = NhanVienDangNhap;
                hoaDon.Show();
            }
            else
                hoaDon.Activate();
        }

        private void LinkDangXuat_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }

            this.Hide();
            DangNhap();

            this.Show();
        }


        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            if (LaNVBanHang())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (phieuNhap == null || phieuNhap.IsDisposed)
            {
                phieuNhap = new FrmPhieuNhap();
                phieuNhap.NhanVienDangNhap = NhanVienDangNhap;
                phieuNhap.Show();
            }
            else
                phieuNhap.Activate();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!LaAdmin())
            {
                MessageBox.Show("Bạn không có quyền truy cập!",
                                "Phân quyền",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            if (thongKe == null || thongKe.IsDisposed)
            {
                thongKe = new frmThongKe();
                thongKe.Show();
            }
            else
                thongKe.Activate();
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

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
        void CenterIcon(IconPictureBox icon, Panel panel)
        {
            icon.Location = new Point(
            (panel.Width - icon.Width) / 2,
            20
            );
        }
        void SetupDashboard()
        {
            iconDoanhThu = new IconPictureBox();
            iconDoanhThu.IconChar = IconChar.MoneyBill;
            iconDoanhThu.IconColor = Color.FromArgb(139, 94, 60);
            iconDoanhThu.IconSize = 64;
            iconDoanhThu.Size = new Size(64, 64);

            panelDoanhThu.Controls.Add(iconDoanhThu);
            iconDoanhThu.BringToFront();
            CenterIcon(iconDoanhThu, panelDoanhThu);
            panelDoanhThu.Resize += (s, e) => CenterIcon(iconDoanhThu, panelDoanhThu);

            iconDonHang = new IconPictureBox();
            iconDonHang.IconChar = IconChar.ShoppingCart;
            iconDonHang.IconColor = Color.FromArgb(139, 94, 60);
            iconDonHang.IconSize = 64;
            iconDonHang.Size = new Size(64, 64);

            panelDonHang.Controls.Add(iconDonHang);
            iconDonHang.BringToFront();
            CenterIcon(iconDonHang, panelDonHang);
            panelDonHang.Resize += (s, e) => CenterIcon(iconDonHang, panelDonHang);

            iconTonKho = new IconPictureBox();
            iconTonKho.IconChar = IconChar.Box;
            iconTonKho.IconColor = Color.FromArgb(139, 94, 60);
            iconTonKho.IconSize = 64;
            iconTonKho.Size = new Size(64, 64);

            panelTonKho.Controls.Add(iconTonKho);
            iconTonKho.BringToFront();
            CenterIcon(iconTonKho, panelTonKho);
            panelTonKho.Resize += (s, e) => CenterIcon(iconTonKho, panelTonKho);

            panelDoanhThu.BackColor = Color.White;
            panelDonHang.BackColor = Color.White;
            panelTonKho.BackColor = Color.White;

            Color c = mauChu;

            lblTitleDoanhThu.ForeColor = c;
            lblValueDoanhThu.ForeColor = c;
            lblTitleDonHang.ForeColor = c;
            lblValueDonHang.ForeColor = c;
            lblTitleTonKho.ForeColor = c;
            lblValueTonKho.ForeColor = c;
            lblValueDoanhThu.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblValueDonHang.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblValueTonKho.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblValueDoanhThu.TextAlign = ContentAlignment.MiddleCenter;
            lblValueDonHang.TextAlign = ContentAlignment.MiddleCenter;
            lblValueTonKho.TextAlign = ContentAlignment.MiddleCenter;
            BoGocPanel(panelDoanhThu, 15);
            BoGocPanel(panelDonHang, 15);
            BoGocPanel(panelTonKho, 15);
            panelDoanhThu.Paint += VeBorderPanel;
            panelDonHang.Paint += VeBorderPanel;
            panelTonKho.Paint += VeBorderPanel;

            DateTime today = DateTime.Today;

            // ===== DOANH THU HÔM NAY =====
            var doanhThu = context.HoaDon
                .Where(h => h.TrangThai == 1 && h.NgayLap.Date == today)
                .SelectMany(h => h.HoaDon_ChiTiet)
                .Sum(ct => (int?)ct.SoLuong * ct.DonGia) ?? 0;

            // ===== ĐƠN HÀNG HÔM NAY =====
            int soDon = context.HoaDon
                .Count(h => h.NgayLap.Date == today);



            // ===== SẢN PHẨM SẮP HẾT =====
            int tonKho = context.SanPham
                .Count(sp => sp.SoLuong <= 5);

            lblValueDoanhThu.Text = doanhThu.ToString("N0") + " VNĐ";
            lblValueDonHang.Text = soDon.ToString();
            lblValueTonKho.Text = tonKho.ToString();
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
        void LoadChartDoanhThuTheoGio()
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas.Clear();
            chartDoanhThu.Legends.Clear();
            chartDoanhThu.Titles.Clear();

            // ===== TITLE =====
            Title title = new Title();
            title.Text = "Tỷ lệ doanh thu theo ca (hôm nay)";
            title.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(128, 64, 0);
            title.Alignment = ContentAlignment.TopLeft;

            chartDoanhThu.Titles.Add(title);

            // ===== LEGEND =====
            Legend legend = new Legend();
            legend.Docking = Docking.Left;
            legend.Alignment = StringAlignment.Near;
            legend.LegendStyle = LegendStyle.Column;
            legend.Font = new Font("Segoe UI", 11);

            chartDoanhThu.Legends.Add(legend);

            ChartArea area = new ChartArea();
            area.Position = new ElementPosition(45, 14, 60, 80);

            chartDoanhThu.ChartAreas.Add(area);

            // ===== SERIES =====
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Doughnut;
            series.IsValueShownAsLabel = true;
            series.Label = "#PERCENT{P0}";
            series.Font = new Font("Segoe UI", 10);
            series.LegendText = "#VALX";

            chartDoanhThu.Series.Add(series);

            DateTime today = DateTime.Today;

            // ===== QUERY DATA =====
            var data = context.HoaDon
                .Where(h => h.TrangThai == 1 && h.NgayLap.Date == today)
                .SelectMany(h => h.HoaDon_ChiTiet, (h, ct) => new
                {
                    Gio = h.NgayLap.Hour,
                    Tien = ct.SoLuong * ct.DonGia
                })
                .ToList();

            // ===== TÍNH THEO CA =====
            decimal sang = data.Where(x => x.Gio < 8).Sum(x => x.Tien);
            decimal chieu = data.Where(x => x.Gio >= 8 && x.Gio < 16).Sum(x => x.Tien);
            decimal toi = data.Where(x => x.Gio >= 16).Sum(x => x.Tien);

            series.Points.AddXY("Ca sáng", sang);
            series.Points.AddXY("Ca chiều", chieu);
            series.Points.AddXY("Ca tối", toi);

            // ===== MÀU VINTAGE =====
            series.Points[0].Color = Color.FromArgb(200, 170, 140); // sáng
            series.Points[1].Color = Color.FromArgb(139, 94, 60);   // chiều
            series.Points[2].Color = Color.FromArgb(101, 67, 33);   // tối

            // ===== TOOLTIP =====
            series.ToolTip = "#VALX: #VALY{N0} VNĐ";
        }
        private void ChartDoanhThu_Paint(object sender, PaintEventArgs e)
        {
            Chart chart = sender as Chart;

            Color mauVien = Color.FromArgb(139, 94, 60); // màu vintage của bạn
            int doDay = 4;

            using (Pen pen = new Pen(mauVien, doDay))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int x = chart.Width - doDay; // sát bên phải
                e.Graphics.DrawLine(pen, x, 0, x, chart.Height);
            }
        }
        private void panelTonKho_Paint(object sender, PaintEventArgs e){}
    }
}
