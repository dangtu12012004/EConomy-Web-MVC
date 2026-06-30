using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietNhapLai
    {
        public int Id { get; set; }
        public string MaPhieuNhapLai { get; set; }
        public string MaSanPham { get; set; }
        public string SoSerial { get; set; }

        public decimal DonGiaTrenHoaDon { get; set; } // Giá lúc khách mua
        public DateTime NgayMua { get; set; }
        public int SoNgaySuDung { get; set; } // Tính từ ngày mua đến nay
        public double PhanTramKhauHao { get; set; } // 10%, 15%, 20%
        public decimal SoTienHoanTra { get; set; } // Giá gốc - phí khấu hao

        [ForeignKey("MaPhieuNhapLai")]
        public PhieuNhapLai PhieuNhapLai { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }
    }
}