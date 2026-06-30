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
    public class DanhMucController : Controller
    {
        private readonly IDanhMucRepository _danhMucRepository;
        private readonly HacomDbContext _context;

        public DanhMucController(IDanhMucRepository danhMucRepository, HacomDbContext context)
        {
            _danhMucRepository = danhMucRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _danhMucRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }

        [HttpPost]
        public IActionResult Create(DanhMuc model)
        {
            try
            {
                _danhMucRepository.Add(model);
                TempData["SuccessMessage"] = "Thêm danh mục SP thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(DanhMuc model)
        {
            try
            {
                _danhMucRepository.Update(model);
                TempData["SuccessMessage"] = "Cập nhật Danh mục SP thành công!";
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
                bool coLoaiCon = _context.LoaiSanPhams.Any(x => x.MaDanhMuc == id);
                if (coLoaiCon)
                {
                    TempData["ErrorMessage"] = "Không thể xóa! Danh mục này hiện đang chứa các Loại sản phẩm.";
                    return RedirectToAction(nameof(Index));
                }

                bool coSanPhamThuocDanhMuc = _context.SanPhams.Any(sp => sp.LoaiSanPham.MaDanhMuc == id);
                if (coSanPhamThuocDanhMuc)
                {
                    TempData["ErrorMessage"] = "Không thể xóa! Đang có Sản phẩm thuộc về danh mục này.";
                    return RedirectToAction(nameof(Index));
                }

                _danhMucRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa danh mục thành công.";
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