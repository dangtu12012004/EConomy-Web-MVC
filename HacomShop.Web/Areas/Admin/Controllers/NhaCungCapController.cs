using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class NhaCungCapController : Controller
    {
        private readonly INhaCungCapRepository _nhaCungCapRepository;

        public NhaCungCapController(INhaCungCapRepository nhaCungCapRepository)
        {
            _nhaCungCapRepository = nhaCungCapRepository;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 5;
            var result = _nhaCungCapRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;

            return View(result.Items);
        }

        [HttpPost]
        public IActionResult Create(NhaCungCap model)
        {
            if (_nhaCungCapRepository.CheckExists(model.MaNhaCungCap))
            {
                ViewBag.DuplicateError = $"Mã nhà cung cấp '{model.MaNhaCungCap}' đã tồn tại, vui lòng nhập mã khác!";
                ModelState.AddModelError("MaNhaCungCap", "Trùng mã");
            }

            if (!ModelState.IsValid)
            {
                int pageSize = 5;
                var result = _nhaCungCapRepository.GetPaging(null, 1, pageSize);
                ViewBag.CurrentPage = result.CurrentPage;
                ViewBag.TotalPages = result.TotalPages;

                ViewBag.FailedModel = model;

                return View("Index", result.Items);
            }

            try
            {
                _nhaCungCapRepository.Add(model);
                TempData["SuccessMessage"] = "Thêm Nhà cung cấp thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Edit(NhaCungCap model)
        {
            try
            {
                _nhaCungCapRepository.Update(model);
                TempData["SuccessMessage"] = "Cập nhật Nhà cung cấp thành công!";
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
                _nhaCungCapRepository.Delete(id);
                TempData["SuccessMessage"] = "Đã xóa Nhà cung cấp thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}