using HacomShop.Web.Models;
using HacomShop.Web.Common;

namespace HacomShop.Web.Interfaces
{
    public interface IPhieuXuatKhoRepository
    {
        PhieuXuatKho PreparePhieuXuatKho(int maDonHang, string maNhanVienKho); 
        PhieuXuatKho LuuPhieuXuatMoi(PhieuXuatKho phieuXuat); 

        PageResult<PhieuXuatKho> GetPaging(string searchString, int page, int pageSize);

        PhieuXuatKho GetById(string maPhieuXuat);
    }
}