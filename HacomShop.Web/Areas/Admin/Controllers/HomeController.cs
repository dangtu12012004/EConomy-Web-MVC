using HacomShop.Web.Data;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class HomeController : BaseAdminController
    {
        private readonly HacomDbContext _context;

        public HomeController(HacomDbContext context)
        {
            _context = context; 
        }
        public IActionResult Index()
        {
            ViewBag.TongDonHang = _context.DonHangs.Count();

            decimal doanhThuGop = _context.DonHangs
                                          .Where(d => d.TrangThai == 3) 
                                          .Sum(d => (decimal?)d.ThanhTien) ?? 0;

            decimal tienHoanTra = _context.PhieuNhapLais
                                          .Where(p => p.TrangThai == 1) // 1:hoàn tất
                                          .Sum(p => (decimal?)p.TongTienHoanTra) ?? 0;

            ViewBag.DoanhThuBanHang = doanhThuGop - tienHoanTra;

            ViewBag.TienHoanTra = tienHoanTra;

            ViewBag.DangBaoHanh = _context.PhieuTiepNhans.Count(p => p.TrangThai == 1 || p.TrangThai == 2);

            ViewBag.ChoBaoGia = _context.PhieuSuaChuaDichVus.Count(p => p.TrangThai == 1);
            ViewBag.DangSuaChua = _context.PhieuSuaChuaDichVus.Count(p => p.TrangThai == 2);
            ViewBag.DoanhThuDichVu = _context.HoaDonSuaChuas.Where(h => h.TrangThaiThanhToan == 1).Sum(h => (decimal?)h.TongTien) ?? 0;

            var recentRepairs = _context.PhieuSuaChuaDichVus
                .OrderByDescending(p => p.NgayLapPhieu)
                .Take(5)
                .ToList();

            return View(recentRepairs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
