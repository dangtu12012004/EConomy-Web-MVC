using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HacomShop.Web.Interfaces
{
    public interface IAccountRepository
    {
        // Xử lý tạo và đồng bộ tài khoản
        Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAndNhanVienAsync(CreateUserViewModel model);
        Task<(bool Succeeded, IEnumerable<string> Errors)> SyncProfileToNhanVienAsync(AppUserModel user, EditProfileViewModel model);

        // Xử lý nhóm quyền (Roles)
        Task<List<IdentityRole>> GetManageableRolesAsync();
        Task<(bool Succeeded, string Message)> CreateRoleAsync(string roleName);
        Task<(bool Succeeded, string Message)> DeleteRoleAsync(string id);
    }
}