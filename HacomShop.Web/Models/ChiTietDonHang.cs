using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietDonHang
    {
        [Key]
        public int MaChiTiet { get; set; }

        public int MaDonHang { get; set; }

        public string MaSanPham { get; set; }

        public int SoLuong { get; set; }

        // Lưu giá tại thời điểm mua (đề phòng sau này sản phẩm tăng/giảm giá)
        public decimal DonGia { get; set; }

        [ForeignKey("MaDonHang")]
        public DonHang DonHang { get; set; }

        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }
    }
}