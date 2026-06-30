using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietPhieuXuat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaPhieuXuat { get; set; }

        [Required]
        public string MaSanPham { get; set; }

        public int SoLuong { get; set; } 

        [StringLength(50)]
        public string? ThoiGianBaoHanh { get; set; } // Cột Thời gian BH (VD: 36 Tháng, 0 tháng)

        [StringLength(255)]
        public string? GhiChu { get; set; } // Cột Ghi chú

        // --- Navigation Properties ---
        [ForeignKey("MaPhieuXuat")]
        public virtual PhieuXuatKho PhieuXuatKho { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }
        [StringLength(500)]
        public string? SoSerial { get; set; } 
    }
}