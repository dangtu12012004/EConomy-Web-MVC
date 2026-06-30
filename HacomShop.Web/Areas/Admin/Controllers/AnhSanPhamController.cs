using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class AnhSanPhamController : Controller
    {
        private readonly IAnhSanPhamRepository _imageRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly HacomDbContext _context;

        public AnhSanPhamController(IAnhSanPhamRepository imageRepo, IWebHostEnvironment webHostEnvironment, HacomDbContext context)
        {
            _imageRepo = imageRepo;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImages(string maSp, List<IFormFile> files)
        {
            try
            {
                if (files == null || files.Count == 0)
                    return Json(new { success = false, message = "Chưa có ảnh nào được chọn!" });

                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "sanpham");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        var anhSp = new AnhSanPham { MaSanPham = maSp, DuongDan = uniqueFileName };
                        _imageRepo.Add(anhSp);
                    }
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Lỗi Code: " + realError });
            }
        }

        [HttpPost]
        public IActionResult DeleteImage(int id)
        {
            try
            {
                var anh = _context.AnhSanPhams.Find(id);
                if (anh != null)
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images/sanpham", anh.DuongDan);
                    if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                }

                _imageRepo.Delete(id);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
