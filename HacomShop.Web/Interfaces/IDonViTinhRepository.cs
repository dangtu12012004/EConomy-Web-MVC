using HacomShop.Web.Models;
using HacomShop.Web.Common;
namespace HacomShop.Web.Interfaces
{
    public interface IDonViTinhRepository
    {
        void Add(DonViTinh donViTinh);
        void Update(DonViTinh donViTinh);
        void Delete(int id);
        PageResult<DonViTinh> GetPaging(string searchString, int page, int pageSize);
    }
}
