using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class DanhMuc
    {
        [Key]
        public int MaDanhMuc { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100)]
        public string TenDanhMuc { get; set; }

        public ICollection<LoaiSanPham> LoaiSanPhams { get; set; }
    }
}