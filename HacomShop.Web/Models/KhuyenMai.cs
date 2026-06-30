using System.ComponentModel.DataAnnotations;

namespace HacomShop.Web.Models
{
    public class KhuyenMai
    {
        [Key]
        public string MaKhuyenMai { get; set; } // Ví dụ: HACOM500K, FREESHIP...

        public string TenChuongTrinh { get; set; }

        public decimal SoTienGiam { get; set; } // Trừ thẳng tiền cho dễ tính toán

        public int SoLuongGioiHan { get; set; } // Tổng số lượng mã phát ra
        public int SoLuongDaDung { get; set; } // Số mã đã bị khách xài

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public bool KichHoat { get; set; } = true; // Bật/Tắt mã thủ công

    }
}