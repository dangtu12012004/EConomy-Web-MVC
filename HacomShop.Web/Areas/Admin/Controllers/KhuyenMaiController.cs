using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class KhuyenMaiController : Controller
    {
        private readonly IKhuyenMaiRepository _khuyenMaiRepository;
        private readonly HacomDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public KhuyenMaiController(IKhuyenMaiRepository khuyenMaiRepository,
            HacomDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _khuyenMaiRepository = khuyenMaiRepository;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index(string searchString, string? maKhuyenMai, int page = 1)
        {
            int pageSize = 8;
            var result = _khuyenMaiRepository.GetPaging(searchString, maKhuyenMai, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentKhuyenMaiId = maKhuyenMai;

            return View(result.Items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(KhuyenMai model)
        {
            try
            {
                var bayGio = DateTime.Now;
                model.KichHoat = (bayGio >= model.NgayBatDau && bayGio <= model.NgayKetThuc);

                _khuyenMaiRepository.Add(model);

                TempData["SuccessMessage"] = $"Đã thêm thành công khuyến mãi: {model.TenChuongTrinh}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi lưu khuyến mãi: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        //public IActionResult Edit(string id)
        //{
        //    if (string.IsNullOrEmpty(id)) return NotFound();

        //    var khuyenMai = _khuyenMaiRepository.GetById(id);
        //    if (khuyenMai == null) return NotFound();

        //    return View(khuyenMai);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(KhuyenMai model)
        {
            try
            {
                var khuyenMaiGoc = _khuyenMaiRepository.GetById(model.MaKhuyenMai);
                if (khuyenMaiGoc == null) return NotFound();
                var bayGio = DateTime.Now;

                khuyenMaiGoc.TenChuongTrinh = model.TenChuongTrinh;
                khuyenMaiGoc.SoTienGiam = model.SoTienGiam;
                khuyenMaiGoc.SoLuongGioiHan = model.SoLuongGioiHan;
                khuyenMaiGoc.SoLuongDaDung = model.SoLuongDaDung;
                khuyenMaiGoc.NgayBatDau = model.NgayBatDau;
                khuyenMaiGoc.NgayKetThuc = model.NgayKetThuc;
                khuyenMaiGoc.KichHoat = (bayGio >= khuyenMaiGoc.NgayBatDau && bayGio <= khuyenMaiGoc.NgayKetThuc);

                _khuyenMaiRepository.Update(khuyenMaiGoc);

                TempData["SuccessMessage"] = $"Đã cập nhật thành công khuyến mãi: {model.TenChuongTrinh}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật khuyến mãi: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            try
            {
                _khuyenMaiRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa khuyến mãi thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}