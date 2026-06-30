using HacomShop.Web.Models;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IAnhSanPhamRepository
    {
        IEnumerable<AnhSanPham> GetBySanPham(string maSanPham);
        void Add(AnhSanPham anh);
        void Delete(int id);
    }
}