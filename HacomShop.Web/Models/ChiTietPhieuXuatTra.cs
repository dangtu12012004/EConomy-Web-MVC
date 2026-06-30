using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietPhieuXuatTra
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaPhieuXuatTra { get; set; }

        [Required]
        public string MaSanPhamCu { get; set; }
        public string SerialCu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm trả khách")]
        public string MaSanPhamMoi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã Serial mới")]
        public string SerialMoi { get; set; }

        public DateTime? NgayMua { get; set; }
        public string? MaPhieuNhap { get; set; }

        public string? LoaiDichVu { get; set; }
        public string? GhiChu { get; set; }

        [ForeignKey("MaPhieuXuatTra")]
        public virtual PhieuXuatTraBaoHanh PhieuXuatTraBaoHanh { get; set; }

        [ForeignKey("MaSanPhamCu")]
        public virtual SanPham SanPhamCu { get; set; }

        [ForeignKey("MaSanPhamMoi")]
        public virtual SanPham SanPhamMoi { get; set; }
    }
}