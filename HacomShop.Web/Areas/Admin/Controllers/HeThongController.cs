using HacomShop.Web.Repositories;
using HacomShop.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HeThongController : Controller
    {
        private readonly SystemService _systemService;

        public HeThongController(SystemService systemService)
        {
            _systemService = systemService;
        }

        public IActionResult Index()
        {
            try
            {
                var files = _systemService.GetBackupFiles();
                return View(files);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi đọc thư mục sao lưu: " + ex.Message;
                return View(new System.Collections.Generic.List<string>());
            }
        }

        [HttpPost]
        public IActionResult CreateBackup()
        {
            try
            {
                string fileName = _systemService.BackupDatabase();
                TempData["SuccessMessage"] = $"Sao lưu dữ liệu thành công! File: {fileName}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi sao lưu hệ thống: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RestoreSystem(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                TempData["ErrorMessage"] = "Vui lòng chọn một file hợp lệ để phục hồi.";
                return RedirectToAction("Index");
            }

            try
            {
                _systemService.RestoreDatabase(fileName);
                TempData["SuccessMessage"] = $"Phục hồi hệ thống về trạng thái của file [{fileName}] thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi phục hồi hệ thống: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}