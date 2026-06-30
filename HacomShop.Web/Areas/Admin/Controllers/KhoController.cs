using System;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class KhoController : Controller
    {
        private readonly IKhoRepository _khoRepository;

        public KhoController(IKhoRepository khoRepository)
        {
            _khoRepository = khoRepository;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _khoRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Kho model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại!" });
            }

            try
            {
                if (_khoRepository.CheckExists(model.MaKho))
                {
                    return Json(new { success = false, message = "Mã kho này đã tồn tại trong hệ thống, vui lòng nhập mã khác!" });
                }

                _khoRepository.Add(model);

                TempData["SuccessMessage"] = "Thêm Kho bãi thành công!";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi thêm: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Kho model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Dữ liệu cập nhật không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _khoRepository.Update(model);
                TempData["SuccessMessage"] = "Cập nhật thông tin Kho thành công!";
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
                _khoRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa Kho thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}