using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly HacomDbContext _context;

        public PermissionRepository(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<List<QuyenHeThong>> GetAllPermissionsAsync() =>
            await _context.QuyenHeThongs.ToListAsync();

        public async Task<List<PhanQuyen>> GetAssignmentsAsync() =>
            await _context.PhanQuyens.ToListAsync();

        public async Task UpdateRolePermissionsAsync(List<PhanQuyen> assignments)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var roleIdsToUpdate = assignments.Select(a => a.RoleId).Distinct().ToList();
                    var oldAssignments = await _context.PhanQuyens
                                                       .Where(pq => roleIdsToUpdate.Contains(pq.RoleId))
                                                       .ToListAsync();

                    _context.PhanQuyens.RemoveRange(oldAssignments);

                    if (assignments.Any())
                    {
                        await _context.PhanQuyens.AddRangeAsync(assignments);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task RemovePermissionsByRoleIdAsync(string roleId)
        {
            var related = _context.PhanQuyens.Where(pq => pq.RoleId == roleId);
            _context.PhanQuyens.RemoveRange(related);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsPermissionAssignedAsync(int permissionId)
        {
            // Kiểm tra trong bảng trung gian PhanQuyen xem chức năng này đã được giao cho nhóm nào chưa
            return await _context.PhanQuyens.AnyAsync(pq => pq.QuyenId == permissionId);
        }

        public async Task<bool> IsRoleAssignedToAnyUserAsync(string roleName)
        {
            // Kiểm tra trong bảng liên kết của Identity (AspNetUserRoles) thông qua UserManager hoặc DbContext trực tiếp
            return await _context.UserRoles.AnyAsync(ur => _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == roleName));
        }

        // ==========================================
        // CÁC HÀM QUẢN LÝ CHỨC NĂNG (QUYỀN HỆ THỐNG)
        // ==========================================

        public async Task<bool> CheckMaQuyenExistsAsync(string maQuyen, int? excludeId = null)
        {
            var query = _context.QuyenHeThongs.AsQueryable();
            if (excludeId.HasValue)
            {
                query = query.Where(q => q.Id != excludeId.Value);
            }
            return await query.AnyAsync(q => q.MaQuyen == maQuyen.Trim());
        }

        public async Task AddPermissionAsync(QuyenHeThong permission)
        {
            _context.QuyenHeThongs.Add(permission);
            await _context.SaveChangesAsync();
        }

        public async Task<QuyenHeThong?> GetPermissionByIdAsync(int id)
        {
            return await _context.QuyenHeThongs.FindAsync(id);
        }

        public async Task UpdatePermissionAsync(QuyenHeThong permission)
        {
            _context.Update(permission);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePermissionAsync(QuyenHeThong permission)
        {
            // Tự động dọn dẹp bảng trung gian trước khi xóa quyền
            var related = _context.PhanQuyens.Where(pq => pq.QuyenId == permission.Id);
            _context.PhanQuyens.RemoveRange(related);

            _context.QuyenHeThongs.Remove(permission);
            await _context.SaveChangesAsync();
        }
    }
}