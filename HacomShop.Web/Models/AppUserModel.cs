using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Models
{
    public class AppUserModel : IdentityUser
    {
        public string? Address { get; set; }
        public string? FullName { get; set; }
        public string? RoleId { get; set; }
        public int? ProvinceID { get; set; }
        public int? DistrictID { get; set; }

    }
}
