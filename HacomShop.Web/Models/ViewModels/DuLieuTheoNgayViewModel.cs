namespace HacomShop.Web.ViewModels
{
    public class DuLieuTheoNgayViewModel
    {
        public DateTime NgayRaw { get; set; }
        public string Ngay { get; set; } // Định dạng hiển thị dạng "dd/MM"
        public decimal DoanhThu { get; set; }
        public decimal LoiNhuan { get; set; }
    }
}
