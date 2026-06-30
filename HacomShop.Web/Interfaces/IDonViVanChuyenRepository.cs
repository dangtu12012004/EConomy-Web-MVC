using HacomShop.Web.Models;
using HacomShop.Web.Common;
namespace HacomShop.Web.Interfaces
{
    public interface IDonViVanChuyenRepository
    {
        Task<IEnumerable<DonViVanChuyen>> GetAllAsync();
        Task<DonViVanChuyen> GetByIdAsync(int id);
        Task<bool> CreateAsync(DonViVanChuyen dvvc);
        Task<bool> UpdateAsync(DonViVanChuyen dvvc);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HasPendingDeliveriesAsync(int dvvcId);
        Task<IEnumerable<DonViVanChuyen>> SearchAsync(string term, bool? status);
    }
}
