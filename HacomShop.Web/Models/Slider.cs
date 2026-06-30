namespace HacomShop.Web.Models
{
    public class Slider
    {
        public int Id { get; set; }
        public string? TieuDe { get; set; } // Ví dụ: GIÁ SIÊU SỐC
        public string? MoTa { get; set; }   // Ví dụ: Build PC siêu dễ...
        public string? HinhAnh { get; set; } // Tên file ảnh trong wwwroot
        public string? LinkLienKet { get; set; } // Khi click vào banner sẽ nhảy đi đâu
        public int ThuTu { get; set; }      // Số thứ tự hiển thị
        public bool HienThi { get; set; }   // Trạng thái ẩn/hiện
    }
}
