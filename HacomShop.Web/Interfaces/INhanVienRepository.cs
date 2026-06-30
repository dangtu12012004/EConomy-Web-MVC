using HacomShop.Web.Common;
using HacomShop.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HacomShop.Web.Interfaces
{
    public interface INhanVienRepository
    {
        Task<List<ChucVu>> GetAllChucVuAsync();
        Task<List<NhanVien>> GetAllWithChucVuAsync();
        Task<NhanVien?> GetByMaNhanVienAsync(string maNhanVien);
        Task<NhanVien?> GetByEmailOrPhoneAsync(string email, string phone);
        Task AddAsync(NhanVien nhanVien);
        Task UpdateAsync(NhanVien nhanVien);
        Task DeleteAsync(NhanVien nhanVien);
        PageResult<NhanVien> GetPaging(string searchString, string? maChucVu, int page, int pageSize);
    }
}