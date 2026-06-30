using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using HacomShop.Web.Infrastructure;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BanHang")]
    public class HoaDonController : Controller
    {
        private readonly IHoaDonRepository _hoaDonRepository;
        private readonly HacomDbContext _context;

        public HoaDonController(IHoaDonRepository hoaDonRepository, HacomDbContext context)
        {
            _hoaDonRepository = hoaDonRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10; 
            var result = _hoaDonRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;

            return View(result.Items);
        }
       
        public IActionResult CreateFromOrder(int id)
        {
            try
            {
                var existingHoaDon = _context.HoaDons.FirstOrDefault(h => h.MaDonHang == id);
                if (existingHoaDon != null)
                {
                    TempData["SuccessMessage"] = "Đang mở bản sao (in lại) của hóa đơn đã xuất!";
                    return RedirectToAction(nameof(Details), new { id = existingHoaDon.MaHoaDon });
                }

                string currentUsername = User.Identity?.Name ?? "";

                var nhanVienDangNhap = _context.NhanViens
                    .FirstOrDefault(nv => nv.MaNhanVien == currentUsername);

                string maNhanVien = nhanVienDangNhap != null ? nhanVienDangNhap.MaNhanVien : "NV001";

                var hoaDon = _hoaDonRepository.TaoHoaDonTuDonHang(id, maNhanVien);

                TempData["SuccessMessage"] = "Đã xuất hóa đơn thành công!";

                return RedirectToAction(nameof(Details), new { id = hoaDon.MaHoaDon });
            }
            catch (Exception ex)
            {
                string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["ErrorMessage"] = "Lỗi tạo hóa đơn: " + realError;

                return RedirectToAction("Details", "DonHang", new { id = id });
            }
        }

        public IActionResult Details(string id)
        {
            var hoaDon = _hoaDonRepository.GetById(id);
            if (hoaDon == null) return NotFound();

            return View(hoaDon);
        }
    }
}