using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class NhanVien
    {
        [Key]
        [Required(ErrorMessage = "Mã nhân viên không được để trống")]
        [StringLength(50)]
        public string MaNhanVien { get; set; }

        [Required(ErrorMessage = "Tên nhân viên không được để trống")]
        [StringLength(100)]
        public string TenNhanVien { get; set; }

        [StringLength(255)]
        public string DiaChi { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chức vụ")]
        public string MaChucVu { get; set; }

        [ForeignKey("MaChucVu")]
        public ChucVu ChucVu { get; set; }
        public string? Email { get; set; }
    }
}