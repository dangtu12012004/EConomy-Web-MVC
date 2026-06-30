namespace HacomShop.Web.Models
{
    public class GioHang
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string HinhAnh { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        // Thành tiền tự động tính
        public decimal ThanhTien => SoLuong * Gia;
    }
}