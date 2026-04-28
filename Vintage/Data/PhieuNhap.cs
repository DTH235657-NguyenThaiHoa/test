using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vintage.Data
{
    public class PhieuNhap
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public int HangSanXuatID { get; set; }
        public DateTime NgayNhap { get; set; }
        public int TrangThai { get; set; }

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual HangSanXuat HangSanXuat { get; set; } = null!;

        public virtual ObservableCollection<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; set; } = new();

        public string TrangThaiText
        {
            get
            {
                return TrangThai == 1 ? "Đã nhập" : "Đã huỷ";
            }
        }
    }

    [NotMapped]
    public class DanhSachPhieuNhap
    {
        public int ID { get; set; }

        public int NhanVienID { get; set; }
        public string HoVaTenNhanVien { get; set; } // Hiển thị

        public int HangSanXuatID { get; set; }
        public string TenHangSanXuat { get; set; } // Hiển thị

        public DateTime NgayNhap { get; set; }

        public string? XemChiTiet { get; set; } // Button/View

        public int TrangThai { get; set; }
        public string TrangThaiText { get; set; }
    }
}