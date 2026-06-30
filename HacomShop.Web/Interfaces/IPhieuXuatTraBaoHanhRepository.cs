using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IPhieuXuatTraBaoHanhRepository
    {
        PhieuXuatTraBaoHanh PreparePhieuXuatTra(string maPhieuTiepNhan, string maNhanVien);

        bool TaoPhieuXuatTra(PhieuXuatTraBaoHanh model);

        PhieuXuatTraBaoHanh LayChiTietPhieu(string maPhieuXuatTra);
        PageResult<PhieuXuatTraBaoHanh> GetPaging(string searchString, int page, int pageSize);
    }
}