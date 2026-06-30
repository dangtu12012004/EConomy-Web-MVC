using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuThanhLy
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuThanhLy { get; set; }

        public DateTime NgayThanhLy { get; set; } = DateTime.Now;

        [Required]
        public string MaNhanVien { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(500, ErrorMessage = "Lý do thanh lý không được vượt quá 500 ký tự.")]
        public string? LyDoThanhLy { get; set; }

        [StringLength(255, ErrorMessage = "Tên người mua quá dài.")]
        public string? NguoiMua { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại phải bao gồm đúng 10 chữ số.")]
        public string? SoDienThoai { get; set; }

        [StringLength(500)]
        public string? DiaChi { get; set; }

        public virtual ICollection<ChiTietPhieuThanhLy> ChiTietPhieuThanhLys { get; set; } = new List<ChiTietPhieuThanhLy>();
    }
}