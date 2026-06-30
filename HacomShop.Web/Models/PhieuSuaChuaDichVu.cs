using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuSuaChuaDichVu
    {
        [Key]
        [StringLength(50)]
        public string MaPhieuSuaChua { get; set; }

        // --- THÔNG TIN KHÁCH HÀNG ---
        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(100, ErrorMessage = "Tên khách hàng quá dài")]
        public string TenKhachHang { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại phải bao gồm đúng 10 chữ số")]
        public string SoDienThoai { get; set; }

        // --- THÔNG TIN THIẾT BỊ & LÝ DO ---
        [Required(ErrorMessage = "Vui lòng nhập tên thiết bị")]
        [StringLength(255)]
        public string TenThietBi { get; set; }

        [StringLength(100)]
        public string Serial { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do lập phiếu / mô tả tình trạng lỗi")]
        [StringLength(500)]
        public string LyDoLapPhieu { get; set; }

        // --- THÔNG TIN NGHIỆP VỤ ---
        [Required]
        [StringLength(50)]
        public string MaNhanVien { get; set; }

        public DateTime NgayLapPhieu { get; set; }

        public int TrangThai { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTienDuKien { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        public virtual ICollection<ChiTietSuaChuaDichVu> ChiTietSuaChuas { get; set; }

        public PhieuSuaChuaDichVu()
        {
            ChiTietSuaChuas = new HashSet<ChiTietSuaChuaDichVu>();
        }
    }
}