using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietKiemKe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaPhieuKiemKe { get; set; }
        [ForeignKey("MaPhieuKiemKe")]
        public virtual PhieuKiemKe PhieuKiemKe { get; set; }

        [Required]
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }

        public int SoLuongHeThong { get; set; }

        // MỚI: Bắt buộc nhập và không được là số âm
        [Required(ErrorMessage = "Số lượng thực tế không được để trống.")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng kiểm kê thực tế không được phép là số âm.")]
        public int SoLuongThucTe { get; set; }

        public int DoLech => SoLuongThucTe - SoLuongHeThong;

        [StringLength(255, ErrorMessage = "Lý do lệch không được vượt quá 255 ký tự.")]
        public string? LyDoLech { get; set; }
        [StringLength(500)]
        public string? DanhSachSerialLoi { get; set; }
    }
}