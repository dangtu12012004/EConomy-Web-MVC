using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class SerialSanPham
    {
        [Key]
        [StringLength(100)]
        public string SoSerial { get; set; }

        [Required]
        public string MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }

        [Required]
        public string MaPhieuNhap { get; set; }
        [ForeignKey("MaPhieuNhap")]
        public PhieuNhapKho PhieuNhapKho { get; set; }

        // CHỈ GIỮ LẠI 1 LẦN KHAI BÁO NÀY

        // Trạng thái: 1 = Đang trong kho, 2 = Đã bán, 3 = Đang bảo hành, 4 = Hỏng/Lỗi
        public int TrangThai { get; set; } = 1;

        public DateTime NgayNhapKho { get; set; } = DateTime.Now;
        // Thêm trường này để biết Serial này đã bán cho Đơn hàng nào (Cho phép null vì lúc mới nhập kho chưa bán)
        public int? MaDonHang { get; set; }
        [ForeignKey("MaDonHang")]
        public DonHang? DonHang { get; set; }
        // Thêm trường này để C# map đúng với cột MaPhieuXuat dưới Database
        public string? MaPhieuXuat { get; set; }

        // Móc luôn khóa ngoại để sau này Entity Framework dễ dàng truy vấn chéo
        [ForeignKey("MaPhieuXuat")]
        public virtual PhieuXuatKho? PhieuXuatKho { get; set; }
        public string? SerialThucTe { get; set; }
    }
}