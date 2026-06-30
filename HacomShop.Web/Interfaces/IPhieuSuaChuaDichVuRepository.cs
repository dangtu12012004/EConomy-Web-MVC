using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IPhieuSuaChuaDichVuRepository
    {
        bool TaoPhieu(PhieuSuaChuaDichVu model);
        PageResult<PhieuSuaChuaDichVu> GetPaging(string searchString, int page, int pageSize);
        PhieuSuaChuaDichVu GetById(string id);
        bool ThemChiTietBaoGia(ChiTietSuaChuaDichVu chiTiet);
        bool XoaChiTietBaoGia(int idChiTiet);
        bool CapNhatTrangThai(string idPhieu, int trangThaiMoi);
    }
}