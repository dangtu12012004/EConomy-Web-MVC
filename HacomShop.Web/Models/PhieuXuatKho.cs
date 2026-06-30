using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuXuatKho
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuXuat { get; set; } // Ví dụ: XK1812250640

        [Required]
        public int MaDonHang { get; set; } // Liên kết tới "Mã Yêu Cầu Xuất Kho: DH..."

        public DateTime NgayXuat { get; set; } = DateTime.Now;

        // --- BÊN XUẤT ---
        [Required]
        public string MaKho { get; set; } 

        [Required]
        public string MaNhanVien { get; set; } 

        public string? HinhThucThanhToan { get; set; } 
        public string? LyDoXuat { get; set; }
        public string? GhiChu { get; set; }

        // --- BÊN NHẬN ---
        [StringLength(255)]
        public string? TenDoanhNghiep { get; set; } 

        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        public string HoTenNguoiNhan { get; set; } 

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string SoDienThoai { get; set; }

        [Required]
        public string DiaChiNhan { get; set; } 

        public string? GiaoHang { get; set; } 

        // --- Navigation Properties ---
        [ForeignKey("MaDonHang")]
        public virtual DonHang DonHang { get; set; }

        [ForeignKey("MaKho")]
        public virtual Kho Kho { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        public virtual ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; } = new List<ChiTietPhieuXuat>();
    }
}