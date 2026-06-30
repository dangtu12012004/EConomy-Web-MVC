using Microsoft.AspNetCore.Identity;

namespace HacomShop.Web.Models
{
    public class PhanQuyen
    {
        public string RoleId { get; set; }
        public int QuyenId { get; set; }

        // Navigation properties
        public virtual IdentityRole Role { get; set; }
        public virtual QuyenHeThong Quyen { get; set; }
    }
}
