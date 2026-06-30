using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ThongSoKyThuat
    {
        [Key]
        public int Id { get; set; }
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }
        public string TenThongSo { get; set; } // VD: CPU
        public string GiaTri { get; set; }     // VD: Intel Core i9
    }
}
