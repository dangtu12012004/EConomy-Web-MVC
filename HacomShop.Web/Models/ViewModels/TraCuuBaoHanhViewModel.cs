using System;

namespace HacomShop.Web.Models.ViewModels
{
    public class TraCuuBaoHanhViewModel
    {
        public string MaSanPham { get; set; } 
        public string TenSanPham { get; set; }
        public string SoSerial { get; set; }

        public DateTime NgayMua { get; set; }
        public DateTime? NgayNhanHang { get; set; }
        public int SoThangBaoHanh { get; set; }

        public DateTime NgayTinhBaoHanh => NgayNhanHang ?? NgayMua;

        public DateTime NgayHetHan => NgayTinhBaoHanh.AddMonths(SoThangBaoHanh);

        public bool ConBaoHanh => DateTime.Now.Date <= NgayHetHan.Date;


        public string MaPhieuXuat { get; set; }
        public string HoTenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
    }
}