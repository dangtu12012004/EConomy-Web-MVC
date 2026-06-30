using HacomShop.Web.Models;
using HacomShop.Web.Common;

namespace HacomShop.Web.Interfaces
{
    public interface IHoaDonRepository
    {
        // Hàm tự động chuyển đổi từ Đơn Hàng sang Hóa Đơn
        HoaDon TaoHoaDonTuDonHang(int maDonHang, string maNhanVienLap);
        HoaDon GetById(string maHoaDon);
        PageResult<HoaDon> GetPaging(string searchString, int page, int pageSize);
    }
}