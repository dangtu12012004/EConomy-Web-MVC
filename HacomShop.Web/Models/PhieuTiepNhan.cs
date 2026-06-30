using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuTiepNhan
    {
        [Key]
        [StringLength(50)]
        public string MaPhieuTiepNhan { get; set; }

        public DateTime NgayTiepNhan { get; set; } = DateTime.Now;

        [Required]
        public string MaNhanVien { get; set; }
        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        public int HinhThucXuLy { get; set; }

        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [StringLength(100, ErrorMessage = "Tên khách hàng quá dài")]
        public string TenKhachHang { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại phải bao gồm đúng 10 chữ số")]
        public string SoDienThoai { get; set; }

        [StringLength(255)]
        public string DiaChi { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        public int TrangThai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ít nhất 1 sản phẩm cần tiếp nhận!")]
        public virtual ICollection<ChiTietTiepNhan> ChiTietTiepNhans { get; set; } = new List<ChiTietTiepNhan>();

        public virtual PhieuXuatTraBaoHanh? PhieuXuatTraBaoHanh { get; set; }
    }
}