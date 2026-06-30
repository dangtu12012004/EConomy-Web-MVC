using HacomShop.Web.Common;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IThanhLyRepository
    {
        List<SanPhamThanhLyViewModel> LayDanhSachHangLoiHong();

        void TaoPhieuThanhLy(PhieuThanhLy model, string currentUsername);

        PageResult<PhieuThanhLy> GetPaging(int page, int pageSize);

        PhieuThanhLy GetById(string id);
    }
}