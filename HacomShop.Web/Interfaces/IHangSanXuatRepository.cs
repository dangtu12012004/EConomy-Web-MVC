using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IHangSanXuatRepository
    {
        bool CheckExists(string maHang);
        void Add(HangSanXuat hangSanXuat);
        void Update(HangSanXuat hangSanXuat);
        void Delete(string id);
        PageResult<HangSanXuat> GetPaging(string searchString, int page, int pageSize);
    }
}