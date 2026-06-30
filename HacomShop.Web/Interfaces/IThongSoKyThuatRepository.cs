using HacomShop.Web.Models;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IThongSoKyThuatRepository
    {
        IEnumerable<ThongSoKyThuat> GetBySanPham(string maSanPham);
        void UpdateSpecs(string maSanPham, List<ThongSoKyThuat> specs); // Cập nhật hàng loạt thông số
        void Add(ThongSoKyThuat spec);
        void Delete(int id);
    }
}