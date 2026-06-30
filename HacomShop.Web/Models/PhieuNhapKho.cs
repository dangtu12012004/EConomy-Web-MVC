using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuNhapKho
    {
        [Key]
        [StringLength(50)]
        public string MaPhieuNhap { get; set; } 

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; } 

        public string GhiChu { get; set; }

        [Required]
        public string MaNhaCungCap { get; set; }
        [ForeignKey("MaNhaCungCap")]
        public NhaCungCap NhaCungCap { get; set; }

        [Required]
        public string MaKho { get; set; }
        [ForeignKey("MaKho")]
        public Kho Kho { get; set; }

        [Required]
        public string MaNhanVien { get; set; } 
        [ForeignKey("MaNhanVien")]
        public NhanVien NhanVien { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}