using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class DonHang
    {
        [Key]
        public int MaDonHang { get; set; }

        // Liên kết với tài khoản người dùng (Identity dùng kiểu string cho Id)
        public string UserId { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        public string TenNguoiNhan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string SDTNhan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DiaChiNhan { get; set; }
        public string DiaChiChiTiet { get; set; } // Số nhà, tên đường
        public int ProvinceID { get; set; }
        public int DistrictID { get; set; }
        public decimal PhiShip { get; set; }

        // Thông tin khuyến mãi
        public string? MaKhuyenMai { get; set; }

        public decimal TongTienHang { get; set; }
        public decimal SoTienGiam { get; set; }
        public decimal ThanhTien { get; set; }

        // Trạng thái: 0: Chờ xử lý, 1: Đã duyệt, 2: Đang giao, 3: Hoàn thành, 4: Đã hủy
        public int TrangThai { get; set; }
        [StringLength(255)]
        public string? NhanVienXuLy { get; set; } // Lưu tên nhân viên đã duyệt/hủy đơn

        public DateTime? NgayXuLy { get; set; } // Lưu thời gian xử lý

        // Khai báo mối quan hệ (Navigation Properties)
        [ForeignKey("UserId")]
        public AppUserModel User { get; set; }

        [ForeignKey("MaKhuyenMai")]
        public KhuyenMai? KhuyenMai { get; set; }
        public int MaPhuongThuc { get; set; }

        [ForeignKey("MaPhuongThuc")]
        public PhuongThucThanhToan PhuongThucThanhToan { get; set; }
        public DateTime? NgayHoanThanh { get; set; }

        // Một đơn hàng có nhiều chi tiết sản phẩm
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}