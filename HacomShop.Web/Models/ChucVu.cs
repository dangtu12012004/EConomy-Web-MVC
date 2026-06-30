using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class ChucVu
    {
        [Key]
        [Required(ErrorMessage = "Mã chức vụ không được để trống")]
        [StringLength(50)]
        public string MaChucVu { get; set; }

        [Required(ErrorMessage = "Tên chức vụ không được để trống")]
        [StringLength(100)]
        public string TenChucVu { get; set; }
        public ICollection<NhanVien>? NhanViens { get; set; }
    }
}