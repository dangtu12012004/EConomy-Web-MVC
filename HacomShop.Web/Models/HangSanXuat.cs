using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class HangSanXuat
    {
        [Key]
        [Required(ErrorMessage = "Mã hãng không được để trống")]
        [StringLength(100)]
        public string MaHang { get; set; }

        [Required(ErrorMessage = "Tên hãng không được để trống")]
        [StringLength(100)]
        public string TenHang { get; set; }

        // Một hãng có thể có nhiều sản phẩm
        public ICollection<SanPham> SanPhams { get; set; }
    }
}