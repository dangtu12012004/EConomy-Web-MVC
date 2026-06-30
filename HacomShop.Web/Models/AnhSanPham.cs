using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class AnhSanPham
    {
        [Key]
        public int Id { get; set; }
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }
        public string DuongDan { get; set; }
    }
}
