using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using static HacomShop.Web.Models.Location;

namespace HacomShop.Web.Controllers
{
    [Authorize]
    public class DonHangController : Controller
    {
        private readonly IGHNRepository _ghnRepo;
        private readonly IDonHangRepository _donHangRepo;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly HacomDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public DonHangController(
            IGHNRepository ghnRepo,
            IDonHangRepository donHangRepo,
            UserManager<AppUserModel> userManager,
            HacomDbContext context,
            IHttpClientFactory httpClientFactory)
        {
            _ghnRepo = ghnRepo;
            _donHangRepo = donHangRepo;
            _userManager = userManager;
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetProvinces()
        {
            var provinces = await _ghnRepo.GetProvinces();
            return Json(provinces);
        }

        [HttpGet]
        public async Task<IActionResult> GetDistricts(int provinceId)
        {
            if (provinceId <= 0) return Json(new List<District>());

            var districts = await _ghnRepo.GetDistricts(provinceId);
            return Json(districts);
        }

        [HttpGet]
        public async Task<IActionResult> GetPhiShip(int provinceId)
        {
            if (provinceId <= 0) return Json(new { success = false, fee = 30000 });

            if (provinceId == 31) return Json(new { success = true, fee = 0 });

            try
            {
                var client = _httpClientFactory.CreateClient();
                var res = await client.GetFromJsonAsync<dynamic>($"https://provinces.open-api.vn/api/p/{provinceId}");
                string provinceName = res?.name ?? "";

                if (provinceName.Contains("Hải Phòng"))
                {
                    return Json(new { success = true, fee = 0 });
                }
            }
            catch
            {
                
            }

            return Json(new { success = true, fee = 30000 });
        }

        [HttpGet]
        [Route("tra-cuu-don-hang")]
        public IActionResult TraCuu() => View();

        [HttpPost]
        [Route("tra-cuu-don-hang")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraCuu(string maDonHang)
        {
            if (string.IsNullOrEmpty(maDonHang))
            {
                TempData["Error"] = "Vui lòng nhập Mã đơn hàng.";
                return View();
            }

            var userId = _userManager.GetUserId(User);
            var order = await _donHangRepo.GetOrderByIdAndUserId(maDonHang, userId);

            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng này trong tài khoản của bạn.";
                return View();
            }

            return View("KetQuaTraCuu", order);
        }
    }
}