using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietHoaDonSuaChua
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string MaHoaDon { get; set; }

        [Required]
        [StringLength(255)]
        public string TenHangMuc { get; set; } // Bê nguyên tên hạng mục sửa chữa sang

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaHoaDon")]
        public virtual HoaDonSuaChua HoaDonSuaChua { get; set; }
    }
}