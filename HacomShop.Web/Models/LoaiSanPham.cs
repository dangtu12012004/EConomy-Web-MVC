using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class LoaiSanPham
    {
        [Key]
        public int MaLoaiSanPham { get; set; }

        [Required(ErrorMessage = "Tên loại sản phẩm không được để trống")]
        [StringLength(150)]
        public string TenLoaiSanPham { get; set; }

        [Required]
        public int MaDanhMuc { get; set; }

        [ForeignKey("MaDanhMuc")]
        public DanhMuc DanhMuc { get; set; }

        public ICollection<SanPham> SanPhams { get; set; }
    }
}