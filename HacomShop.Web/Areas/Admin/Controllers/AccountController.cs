using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using HacomShop.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly IAccountRepository _accountRepo;
        private readonly INhanVienRepository _nhanVienRepo;

        public AccountController(
            UserManager<AppUserModel> userManager,
            SignInManager<AppUserModel> signInManager,
            IAccountRepository accountRepo,
            INhanVienRepository nhanVienRepo)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _accountRepo = accountRepo;
            _nhanVienRepo = nhanVienRepo;
        }

        // ==========================================================
        // 1. ĐĂNG NHẬP
        // ==========================================================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home", new { area = "Admin" });
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (ModelState.IsValid)
            {
                // 👉 1. KIỂM TRA QUYỀN TRƯỚC (Giữ nguyên logic canAccess của bạn)
                var userCheck = await _userManager.FindByNameAsync(loginVM.Username);
                if (userCheck != null)
                {
                    var roles = await _userManager.GetRolesAsync(userCheck);
                    bool canAccess = roles.Any(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                                                 || (!r.Equals("customer", StringComparison.OrdinalIgnoreCase) && r != ""));

                    if (!canAccess)
                    {
                        // Chặn ngay lập tức, không cho phép lưu cookie đăng nhập
                        TempData["Error"] = "Tài khoản khách không có quyền truy cập vùng Quản trị!";
                        return View(loginVM);
                    }
                }

                // 👉 2. NẾU CÓ QUYỀN THÌ MỚI ĐĂNG NHẬP
                var result = await _signInManager.PasswordSignInAsync(loginVM.Username, loginVM.Password, false, false);

                if (result.Succeeded)
                {
                    TempData["Success"] = "Đăng nhập thành công!";
                    if (!string.IsNullOrEmpty(loginVM.ReturnUrl) && Url.IsLocalUrl(loginVM.ReturnUrl) && loginVM.ReturnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
                        return Redirect(loginVM.ReturnUrl);

                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }

                if (result.IsLockedOut) TempData["Error"] = "Tài khoản bị tạm khóa do gõ sai quá nhiều lần!";
                else if (result.IsNotAllowed) TempData["Error"] = "Tài khoản chưa được xác nhận hoặc bị chặn!";
                else TempData["Error"] = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            }
            return View(loginVM);
        }

        // ==========================================================
        // 2. TẠO TÀI KHOẢN (SỬ DỤNG REPOSITORY)
        // ==========================================================
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await RepopulateCreateDropdowns();
            return View(new CreateUserViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountRepo.CreateUserAndNhanVienAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = $"Đã tạo thành công tài khoản và hồ sơ nhân viên: {model.Username}";
                    return RedirectToAction("Index", "NhanVien", new { area = "Admin" });
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error);
            }
            await RepopulateCreateDropdowns();
            return View(model);
        }

        private async Task RepopulateCreateDropdowns()
        {
            var roles = await _accountRepo.GetManageableRolesAsync();
            ViewBag.Roles = new SelectList(roles, "Name", "Name");

            var chucVus = await _nhanVienRepo.GetAllChucVuAsync();
            ViewBag.ChucVus = new SelectList(chucVus, "MaChucVu", "TenChucVu");
        }

        // ==========================================================
        // 3. THÔNG TIN CÁ NHÂN & ĐỔI MẬT KHẨU
        // ==========================================================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            var roles = await _userManager.GetRolesAsync(user);

            return View(new AdminProfileViewModel
            {
                FullName = user.FullName ?? "Chưa cập nhật",
                Username = user.UserName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "Chưa cập nhật",
                Address = user.Address ?? "Chưa cập nhật",
                RoleName = roles.FirstOrDefault() ?? "Admin"
            });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            return View(new EditProfileViewModel
            {
                FullName = user.FullName ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Email = user.Email
            });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var result = await _accountRepo.SyncProfileToNhanVienAsync(user, model);
            if (result.Succeeded)
            {
                TempData["Success"] = "Cập nhật thông tin hồ sơ cá nhân thành công!";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors) ModelState.AddModelError("", error);
            return View(model);
        }

        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword() => View();

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Đổi mật khẩu tài khoản quản trị thành công!";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> Logout(string? returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            Response.Cookies.Delete("HacomAdminAuth");
            return (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                ? Redirect(returnUrl)
                : RedirectToAction("Login", "Account", new { area = "Admin" });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> AccessDenied(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("customer"))
            {
                await _signInManager.SignOutAsync();
                TempData["Error"] = "Khu vực nội bộ! Tài khoản khách hàng không có quyền truy cập.";
                return RedirectToAction("Login", "Account", new { area = "Admin" });
            }

            ViewBag.ReturnUrl = returnUrl ?? "/Admin/Home";
            return View();
        }

        // ==========================================================
        // 4. CHỨC VỤ HỆ THỐNG (ROLES)
        // ==========================================================
        [HttpGet]
        public async Task<IActionResult> CreateRole()
        {
            ViewBag.Roles = await _accountRepo.GetManageableRolesAsync();
            return View(new IdentityRole());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên chức vụ hệ thống!";
                ViewBag.Roles = await _accountRepo.GetManageableRolesAsync();
                return View(new IdentityRole());
            }

            var result = await _accountRepo.CreateRoleAsync(roleName);
            if (result.Succeeded) TempData["SuccessMessage"] = result.Message;
            else TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(CreateRole));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chức vụ định danh cần xóa.";
                return RedirectToAction(nameof(CreateRole));
            }

            var result = await _accountRepo.DeleteRoleAsync(id);
            if (result.Succeeded) TempData["SuccessMessage"] = result.Message;
            else TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(CreateRole));
        }
    }
}