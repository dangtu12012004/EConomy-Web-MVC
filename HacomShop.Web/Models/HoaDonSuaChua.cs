using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class HoaDonSuaChua
    {
        [Key]
        [StringLength(20)]
        public string MaHoaDon { get; set; } // VD: HDS050520261234

        [Required]
        [StringLength(50)]
        public string MaPhieuSuaChua { get; set; } // Nối trực tiếp vào Phiếu Sửa Chữa

        [Required]
        [StringLength(50)]
        public string MaNhanVien { get; set; } // Nhân viên thu ngân

        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public int TrangThaiThanhToan { get; set; } = 1; // 1: Đã thanh toán

        // --- Navigation Properties ---
        [ForeignKey("MaPhieuSuaChua")]
        public virtual PhieuSuaChuaDichVu PhieuSuaChua { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        public virtual ICollection<ChiTietHoaDonSuaChua> ChiTietHoaDons { get; set; }

        public HoaDonSuaChua()
        {
            ChiTietHoaDons = new HashSet<ChiTietHoaDonSuaChua>();
        }
    }
}