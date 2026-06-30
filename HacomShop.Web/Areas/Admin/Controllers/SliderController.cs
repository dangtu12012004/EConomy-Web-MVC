using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderRepository _sliderRepo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SliderController(ISliderRepository sliderRepo, IWebHostEnvironment webHostEnvironment)
        {
            _sliderRepo = sliderRepo;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderRepo.GetAllSlidersAsync();
            return View(sliders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider model, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string path = Path.Combine(wwwRootPath, @"images/sliders", fileName);

                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }
                    model.HinhAnh = fileName;
                }

                await _sliderRepo.AddAsync(model);
                TempData["Success"] = "Thêm banner thành công!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Dữ liệu không hợp lệ, vui lòng kiểm tra lại.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, bool status)
        {
                await _sliderRepo.UpdateStatusAsync(id, status);
                return Json(new { success = true });
            
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var slider = await _sliderRepo.GetByIdAsync(id);
                if (slider != null)
                {
                    if (!string.IsNullOrEmpty(slider.HinhAnh))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/sliders", slider.HinhAnh);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    await _sliderRepo.DeleteAsync(id);
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy banner" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Slider model, IFormFile? imageFile)
        {
            var slider = await _sliderRepo.GetByIdAsync(model.Id);
            if (slider == null) return NotFound();

            if (ModelState.IsValid)
            {
                slider.TieuDe = model.TieuDe;
                slider.MoTa = model.MoTa;
                slider.LinkLienKet = model.LinkLienKet;
                slider.ThuTu = model.ThuTu;
                slider.HienThi = model.HienThi;

                if (imageFile != null)
                {
                    var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, "images/sliders", slider.HinhAnh);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string newPath = Path.Combine(_webHostEnvironment.WebRootPath, "images/sliders", fileName);
                    using (var stream = new FileStream(newPath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    slider.HinhAnh = fileName;
                }

                await _sliderRepo.UpdateAsync(slider);
                TempData["Success"] = "Cập nhật Banner thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}