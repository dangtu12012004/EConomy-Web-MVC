using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class DonViVanChuyen
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên đơn vị không được để trống")]
        [Display(Name = "Tên đơn vị vận chuyển")]
        public string TenDonVi { get; set; } // Giao Hàng Nhanh, Viettel Post, SPX...

        [Display(Name = "Số điện thoại liên hệ")]
        public string SoDienThoai { get; set; }

        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; } = true;

        // Navigation property (Nếu cần liên kết từ PhieuGiaoHang)
        public virtual ICollection<PhieuGiaoHang> PhieuGiaoHangs { get; set; }
    }
}