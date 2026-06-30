using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace HacomShop.Web.Controllers
{
    public class LienHeController : Controller
    {
        private readonly IContactRepository _repo;
        public LienHeController(IContactRepository repo) => _repo = repo;

        [Route("lien-he")]
        public async Task<IActionResult> Index()
        {
            ViewBag.Setting = await _repo.GetContactSettingAsync();
            return View();
        }

        [HttpPost, Route("lien-he"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact model)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddContactAsync(model);
                TempData["Success"] = "Gửi yêu cầu thành công! Chúng tôi sẽ liên hệ sớm nhất.";
                return RedirectToAction("Index");
            }
            ViewBag.Setting = await _repo.GetContactSettingAsync();
            return View(model);
        }
    }
}
