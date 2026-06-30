using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class DanhGiaSanPham
    {
        [Key]
        public int Id { get; set; }
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham? SanPham { get; set; }
        public string HoTen { get; set; }
        public int Sao { get; set; } // 1-5 sao
        public string NoiDung { get; set; }
        public DateTime NgayDanhGia { get; set; } = DateTime.Now;
        public string? PhanHoiCuaShop { get; set; }
        public DateTime? NgayPhanHoi { get; set; }
    }
}
