using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class HoaDon
    {
        [Key]
        [StringLength(20)]
        public string MaHoaDon { get; set; } // Ví dụ: HD0702260480

        [Required]
        public int MaDonHang { get; set; } // Liên kết chặt chẽ với Đơn Hàng gốc

        [Required]
        [StringLength(50)]
        public string MaNhanVien { get; set; } // Người thu ngân (Thu Ngân: Đạt - 9930)

        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTienHang { get; set; } // Lấy từ (Tổng tiền hàng)

        [Column(TypeName = "decimal(18,2)")]
        public decimal PhiVanChuyen { get; set; } // Lấy từ (Phí vận chuyển)

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongGiamTru { get; set; } // Lấy từ (Tổng giảm trừ)

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; } // Lấy từ (Số tiền cần thanh toán)

        // Trạng thái: 0: Chưa thanh toán, 1: Đã thanh toán
        public int TrangThaiThanhToan { get; set; } = 1;

        // --- Navigation Properties ---
        [ForeignKey("MaDonHang")]
        public virtual DonHang DonHang { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}