using HacomShop.Web.Models;
using HacomShop.Web.Common;

namespace HacomShop.Web.Interfaces
{
    public interface ILoaiSanPhamRepository
    {
        void Add(LoaiSanPham loaiSanPham);
        void Update(LoaiSanPham loaiSanPham);
        void Delete(int id);
        // Dùng chung cơ chế phân trang đã tạo
        PageResult<LoaiSanPham> GetPaging(string searchString, int page, int pageSize);
    }
}