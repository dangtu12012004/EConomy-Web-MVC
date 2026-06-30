using HacomShop.Web.Models;
using HacomShop.Web.Common;
namespace HacomShop.Web.Interfaces
{
    public interface IChucVuRepository
    {
        void Add(ChucVu chucVu);
        void Update(ChucVu chucVu);
        void Delete(string id);
        PageResult<ChucVu> GetPaging(string searchString, int page, int pageSize);
    }
}
