using HacomShop.Web.Models;
using static HacomShop.Web.Models.Location;

namespace HacomShop.Web.Interfaces
{
    public interface IGHNRepository
    {
        // Lấy danh sách Tỉnh/Thành
        Task<List<Province>> GetProvinces();
        Task<List<District>> GetDistricts(int provinceCode);
    }
}