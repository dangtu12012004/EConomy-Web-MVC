using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class Contact
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; }
        [Required(ErrorMessage = "Email không được để trống"), EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string SoDienThoai { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string NoiDung { get; set; }
        public DateTime NgayGui { get; set; } = DateTime.Now;
        public bool DaXuLy { get; set; } = false;
    }
}
