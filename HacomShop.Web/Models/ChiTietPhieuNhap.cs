using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietPhieuNhap
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string MaPhieuNhap { get; set; }
        [ForeignKey("MaPhieuNhap")]
        public PhieuNhapKho PhieuNhapKho { get; set; }

        [Required]
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }

        public int SoLuong { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; } 
    }
}