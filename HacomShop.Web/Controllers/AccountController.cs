using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using HacomShop.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaulMiami.AspNetCore.Mvc.Recaptcha;
using System.Security.Claims;

namespace HacomShop.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private UserManager<AppUserModel> _userManager;
        private SignInManager<AppUserModel> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailSender _emailSender;
        private readonly HacomDbContext _context;
        public AccountController(HacomDbContext context,
            UserManager<AppUserModel> userManager,
            SignInManager<AppUserModel> signInManager,
            RoleManager<IdentityRole> roleManager,
            IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _emailSender = emailSender;
        }
        [HttpGet]
        [Route("dang-nhap")]
        public IActionResult Login(string? returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("dang-nhap")]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (ModelState.IsValid)
            {
                Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(loginVM.Username, loginVM.Password, false, false);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Đã đăng nhập!";
                    if (!string.IsNullOrEmpty(loginVM.ReturnUrl) && Url.IsLocalUrl(loginVM.ReturnUrl))
                    {
                        return Redirect(loginVM.ReturnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                TempData["Error"] = "Đăng nhập thất bại. Vui lòng kiểm tra lại thông tin.";
            }
            return View(loginVM);
        }
        [HttpGet]
        [Route("dang-ky")]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateRecaptcha]
        [Route("dang-ky")]
        public async Task<IActionResult> Signup(UserModel user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var existing = await _userManager.FindByEmailAsync(user.Email);
            if (existing != null)
            {
                TempData["error"] = "Email đã tồn tại, vui lòng kiểm tra lại!";
                return View(user);
            }

            var newUser = new AppUserModel
            {
                UserName = user.Username,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                FullName = user.FullName
            };

            var result = await _userManager.CreateAsync(newUser, user.Password);

            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync("customer"))
                    await _roleManager.CreateAsync(new IdentityRole("customer"));

                await _userManager.AddToRoleAsync(newUser, "customer");

                TempData["Success"] = "Đăng ký thành công!";
                return RedirectToAction("Login", "Account");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string? returnUrl)
        {
            await _signInManager.SignOutAsync();
            TempData["Success"] = "Đã đăng xuất!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                ProvinceID = user.ProvinceID,
                DistrictID = user.DistrictID
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            if (!ModelState.IsValid) return View("Profile", model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.ProvinceID = model.ProvinceID;
            user.DistrictID = model.DistrictID;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile");
            }

            TempData["Error"] = "Có lỗi xảy ra khi cập nhật.";
            return View("Profile", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            TempData["ActiveTab"] = "password";

            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault();
                TempData["Error"] = error?.ErrorMessage ?? "Dữ liệu nhập vào không hợp lệ!";
                return View("Profile", await GetCurrentProfileAsync());
            }

            var user = await _userManager.GetUserAsync(User);

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Profile");
            }

            var identityError = result.Errors.FirstOrDefault();
            TempData["Error"] = identityError?.Description ?? "Có lỗi xảy ra, vui lòng thử lại!";

            return View("Profile", await GetCurrentProfileAsync());
        }

        [HttpPost]
        public async Task<IActionResult> ChangePass(ChangePassViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Dữ liệu không hợp lệ!");
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email không tồn tại!");
                return View(model);
            }
            var resetRessult = await _userManager.ResetPasswordAsync(user, model.Token, model.New_Password);
            if (!resetRessult.Succeeded)
            {
                foreach (var error in resetRessult.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }
        public IActionResult ChangePass(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return RedirectToAction("VerifyEmail");
            }
            return View(new ChangePassViewModel { Email = email, Token = token });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["Error"] = "Email này không tồn tại!";
                return View(model);
            }
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = Url.Action("ChangePass", "Account", new { token = resetToken, email = model.Email }, Request.Scheme);
            var subject = "HacomShop - Đặt lại mật khẩu";
            var body = $"Bạn vừa yêu cầu đặt lại mật khẩu. Vui lòng nhấn vào link sau để đặt lại mật khẩu: <a href='{resetLink}'>Đặt lại mật khẩu</a>";
            await _emailSender.SendAsync(model.Email, subject, body);
            return RedirectToAction("EmailSent");
        }
        [HttpGet]
        public async Task<IActionResult> EmailSent()
        {
            return View();
        }
        public async Task<IActionResult> HistoryOrder()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await _context.DonHangs
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.NgayTao)
                    .ToListAsync();

            await _context.SaveChangesAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int ordercode)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var order = await _context.DonHangs.FirstOrDefaultAsync(o => o.MaDonHang == ordercode && o.UserId == userId);
                if (order == null)
                {
                    TempData["error"] = "Không tìm thấy đơn hàng!";
                    return RedirectToAction("HistoryOrder");
                }
                if (order.TrangThai != 0 && order.TrangThai != 5)
                {
                    TempData["success"] = "Không thể hủy đơn này!";
                    return RedirectToAction("HistoryOrder");
                }
                if (order.TrangThai == 4)
                {
                    TempData["success"] = "Đã hủy đơn hàng!";
                    return RedirectToAction("HistoryOrder");
                }
                order.TrangThai = 4;
                _context.Update(order);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return RedirectToAction("HistoryOrder", "Account");
        }
        public async Task<IActionResult> ViewOrder(int ordercode)
        {
            var orderDetails = await _context.ChiTietDonHangs
                .Include(d => d.DonHang)
                .Include(d => d.SanPham)
                .Where(d => d.MaDonHang == ordercode)
                .ToListAsync();

            if (!orderDetails.Any()) return NotFound();

            return View(orderDetails);
        }
        private async Task<ProfileViewModel> GetCurrentProfileAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new ProfileViewModel();

            return new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                ProvinceID = user.ProvinceID,
                DistrictID = user.DistrictID
            };
        }
    }
}
