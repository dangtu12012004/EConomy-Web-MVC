using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Controllers
{
    public class KhuyenMaiController : Controller
    {
        private readonly IKhuyenMaiRepository _repo;

        public KhuyenMaiController(IKhuyenMaiRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var list = _repo.GetAll().Where(x => x.KichHoat == true).OrderByDescending(x => x.NgayBatDau);
            return View(list);
        }
    }
}
