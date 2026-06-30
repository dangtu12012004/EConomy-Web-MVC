using HacomShop.Web.Common;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IKhoRepository
    {
        void Add(Kho kho);
        void Update(Kho kho);
        void Delete(string id);
        PageResult<Kho> GetPaging(string searchString, int page, int pageSize);
        // Bổ sung hàm kiểm tra trùng mã
        bool CheckExists(string maKho);
    }
}