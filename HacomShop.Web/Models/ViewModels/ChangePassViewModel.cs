using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.ViewModels
{
    public class ChangePassViewModel
    {
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required]
        public string Token { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Mật khẩu tối thiểu 8 ký tự, gồm ít nhất 1 chữ hoa, 1 thường, 1 số và 1 ký tự đặc biệt")]
        public string New_Password { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("New_Password", ErrorMessage = "Mật khẩu xác nhận không khớp, vui lòng kiểm tra lại")]
        public string Confirm_NewPass { get; set; }
    }
}