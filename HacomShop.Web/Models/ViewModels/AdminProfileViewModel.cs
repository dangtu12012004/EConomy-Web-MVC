namespace HacomShop.Web.Models.ViewModels
{
    public class AdminProfileViewModel
    {
        public string? Username { get; set; }
        public string? FullName { get; set; }

        // KIỂM TRA KỸ: Tên phải là RoleName (viết hoa chữ R và N)
        public string? RoleName { get; set; }

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
}