using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string MaHoaDon { get; set; }

        [Required]
        public string MaSanPham { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; } // Giá lúc xuất hóa đơn

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        // --- Navigation Properties ---
        [ForeignKey("MaHoaDon")]
        public virtual HoaDon HoaDon { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }
    }
}