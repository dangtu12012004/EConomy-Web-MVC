using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class LienHeController : Controller
    {
        private readonly IContactRepository _repo;
        public LienHeController(IContactRepository repo) => _repo = repo;

        public async Task<IActionResult> Index(string phoneNumber, string status)
        {
            ViewBag.CurrentPhone = phoneNumber;
            ViewBag.CurrentStatus = status;

            bool? isProcessed = null;
            if (!string.IsNullOrEmpty(status))
            {
                isProcessed = bool.Parse(status);
            }

            var contacts = await _repo.SearchContactsAsync(phoneNumber, isProcessed);

            return View(contacts);
        }

        public async Task<IActionResult> EditSetting() => View(await _repo.GetContactSettingAsync());

        [HttpPost]
        public async Task<IActionResult> EditSetting(ContactSetting setting)
        {
            await _repo.UpdateContactSettingAsync(setting);
            TempData["Msg"] = "Cập nhật thành công!";
            return RedirectToAction("EditSetting");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, bool status)
        {
            try
            {
                await _repo.UpdateContactStatusAsync(id, status);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
