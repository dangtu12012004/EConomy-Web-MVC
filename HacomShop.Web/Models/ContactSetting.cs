namespace HacomShop.Web.Models
{
    public class ContactSetting
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Hotline { get; set; }
        public string Email { get; set; }
        public string WorkingHours { get; set; }
        public string? GoogleMapUrl { get; set; }
    }
}
