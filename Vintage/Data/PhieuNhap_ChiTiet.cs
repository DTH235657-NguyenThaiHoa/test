using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vintage.Data
{
    public class PhieuNhap_ChiTiet
    {
        public int ID { get; set; }

        public int PhieuNhapID { get; set; }
        public int SanPhamID { get; set; }

        public int SoLuong { get; set; }

        public virtual PhieuNhap PhieuNhap { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }

    [NotMapped]
    public class DanhSachPhieuNhap_ChiTiet
    {
        public int ID { get; set; }
        public int PhieuNhapID { get; set; }
        public int SanPhamID { get; set; }

        public string TenSanPham { get; set; } // Hiển thị

        public int SoLuong { get; set; }

    }
}