using HacomShop.Web.Common;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;

namespace HacomShop.Web.Interfaces
{
    public interface IPhieuNhapKhoRepository
    {
        string TaoPhieuNhap(PhieuNhapViewModel model, string maNhanVien);
        PageResult<PhieuNhapKho> GetPaging(string searchString, string maKho, int page, int pageSize);
        PhieuNhapKho GetDetails(string maPhieuNhap);
        List<NhaCungCap> LayDanhSachNhaCungCap();
        List<Kho> LayDanhSachKho();
        object LayDanhSachSanPhamRanhGioi();
    }
}