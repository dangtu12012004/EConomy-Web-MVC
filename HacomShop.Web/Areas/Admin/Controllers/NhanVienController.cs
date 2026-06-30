using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class NhanVienController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly INhanVienRepository _nhanVienRepo;

        public NhanVienController(UserManager<AppUserModel> userManager, INhanVienRepository nhanVienRepo)
        {
            _userManager = userManager;
            _nhanVienRepo = nhanVienRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string maChucVu)
        {
            var tatCaChucVu = await _nhanVienRepo.GetAllChucVuAsync();
            ViewBag.ChucVuList = tatCaChucVu
                .Where(c => c.TenChucVu.ToLower() != "admin" && c.TenChucVu.ToLower() != "customer")
                .ToList();
            ViewBag.CurrentMaChucVu = maChucVu;

            var danhSachNhanVien = new List<NhanVienUserViewModel>();
            var rawNhanVienList = await _nhanVienRepo.GetAllWithChucVuAsync();

            foreach (var nv in rawNhanVienList)
            {
                var user = await _userManager.FindByNameAsync(nv.MaNhanVien);

                string currentRoleName = "Chưa gán quyền";
                string usernameHienThi = "Chưa cấp tài khoản";
                string userIdHienThi = nv.MaNhanVien;

                bool isLocked = false;

                if (user != null)
                {
                    usernameHienThi = user.UserName ?? "";
                    var roles = await _userManager.GetRolesAsync(user);
                    currentRoleName = roles.FirstOrDefault()?.Trim() ?? "Chưa gán quyền";

                    if (string.Equals(currentRoleName, "Admin", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(currentRoleName, "customer", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    isLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now;
                }

                string tenChucVuChuan = nv.ChucVu != null ? nv.ChucVu.TenChucVu : "Chưa xếp chức vụ";

                if (!string.IsNullOrEmpty(maChucVu) && !string.Equals(tenChucVuChuan, maChucVu, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                danhSachNhanVien.Add(new NhanVienUserViewModel
                {
                    Id = userIdHienThi,
                    Username = usernameHienThi,
                    FullName = nv.TenNhanVien ?? "",
                    Email = nv.Email ?? "",
                    PhoneNumber = nv.SoDienThoai ?? "",
                    Address = nv.DiaChi ?? "",
                    ChucVu = tenChucVuChuan,
                    QuyenHeThong = currentRoleName,
                    LockoutEnabled = isLocked
                });
            }
            return View(danhSachNhanVien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var nhanVien = await _nhanVienRepo.GetByMaNhanVienAsync(id);
            if (nhanVien == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ nhân viên trong hệ thống.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByNameAsync(nhanVien.MaNhanVien);
            if (user == null)
            {
                TempData["Error"] = $"Nhân viên [{nhanVien.TenNhanVien}] chưa được cấp tài khoản đăng nhập để khóa!";
                return RedirectToAction(nameof(Index));
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Any(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "Không được phép tác động tài khoản của Quản trị viên (Admin)!";
                return RedirectToAction(nameof(Index));
            }

            bool isCurrentlyLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now;

            if (isCurrentlyLocked)
            {
                var result = await _userManager.SetLockoutEndDateAsync(user, null);
                if (result.Succeeded)
                {
                    await _userManager.UpdateAsync(user);
                    TempData["Success"] = $"Mở khóa tài khoản nhân viên {nhanVien.TenNhanVien} thành công!";
                }
                else
                {
                    TempData["Error"] = "Lỗi xảy ra khi thực hiện mở khóa.";
                }
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);

                DateTimeOffset lockoutDate = new DateTimeOffset(3000, 1, 1, 0, 0, 0, TimeSpan.Zero);
                var result = await _userManager.SetLockoutEndDateAsync(user, lockoutDate);

                if (result.Succeeded)
                {
                    await _userManager.UpdateAsync(user);
                    TempData["Success"] = $"Đã khóa thành công tài khoản của nhân viên {nhanVien.TenNhanVien}!";
                }
                else
                {
                    TempData["Error"] = "Lỗi xảy ra khi thực hiện khóa tài khoản.";
                }
            }

            await _userManager.UpdateSecurityStampAsync(user);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var nv = await _nhanVienRepo.GetByMaNhanVienAsync(id);
            if (nv == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ nhân viên này.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByNameAsync(nv.MaNhanVien);
            string currentRoleName = "Chưa gán quyền";
            string usernameHienThi = nv.MaNhanVien;

            if (user != null)
            {
                usernameHienThi = user.UserName ?? nv.MaNhanVien;
                var roles = await _userManager.GetRolesAsync(user);
                currentRoleName = roles.FirstOrDefault()?.Trim() ?? "Chưa gán quyền";
            }

            string textChucVuChuan = nv.ChucVu != null ? nv.ChucVu.TenChucVu : "Chưa xếp chức vụ";

            var model = new NhanVienUserViewModel
            {
                Id = nv.MaNhanVien,
                Username = usernameHienThi,
                FullName = nv.TenNhanVien ?? "",
                Email = nv.Email ?? "",
                PhoneNumber = nv.SoDienThoai ?? "",
                Address = nv.DiaChi ?? "",
                ChucVu = textChucVuChuan,
                QuyenHeThong = currentRoleName
            };

            var tatCaChucVu = await _nhanVienRepo.GetAllChucVuAsync();
            ViewBag.ChucVuList = tatCaChucVu
                .Where(c => c.TenChucVu.ToLower() != "admin" && c.TenChucVu.ToLower() != "customer")
                .ToList();

            var dbContext = HttpContext.RequestServices.GetRequiredService<HacomDbContext>();

            ViewBag.Roles = await dbContext.Roles
                .Where(r => r.Name != null && r.Name.ToLower() != "admin" && r.Name.ToLower() != "customer")
                .Select(r => r.Name)
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNhanVien(string userId, string newChucVu, string newRoleName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(newChucVu) || string.IsNullOrEmpty(newRoleName))
            {
                TempData["Error"] = "Vui lòng chọn đầy đủ thông tin Chức vụ và Quyền.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var nhanVien = await _nhanVienRepo.GetByMaNhanVienAsync(userId);
                if (nhanVien == null)
                {
                    TempData["Error"] = "Không tìm thấy hồ sơ nhân viên này.";
                    return RedirectToAction(nameof(Index));
                }

                var tatCaChucVu = await _nhanVienRepo.GetAllChucVuAsync();
                var chucVuMoi = tatCaChucVu.FirstOrDefault(c => c.TenChucVu.Equals(newChucVu, StringComparison.OrdinalIgnoreCase));
                if (chucVuMoi == null)
                {
                    TempData["Error"] = "Chức vụ đã chọn không tồn tại hoặc không hợp lệ.";
                    return RedirectToAction(nameof(Index));
                }

                nhanVien.MaChucVu = chucVuMoi.MaChucVu;
                await _nhanVienRepo.UpdateAsync(nhanVien);

                var user = await _userManager.FindByNameAsync(userId);
                if (user != null)
                {
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    if (currentRoles.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    }

                    var addRoleResult = await _userManager.AddToRoleAsync(user, newRoleName);
                    if (!addRoleResult.Succeeded)
                    {
                        TempData["Error"] = "Đã đổi chức vụ, nhưng xảy ra lỗi khi cập nhật quyền hệ thống mới.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                TempData["Success"] = $"Cập nhật chức vụ và quyền hệ thống cho nhân viên [{nhanVien.TenNhanVien}] thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi hệ thống xảy ra: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}