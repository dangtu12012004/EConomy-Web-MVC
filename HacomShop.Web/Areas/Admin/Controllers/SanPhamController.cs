using HacomShop.Web.Common;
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
    [HasPermission("Kho")]
    public class SanPhamController : Controller
    {
        private readonly ISanPhamRepository _sanPhamRepository;
        private readonly HacomDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SanPhamController(ISanPhamRepository sanPhamRepository,
            HacomDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _sanPhamRepository = sanPhamRepository;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index(string searchString, string? maHang, int? maLoaiSanPham, int page = 1)
        {
            int pageSize = 8;
            var result = _sanPhamRepository.GetPaging(searchString, maHang, maLoaiSanPham, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentLoaiSanPhamId = maLoaiSanPham;
            ViewBag.CurrentMaHang = maHang;

            ViewBag.HangList = new SelectList(_context.HangSanXuats.ToList(), "MaHang", "TenHang");
            ViewBag.LoaiSanPhamList = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSanPham", "TenLoaiSanPham", maLoaiSanPham);

            ViewBag.ModalLoaiSanPham = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSanPham", "TenLoaiSanPham");
            ViewBag.ModalDonViTinh = new SelectList(_context.DonViTinhs.ToList(), "MaDonViTinh", "TenDonViTinh");

            return View(result.Items);
        }
        public IActionResult ManageDetails(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var sanPham = _sanPhamRepository.GetById(id); 
            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SanPham model)
        {
            bool isExist = _context.SanPhams.Any(x => x.MaSanPham == model.MaSanPham);
            if (isExist)
            {
                ModelState.AddModelError("MaSanPham", "Mã sản phẩm này đã tồn tại! Vui lòng nhập mã khác.");
            }
            if (!ModelState.IsValid)
            {
                int pageSize = 8;
                var result = _sanPhamRepository.GetPaging(null, null, null, 1, pageSize);

                ViewBag.HangList = new SelectList(_context.HangSanXuats.ToList(), "MaHang", "TenHang");
                ViewBag.LoaiSanPhamList = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSanPham", "TenLoaiSanPham");
                ViewBag.ModalLoaiSanPham = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSanPham", "TenLoaiSanPham");
                ViewBag.ModalDonViTinh = new SelectList(_context.DonViTinhs.ToList(), "MaDonViTinh", "TenDonViTinh");
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = result.TotalPages;

                TempData["OpenModalCreate"] = true;
                ViewBag.InvalidModel = model;

                return View("Index", result.Items);
            }
            try
            {
                if (model.ImageUpload != null && model.ImageUpload.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "sanpham");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImageUpload.CopyTo(fileStream);
                    }
                    model.DuongDanAnh = uniqueFileName;
                }

                model.SoLuong = 0;
                _sanPhamRepository.Add(model);

                TempData["SuccessMessage"] = $"Đã thêm thành công sản phẩm: {model.TenSanPham}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) 
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu sản phẩm: " + (ex.InnerException?.Message ?? ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var sanPham = _sanPhamRepository.GetById(id);
            if (sanPham == null) return NotFound();

            ViewBag.HangList = new SelectList(_context.HangSanXuats.ToList(), "MaHang", "TenHang", sanPham.MaHang);
            ViewBag.ModalLoaiSanPham = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSanPham", "TenLoaiSanPham", sanPham.MaLoaiSanPham);
            ViewBag.ModalDonViTinh = new SelectList(_context.DonViTinhs.ToList(), "MaDonViTinh", "TenDonViTinh", sanPham.MaDonViTinh);

            return PartialView("_EditPartial", sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, SanPham model)
        {
            if (id != model.MaSanPham) return NotFound();
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                TempData["ErrorMessage"] = "Dữ liệu cập nhật không hợp lệ: " + string.Join(" | ", errors);
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var sanPhamGoc = _sanPhamRepository.GetById(id);
                if (sanPhamGoc == null) return NotFound();

                if (model.ImageUpload != null && model.ImageUpload.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "sanpham");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.ImageUpload.CopyTo(fileStream);
                    }

                    if (!string.IsNullOrEmpty(sanPhamGoc.DuongDanAnh))
                    {
                        string oldFilePath = Path.Combine(uploadsFolder, sanPhamGoc.DuongDanAnh);
                        if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                    }

                    model.DuongDanAnh = uniqueFileName; 
                }
                else
                {
                    model.DuongDanAnh = sanPhamGoc.DuongDanAnh; 
                }

                string adminName = User.Identity?.Name ?? "Ẩn danh / Hệ thống";

                _sanPhamRepository.Update(model, adminName);

                TempData["SuccessMessage"] = $"Đã cập nhật thành công sản phẩm: {model.TenSanPham}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi cập nhật: " + (ex.InnerException?.Message ?? ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDescription(string id, string description)
        {
            try
            {
                var sp = _context.SanPhams.FirstOrDefault(x => x.MaSanPham == id);

                if (sp == null)
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm có mã: " + id });

                sp.MoTaSanPham = description;

                _context.SanPhams.Update(sp);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi lưu DB: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            try
            {
                _sanPhamRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult PriceHistory(string searchString, int page = 1)
        {
            int pageSize = 10;

            var query = _context.LichSuGiaSanPhams
                .Include(l => l.SanPham)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim().ToLower();
                query = query.Where(l => l.MaSanPham.ToLower().Contains(searchString) ||
                                 (l.SanPham != null && l.SanPham.TenSanPham.ToLower().Contains(searchString)));
            }

            query = query.OrderByDescending(l => l.NgayThayDoi);

            var result = query.ToPageResult(page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }
        [HttpGet]
        public IActionResult CheckTrangThaiMa(string maSanPham)
        {
            bool isExist = _context.SanPhams.Any(x => x.MaSanPham == maSanPham);
            return Json(new { isExist = isExist });
        }
    }
}