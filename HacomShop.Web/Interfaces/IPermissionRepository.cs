using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface IPermissionRepository
    {
        // 1. Quản lý phân quyền (Ma trận)
        Task<List<QuyenHeThong>> GetAllPermissionsAsync();
        Task<List<PhanQuyen>> GetAssignmentsAsync();
        Task UpdateRolePermissionsAsync(List<PhanQuyen> assignments);
        Task RemovePermissionsByRoleIdAsync(string roleId); // Dọn dẹp trước khi xóa Role
                                                            // Kiểm tra xem mã chức năng (id) có đang nằm trong bảng phân quyền của Role nào không
        Task<bool> IsPermissionAssignedAsync(int permissionId);

        // Kiểm tra xem Nhóm quyền (roleName) có nhân viên nào đang nắm giữ không
        Task<bool> IsRoleAssignedToAnyUserAsync(string roleName);
        // 2. Quản lý Chức năng (Dòng)
        Task<bool> CheckMaQuyenExistsAsync(string maQuyen, int? excludeId = null);
        Task AddPermissionAsync(QuyenHeThong permission);
        Task<QuyenHeThong?> GetPermissionByIdAsync(int id);
        Task UpdatePermissionAsync(QuyenHeThong permission);
        Task DeletePermissionAsync(QuyenHeThong permission);
    }
}