using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("KyThuat")]
    public class BaoHanhController : Controller
    {
        private readonly IBaoHanhRepository _baoHanhRepository;

        public BaoHanhController(IBaoHanhRepository baoHanhRepository)
        {
            _baoHanhRepository = baoHanhRepository;
        }

        public IActionResult Index(string keyword)
        {
            ViewBag.Keyword = keyword;
            var results = _baoHanhRepository.TraCuuBaoHanh(keyword);
            return View(results);
        }
    }
}