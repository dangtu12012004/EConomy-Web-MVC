namespace HacomShop.Web.Models.ViewModels
{
    public class CustomerViewModel
    {
        public string Id { get; set; } = null!;
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool LockoutEnabled { get; set; } 
    }
}