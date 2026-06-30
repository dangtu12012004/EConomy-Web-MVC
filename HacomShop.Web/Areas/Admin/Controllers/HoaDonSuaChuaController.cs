using HacomShop.Web.Data;
using HacomShop.Web.Infrastructure;
using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("KyThuat")]
    public class HoaDonSuaChuaController : Controller
    {
        private readonly IHoaDonSuaChuaRepository _repository;
        private readonly HacomDbContext _context;

        public HoaDonSuaChuaController(IHoaDonSuaChuaRepository repository, HacomDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public IActionResult Create(string id) //id = mã phiếu sc
        {
            try
            {
                var hoaDonDaTonTai = _context.HoaDonSuaChuas.FirstOrDefault(h => h.MaPhieuSuaChua == id);
                if (hoaDonDaTonTai != null)
                {
                    var phieu = _context.PhieuSuaChuaDichVus.FirstOrDefault(p => p.MaPhieuSuaChua == id);
                    if (phieu != null && phieu.TrangThai != 5)
                    {
                        phieu.TrangThai = 5;
                        _context.SaveChanges();
                    }

                    return RedirectToAction(nameof(Details), new { id = hoaDonDaTonTai.MaHoaDon });
                }

                string maNhanVien = User.Identity?.Name ?? "";
                var hoaDon = _repository.TaoHoaDonTuPhieuSua(id, maNhanVien);

                var phieuSuaChua = _context.PhieuSuaChuaDichVus.FirstOrDefault(p => p.MaPhieuSuaChua == id);
                if (phieuSuaChua != null)
                {
                    phieuSuaChua.TrangThai = 5;
                    _context.SaveChanges();
                }

                TempData["SuccessMessage"] = "Thanh toán thành công! Đã xuất hóa đơn dịch vụ.";

                return RedirectToAction(nameof(Details), new { id = hoaDon.MaHoaDon });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("BaoGia", "PhieuSuaChuaDichVu", new { id = id });
            }
        }

        public IActionResult Details(string id)
        {
            var hoaDon = _repository.GetById(id);
            if (hoaDon == null) return NotFound();
            return View(hoaDon);
        }
    }
}