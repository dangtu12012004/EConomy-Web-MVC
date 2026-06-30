using HacomShop.Web.Models;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Interfaces
{
    public interface ITiepNhanBaoHanhRepository
    {
        List<SanPham> LayDanhSachSanPham();
        IQueryable<PhieuTiepNhan> LayDanhSachPhieuTiepNhan(string searchString, int? status, int? hinhThuc);
        bool ThemPhieuTiepNhan(PhieuTiepNhan phieu);
        string LayMaSanPhamTuSerial(string serial);
        PhieuTiepNhan LayChiTietPhieu(string maPhieu);
    }
}