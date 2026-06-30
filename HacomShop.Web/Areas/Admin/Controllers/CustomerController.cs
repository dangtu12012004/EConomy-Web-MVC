using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class CustomerController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;

        public CustomerController(UserManager<AppUserModel> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customersInRole = await _userManager.GetUsersInRoleAsync("Customer");

            var model = customersInRole.Select(u => new CustomerViewModel
            {
                Id = u.Id,
                Username = u.UserName,
                FullName = u.FullName ?? "Chưa cập nhật",
                Email = u.Email,
                PhoneNumber = u.PhoneNumber ?? "Chưa cập nhật",
                Address = u.Address ?? "Chưa cập nhật",

                LockoutEnabled = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow
            }).ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var model = new CustomerViewModel
            {
                Id = user.Id,
                Username = user.UserName,
                FullName = user.FullName ?? "Chưa cập nhật",
                Email = user.Email,
                PhoneNumber = user.PhoneNumber ?? "Chưa cập nhật",
                Address = user.Address ?? "Chưa cập nhật",
                LockoutEnabled = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            bool isCurrentlyLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            if (isCurrentlyLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                TempData["SuccessMessage"] = $"Mở khóa tài khoản {user.UserName} thành công!";
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, new DateTimeOffset(new DateTime(3000, 1, 1)));
                TempData["SuccessMessage"] = $"Đã khóa tài khoản {user.UserName}!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}