using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IHoaDonSuaChuaRepository
    {
        HoaDonSuaChua TaoHoaDonTuPhieuSua(string maPhieu, string maNhanVien);
        HoaDonSuaChua GetById(string maHoaDon);
    }
}