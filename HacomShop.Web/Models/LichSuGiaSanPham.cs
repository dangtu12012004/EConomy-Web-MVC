using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class LichSuGiaSanPham
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaSanPham { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham? SanPham { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaCu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaMoi { get; set; }

        public DateTime NgayThayDoi { get; set; } = DateTime.Now;

        // Lưu tên tài khoản hoặc UserId của người thực hiện sửa
        public string? NguoiThayDoi { get; set; }
    }
}