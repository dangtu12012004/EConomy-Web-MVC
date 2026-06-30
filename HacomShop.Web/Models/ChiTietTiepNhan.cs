using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietTiepNhan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaPhieuTiepNhan { get; set; }
        [ForeignKey("MaPhieuTiepNhan")]
        public virtual PhieuTiepNhan PhieuTiepNhan { get; set; }

        [Required, StringLength(50)]
        public string Serial { get; set; } // Mã Serial thực tế của sản phẩm mang đến

        [Required]
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }

        [StringLength(255)]
        public string TinhTrangBanDau { get; set; } // VD: Sọc màn hình, Không lên nguồn...

    }
}