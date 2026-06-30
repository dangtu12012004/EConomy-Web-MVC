using HacomShop.Web.Models;
using HacomShop.Web.Common;
namespace HacomShop.Web.Interfaces
{
    public interface IDanhMucRepository
    {
        void Add(DanhMuc danhMuc);
        void Update(DanhMuc danhMuc);
        void Delete(int id);
        PageResult<DanhMuc> GetPaging(string searchString, int page, int pageSize);
    }
}
