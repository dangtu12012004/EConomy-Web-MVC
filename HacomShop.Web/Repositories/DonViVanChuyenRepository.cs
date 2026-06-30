using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class DonViVanChuyenRepository : IDonViVanChuyenRepository
    {
        private readonly HacomDbContext _context;

        public DonViVanChuyenRepository(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DonViVanChuyen>> GetAllAsync()
        {
            return await _context.DonViVanChuyens.OrderByDescending(x => x.Id).ToListAsync();
        }

        public async Task<DonViVanChuyen> GetByIdAsync(int id)
        {
            return await _context.DonViVanChuyens.FindAsync(id);
        }

        public async Task<bool> CreateAsync(DonViVanChuyen dvvc)
        {
            _context.DonViVanChuyens.Add(dvvc);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(DonViVanChuyen dvvc)
        {
            _context.Entry(dvvc).State = EntityState.Modified;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.DonViVanChuyens.FindAsync(id);
            if (item == null) return false;

            // Kiểm tra ràng buộc: Nếu đã có phiếu giao hàng sử dụng DVVC này thì không cho xóa
            var isUsed = await _context.PhieuGiaoHangs.AnyAsync(p => p.MaDVVC == id);
            if (isUsed) return false;

            _context.DonViVanChuyens.Remove(item);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.DonViVanChuyens.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> HasPendingDeliveriesAsync(int dvvcId)
        {
            // Giả sử DonHang.TrangThai = 3 là "Hoàn thành"
            // Chúng ta tìm bất kỳ phiếu giao nào thuộc DVVC này mà đơn hàng chưa hoàn thành (< 3)
            return await _context.PhieuGiaoHangs
                .AnyAsync(p => p.MaDVVC == dvvcId && p.DonHang.TrangThai < 3);
        }
        public async Task<IEnumerable<DonViVanChuyen>> SearchAsync(string term, bool? status)
        {
            var query = _context.DonViVanChuyens.AsQueryable();

            // Tìm theo Tên hoặc Số điện thoại
            if (!string.IsNullOrEmpty(term))
            {
                term = term.ToLower();
                query = query.Where(x => x.TenDonVi.ToLower().Contains(term) ||
                                         x.SoDienThoai.Contains(term));
            }

            // Tìm theo Trạng thái (nếu có chọn)
            if (status.HasValue)
            {
                query = query.Where(x => x.IsActive == status.Value);
            }

            return await query.OrderByDescending(x => x.Id).ToListAsync();
        }
    }
}
