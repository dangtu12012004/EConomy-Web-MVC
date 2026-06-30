using Microsoft.AspNetCore.Mvc;
using HacomShop.Web.Models;
using HacomShop.Web.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HacomDbContext _context;

        public HomeController(HacomDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.DanhMucs = _context.DanhMucs
                                       .Include(x => x.LoaiSanPhams)
                                       .ToList();

            ViewBag.Sliders = _context.Sliders.ToList();

            var sanPhamMoi = _context.SanPhams
                                     .Include(x => x.HangSanXuat)
                                     .Include(s => s.DanhGias)
                                     .OrderByDescending(x => x.MaSanPham)
                                     .Take(8)
                                     .ToList();

            return View(sanPhamMoi);
        }
    }
}