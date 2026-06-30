using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface INhaCungCapRepository
    {
        void Add(NhaCungCap nhaCungCap);
        void Update(NhaCungCap nhaCungCap);
        void Delete(string id);
        bool CheckExists(string maNhaCungCap);
        PageResult<NhaCungCap> GetPaging(string searchString, int page, int pageSize);
    }
}