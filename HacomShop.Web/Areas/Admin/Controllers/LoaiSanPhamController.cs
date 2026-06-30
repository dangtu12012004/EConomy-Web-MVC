using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class LoaiSanPhamController : Controller
    {
        private readonly ILoaiSanPhamRepository _loaiSanPhamRepository;
        private readonly HacomDbContext _context;

        public LoaiSanPhamController(ILoaiSanPhamRepository loaiSanPhamRepository, HacomDbContext context)
        {
            _loaiSanPhamRepository = loaiSanPhamRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 5;
            var result = _loaiSanPhamRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            ViewBag.DanhMucList = new SelectList(_context.DanhMucs.ToList(), "MaDanhMuc", "TenDanhMuc");

            return View(result.Items);
        }

        [HttpPost]
        public IActionResult Create(LoaiSanPham model)
        {
            try
            {
                _loaiSanPhamRepository.Add(model);
                TempData["SuccessMessage"] = "Đã thêm Loại sản phẩm thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(LoaiSanPham model)
        {
            try
            {
                _loaiSanPhamRepository.Update(model);
                TempData["SuccessMessage"] = "Đã cập nhật Loại sản phẩm thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _loaiSanPhamRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}