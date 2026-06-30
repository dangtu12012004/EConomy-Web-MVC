using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly HacomDbContext _context;

        public AccountRepository(UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager, HacomDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAndNhanVienAsync(CreateUserViewModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newUser = new AppUserModel
                {
                    UserName = model.Username,
                    Email = model.Email,
                    FullName = model.Username,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(newUser, model.Password);
                if (!result.Succeeded) return (false, result.Errors.Select(e => e.Description));

                if (!string.IsNullOrEmpty(model.SelectedRole))
                {
                    if (!await _roleManager.RoleExistsAsync(model.SelectedRole))
                        await _roleManager.CreateAsync(new IdentityRole(model.SelectedRole));

                    await _userManager.AddToRoleAsync(newUser, model.SelectedRole);
                }

                var nhanVienMoi = new NhanVien
                {
                    MaNhanVien = model.Username,
                    TenNhanVien = "Chưa cập nhật",
                    DiaChi = "Chưa cập nhật",
                    SoDienThoai = "Chưa cập nhật",
                    NgaySinh = DateTime.Now,
                    Email = model.Email,
                    MaChucVu = model.SelectedChucVu
                };

                _context.NhanViens.Add(nhanVienMoi);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return (true, Array.Empty<string>());
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, new[] { ex.InnerException?.Message ?? ex.Message });
            }
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> SyncProfileToNhanVienAsync(AppUserModel user, EditProfileViewModel model)
        {
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.Email = model.Email;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return (false, result.Errors.Select(e => e.Description));

            try
            {
                var nhanVienGoc = await _context.NhanViens.FirstOrDefaultAsync(nv => nv.MaNhanVien == user.UserName);
                if (nhanVienGoc != null)
                {
                    nhanVienGoc.TenNhanVien = model.FullName ?? "Chưa cập nhật";
                    nhanVienGoc.SoDienThoai = model.PhoneNumber ?? "Chưa cập nhật";
                    nhanVienGoc.DiaChi = model.Address ?? "Chưa cập nhật";
                    nhanVienGoc.Email = model.Email;

                    _context.NhanViens.Update(nhanVienGoc);
                    await _context.SaveChangesAsync();
                }
                return (true, Array.Empty<string>());
            }
            catch (Exception ex)
            {
                return (false, new[] { ex.InnerException?.Message ?? ex.Message });
            }
        }

        public async Task<List<IdentityRole>> GetManageableRolesAsync()
        {
            return await _roleManager.Roles
                .Where(r => r.Name != "Admin" && r.Name != "customer")
                .ToListAsync();
        }

        public async Task<(bool Succeeded, string Message)> CreateRoleAsync(string roleName)
        {
            if (await _roleManager.RoleExistsAsync(roleName.Trim()))
                return (false, "Tên chức vụ hệ thống này đã tồn tại!");

            await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
            return (true, "Đã lưu chức vụ hệ thống mới thành công!");
        }

        public async Task<(bool Succeeded, string Message)> DeleteRoleAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return (false, "Chức vụ này không tồn tại hoặc đã bị xóa trước đó.");

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            if (usersInRole.Any())
                return (false, $"Không thể xóa! Hiện đang có {usersInRole.Count} tài khoản đang giữ chức vụ '{role.Name}'. Vui lòng gỡ bỏ trước.");

            var result = await _roleManager.DeleteAsync(role);
            return result.Succeeded
                ? (true, $"Đã xóa thành công chức vụ '{role.Name}' khỏi hệ thống!")
                : (false, "Xóa thất bại do lỗi xử lý nội bộ từ ASP.NET Identity.");
        }
    }
}