using System;

namespace HacomShop.Web.ViewModels
{
    public class NhanVienUserViewModel
    {
        public string Id { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;

        public string ChucVu { get; set; } = null!;

        public string QuyenHeThong { get; set; } = null!;
        public bool LockoutEnabled { get; set; }
    }
}