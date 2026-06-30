using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class PermissionController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IPermissionRepository _permissionRepo;

        public PermissionController(RoleManager<IdentityRole> roleManager, IPermissionRepository permissionRepo)
        {
            _roleManager = roleManager;
            _permissionRepo = permissionRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Permissions = await _permissionRepo.GetAllPermissionsAsync();
            ViewBag.Assignments = await _permissionRepo.GetAssignmentsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePermissions(List<string> selectedPermissions)
        {
            try
            {
                var newAssignments = new List<PhanQuyen>();
                if (selectedPermissions != null && selectedPermissions.Any())
                {
                    foreach (var item in selectedPermissions)
                    {
                        var split = item.Split(':');
                        if (split.Length == 2)
                        {
                            newAssignments.Add(new PhanQuyen
                            {
                                RoleId = split[0],
                                QuyenId = int.Parse(split[1])
                            });
                        }
                    }
                }

                await _permissionRepo.UpdateRolePermissionsAsync(newAssignments);
                TempData["Success"] = "Cập nhật phân quyền hệ thống thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePermission(string tenQuyen, string maQuyen)
        {
            if (string.IsNullOrWhiteSpace(tenQuyen) || string.IsNullOrWhiteSpace(maQuyen))
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin." });

            try
            {
                if (await _permissionRepo.CheckMaQuyenExistsAsync(maQuyen))
                    return Json(new { success = false, message = "Mã quyền này đã tồn tại!" });

                await _permissionRepo.AddPermissionAsync(new QuyenHeThong { TenQuyen = tenQuyen.Trim(), MaQuyen = maQuyen.Trim() });
                return Json(new { success = true, message = "Đã thêm chức năng mới!" });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> GetPermissionInfo(int id)
        {
            var p = await _permissionRepo.GetPermissionByIdAsync(id);
            if (p == null) return Json(new { success = false });
            return Json(new { success = true, tenQuyen = p.TenQuyen, maQuyen = p.MaQuyen });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPermission(int id, string tenQuyen, string maQuyen)
        {
            if (string.IsNullOrWhiteSpace(tenQuyen) || string.IsNullOrWhiteSpace(maQuyen))
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin." });

            try
            {
                var p = await _permissionRepo.GetPermissionByIdAsync(id);
                if (p == null) return Json(new { success = false, message = "Không tìm thấy chức năng." });

                if (await _permissionRepo.CheckMaQuyenExistsAsync(maQuyen, id))
                    return Json(new { success = false, message = "Mã quyền này bị trùng lặp với chức năng khác!" });

                p.TenQuyen = tenQuyen.Trim();
                p.MaQuyen = maQuyen.Trim();
                await _permissionRepo.UpdatePermissionAsync(p);

                return Json(new { success = true, message = "Cập nhật thành công!" });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePermission(int id)
        {
            try
            {
                var p = await _permissionRepo.GetPermissionByIdAsync(id);
                if (p == null) return Json(new { success = false, message = "Không tìm thấy chức năng." });

                if (await _permissionRepo.IsPermissionAssignedAsync(id))
                {
                    return Json(new { success = false, message = $"Không thể xóa! Chức năng [{p.TenQuyen}] hiện đang được cấu hình..." });
                }

                await _permissionRepo.DeletePermissionAsync(p);
                return Json(new { success = true, message = "Đã xóa chức năng khỏi hệ thống." });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return Json(new { success = false, message = "Vui lòng nhập tên Nhóm quyền." });
            try
            {
                if (await _roleManager.RoleExistsAsync(roleName.Trim()))
                    return Json(new { success = false, message = "Nhóm quyền đã tồn tại!" });

                var res = await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
                if (res.Succeeded) return Json(new { success = true, message = "Đã thêm nhóm quyền thành công!" });

                return Json(new { success = false, message = string.Join(", ", res.Errors.Select(x => x.Description)) });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> GetRoleInfo(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            return role == null ? Json(new { success = false }) : Json(new { success = true, roleName = role.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(string id, string newRoleName)
        {
            if (string.IsNullOrWhiteSpace(newRoleName)) return Json(new { success = false, message = "Tên nhóm quyền không được trống." });

            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return Json(new { success = false, message = "Không tìm thấy nhóm quyền." });

            if (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Name.Equals("customer", StringComparison.OrdinalIgnoreCase))
                return Json(new { success = false, message = "Không được sửa tên quyền hệ thống mặc định." });

            if (await _roleManager.RoleExistsAsync(newRoleName.Trim()) && !role.Name.Equals(newRoleName.Trim(), StringComparison.OrdinalIgnoreCase))
                return Json(new { success = false, message = "Tên nhóm quyền này đã bị trùng." });

            role.Name = newRoleName.Trim();
            var res = await _roleManager.UpdateAsync(role);
            return res.Succeeded ? Json(new { success = true, message = "Đã cập nhật tên nhóm quyền!" })
                                 : Json(new { success = false, message = string.Join(", ", res.Errors.Select(x => x.Description)) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null) return Json(new { success = false, message = "Không tìm thấy nhóm quyền." });

                if (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Name.Equals("customer", StringComparison.OrdinalIgnoreCase))
                    return Json(new { success = false, message = "Tuyệt đối không được xóa nhóm quyền hệ thống." });

                if (await _permissionRepo.IsRoleAssignedToAnyUserAsync(role.Name))
                {
                    return Json(new { success = false, message = $"Không thể xóa! Hiện tại đang có tài khoản nhân viên thuộc nhóm quyền [{role.Name}]. Vui lòng gỡ quyền của nhân viên trước." });
                }

                await _permissionRepo.RemovePermissionsByRoleIdAsync(id);

                var res = await _roleManager.DeleteAsync(role);
                return res.Succeeded ? Json(new { success = true, message = "Đã xóa vĩnh viễn nhóm quyền!" })
                                     : Json(new { success = false, message = string.Join(", ", res.Errors.Select(x => x.Description)) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}