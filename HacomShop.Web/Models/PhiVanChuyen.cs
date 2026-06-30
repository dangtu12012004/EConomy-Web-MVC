using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class PhiVanChuyen
    {
        [Key]
        public int Id { get; set; }
        public int ProvinceID { get; set; } 
        public string TenTinh { get; set; }
        public decimal PhiShip { get; set; }
    }
}
