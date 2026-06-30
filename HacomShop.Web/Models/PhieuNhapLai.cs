using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuNhapLai
    {
        [Key]
        public string MaPhieuNhapLai { get; set; } 
        public DateTime NgayLapPhieu { get; set; } = DateTime.Now;

        [Required]
        public string MaNhanVien { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã đơn hàng gốc")]
        public int MaDonHang { get; set; }

        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }

        public decimal TongTienHoanTra { get; set; } 
        public string GhiChu { get; set; }
        public int TrangThai { get; set; } // 1: Hoàn tất, 2: Đã hủy

        [ForeignKey("MaNhanVien")]
        public NhanVien NhanVien { get; set; }
        [ForeignKey("MaDonHang")]
        public DonHang DonHang { get; set; }
        public ICollection<ChiTietNhapLai> ChiTietNhapLais { get; set; }
    }
}