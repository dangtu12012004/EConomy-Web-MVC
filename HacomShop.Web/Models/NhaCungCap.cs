using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HacomShop.Web.Models
{
    public class NhaCungCap
    {
        [Key]
        [Required(ErrorMessage = "Mã nhà cung cấp không được để trống")]
        [StringLength(50)]
        public string MaNhaCungCap { get; set; }

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        [StringLength(100)]
        public string TenNhaCungCap { get; set; }

        [StringLength(255)]
        public string DiaChi { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }

        
    }
}
