using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Bổ sung thư viện này

namespace HacomShop.Web.Models.ViewModels
{
    public class ChiTietPhieuNhapViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn sản phẩm cần nhập.")]
        public string MaSanPham { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống.")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập phải là số nguyên lớn hơn 0.")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Đơn giá không được để trống.")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá nhập không được phép là số âm.")]
        public decimal DonGia { get; set; }

        public List<string> SerialNumbers { get; set; } = new List<string>();
    }

    public class PhieuNhapViewModel
    {
        public string MaPhieuNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Nhà Cung Cấp.")]
        public string MaNhaCungCap { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Kho để nhập hàng.")]
        public string MaKho { get; set; }

        public string MaNhanVien { get; set; }
        public string GhiChu { get; set; }

        [Required(ErrorMessage = "Phiếu nhập phải có ít nhất 1 sản phẩm.")]
        public List<ChiTietPhieuNhapViewModel> ChiTiet { get; set; } = new List<ChiTietPhieuNhapViewModel>();
    }
}