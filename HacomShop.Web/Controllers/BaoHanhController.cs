using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Controllers
{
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

            if (string.IsNullOrEmpty(keyword))
            {
                return View(null);
            }

            var results = _baoHanhRepository.TraCuuBaoHanh(keyword);
            return View(results);
        }
    }
}