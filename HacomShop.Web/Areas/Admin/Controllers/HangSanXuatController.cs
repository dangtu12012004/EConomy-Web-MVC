using HacomShop.Web.Data; 
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class HangSanXuatController : Controller
    {
        private readonly IHangSanXuatRepository _hangSanXuatRepository;
        private readonly HacomDbContext _context; 

        public HangSanXuatController(IHangSanXuatRepository hangSanXuatRepository, HacomDbContext context)
        {
            _hangSanXuatRepository = hangSanXuatRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _hangSanXuatRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }

        [HttpPost]
        public IActionResult Create(HangSanXuat model)
        {
            try
            {
                model.MaHang = model.MaHang?.Trim();
                model.TenHang = model.TenHang?.Trim();
                ModelState.Remove("SanPhams");

                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Dữ liệu không hợp lệ, vui lòng kiểm tra lại!";
                    return RedirectToAction(nameof(Index));
                }

                if (_hangSanXuatRepository.CheckExists(model.MaHang))
                {
                    TempData["ErrorMessage"] = $"Mã hãng '{model.MaHang}' đã tồn tại trong hệ thống. Vui lòng nhập mã khác!";
                    return RedirectToAction(nameof(Index));
                }

                _hangSanXuatRepository.Add(model);
                TempData["SuccessMessage"] = "Thêm Hãng sản xuất thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(HangSanXuat model)
        {
            try
            {
                model.TenHang = model.TenHang?.Trim();
                ModelState.Remove("SanPhams");

                _hangSanXuatRepository.Update(model);
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            try
            {
                bool coSanPhamThuocHang = _context.SanPhams.Any(x => x.MaHang == id);

                if (coSanPhamThuocHang)
                {
                    TempData["ErrorMessage"] = "Không thể xóa! Hãng sản xuất này hiện đang có các Sản phẩm áp dụng.";
                    return RedirectToAction(nameof(Index));
                }

                _hangSanXuatRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa Hãng sản xuất thành công.";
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