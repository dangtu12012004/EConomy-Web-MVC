using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Repositories
{
    public class NhanVienRepository : INhanVienRepository
    {
        private readonly HacomDbContext _context;

        public NhanVienRepository(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<List<ChucVu>> GetAllChucVuAsync()
        {
            return await _context.ChucVus.ToListAsync();
        }

        public async Task<List<NhanVien>> GetAllWithChucVuAsync()
        {
            return await _context.NhanViens.Include(s => s.ChucVu).ToListAsync();
        }

        public async Task<NhanVien?> GetByMaNhanVienAsync(string maNhanVien)
        {
            return await _context.NhanViens
                .Include(s => s.ChucVu)
                .FirstOrDefaultAsync(s => s.MaNhanVien == maNhanVien);
        }

        public async Task<NhanVien?> GetByEmailOrPhoneAsync(string email, string phone)
        {
            return await _context.NhanViens
                .FirstOrDefaultAsync(nv => nv.Email == email || nv.SoDienThoai == phone);
        }

        public async Task AddAsync(NhanVien nhanVien)
        {
            _context.NhanViens.Add(nhanVien);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(NhanVien nhanVien)
        {
            _context.NhanViens.Update(nhanVien);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(NhanVien nhanVien)
        {
            _context.NhanViens.Remove(nhanVien);
            await _context.SaveChangesAsync();
        }

        public PageResult<NhanVien> GetPaging(string searchString, string? maChucVu, int page, int pageSize)
        {
            var query = _context.NhanViens.Include(s => s.ChucVu).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.MaNhanVien.Contains(searchString)
                                      || s.TenNhanVien.Contains(searchString)
                                      || s.SoDienThoai.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(maChucVu))
            {
                query = query.Where(s => s.MaChucVu == maChucVu);
            }

            query = query.OrderBy(s => s.MaNhanVien);
            return query.ToPageResult(page, pageSize);
        }
    }
}