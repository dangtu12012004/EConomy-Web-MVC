using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class PhuongThucThanhToan
    {
        [Key]
        public int MaPhuongThuc { get; set; }

        [Required]
        public string TenPhuongThuc { get; set; } 

        public string MoTa { get; set; }

        public bool TrangThai { get; set; } = true;
    }
}