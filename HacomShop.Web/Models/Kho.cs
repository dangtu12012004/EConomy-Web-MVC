using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class Kho
    {
        [Key]
        [Required(ErrorMessage = "Vui lòng nhập Mã Kho!")]
        [StringLength(50, ErrorMessage = "Mã Kho không vượt quá 50 ký tự.")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Mã Kho viết liền không dấu, không khoảng trắng, không ký tự đặc biệt.")]
        public string MaKho { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Tên Kho!")]
        [StringLength(100, ErrorMessage = "Tên Kho không vượt quá 100 ký tự.")]
        public string TenKho { get; set; }
    }
}