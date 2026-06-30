using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models.ViewModels
{
    public class CreateUserViewModel
    {
        public string? MaNhanVien { get; set; }
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        // Thêm = string.Empty để khởi tạo giá trị mặc định, tránh lỗi Non-nullable
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")] // Bổ sung thêm cho hợp lý
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")] // Bổ sung thêm để chặt chẽ
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quyền")]
        public string SelectedRole { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng chọn chức vụ nghiệp vụ")]
        public string SelectedChucVu { get; set; } = string.Empty;
    }
}