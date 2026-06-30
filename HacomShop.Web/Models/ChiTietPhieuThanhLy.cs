using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietPhieuThanhLy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaPhieuThanhLy { get; set; }
        [ForeignKey("MaPhieuThanhLy")]
        public virtual PhieuThanhLy PhieuThanhLy { get; set; }

        [Required]
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Giá thanh lý không được để trống.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá thanh lý không được phép là số âm.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaThanhLy { get; set; }

        public decimal ThanhTien => SoLuong * GiaThanhLy;
        [StringLength(500)]
        public string? DanhSachSerialThanhLy { get; set; }
    }
}