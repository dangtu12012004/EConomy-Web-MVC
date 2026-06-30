using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace HacomShop.Web.Models
{
    public class DonViTinh
    {
        [Key]
        public int MaDonViTinh { get; set; } 

        [Required(ErrorMessage = "Tên đơn vị tính không được để trống")]
        [StringLength(50)]
        public string TenDonViTinh { get; set; }

        public ICollection<SanPham> SanPhams { get; set; }
    }
}
