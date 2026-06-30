using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IKhuyenMaiRepository
    {
        IEnumerable<KhuyenMai> GetAll();
        KhuyenMai GetById(string maKhuyenMai);
        void Add(KhuyenMai khuyenMai);
        void Update(KhuyenMai khuyenMai);
        void Delete(string maKhuyenMai);

        PageResult<KhuyenMai> GetPaging(string searchString, string maKhuyenMai, int page, int pageSize);

    }
}
