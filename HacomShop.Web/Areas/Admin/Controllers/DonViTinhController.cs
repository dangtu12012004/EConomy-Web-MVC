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
    public class DonViTinhController : Controller
    {
        private readonly IDonViTinhRepository _donViTinhRepository;
        private readonly HacomDbContext _context;

        public DonViTinhController(IDonViTinhRepository donViTinhRepository, HacomDbContext context)
        {
            _donViTinhRepository = donViTinhRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _donViTinhRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }

        [HttpPost]
        public IActionResult Create(DonViTinh model)
        {
            try
            {
                _donViTinhRepository.Add(model);
                TempData["SuccessMessage"] = "Thêm ĐVT thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(DonViTinh model)
        {
            try
            {
                _donViTinhRepository.Update(model);
                TempData["SuccessMessage"] = "Cập nhật ĐVT thành công!";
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
                bool coSanPhamDungDvt = _context.SanPhams.Any(x => x.MaDonViTinh == id);

                if (coSanPhamDungDvt)
                {
                    TempData["ErrorMessage"] = "Không thể xóa! Đơn vị tính này đang được áp dụng cho các Sản phẩm trong hệ thống.";
                    return RedirectToAction(nameof(Index));
                }

                _donViTinhRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa đơn vị tính thành công.";
            }
            catch (Exception ex)
            {
                string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["ErrorMessage"] = "Lỗi hệ thống khi xóa: " + realError;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}