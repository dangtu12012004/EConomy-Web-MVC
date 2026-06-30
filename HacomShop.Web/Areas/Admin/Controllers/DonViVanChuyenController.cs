using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BanHang")]
    public class DonViVanChuyenController : Controller
    {
        private readonly IDonViVanChuyenRepository _dvvcRepo;

        public DonViVanChuyenController(IDonViVanChuyenRepository dvvcRepo)
        {
            _dvvcRepo = dvvcRepo;
        }

        public async Task<IActionResult> Index(string searchTerm, bool? status)
        {
            var list = await _dvvcRepo.SearchAsync(searchTerm, status);

            ViewBag.CurrentSearch = searchTerm;
            ViewBag.CurrentStatus = status;

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonViVanChuyen model)
        {
            ModelState.Remove("PhieuGiaoHangs");

            if (ModelState.IsValid)
            {
                if (await _dvvcRepo.CreateAsync(model))
                {
                    TempData["Success"] = "Thêm đơn vị vận chuyển thành công!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = "Không thể lưu vào cơ sở dữ liệu.";
            }
            else
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Dữ liệu không hợp lệ: " + errors;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonViVanChuyen model)
        {
            if (id != model.Id) return NotFound();

            ModelState.Remove("PhieuGiaoHangs");

            if (ModelState.IsValid)
            {
                if (model.IsActive == false)
                {
                    bool hasPending = await _dvvcRepo.HasPendingDeliveriesAsync(id);
                    if (hasPending)
                    {
                        TempData["Error"] = "Không thể ngừng hoạt động đơn vị này vì đang có đơn hàng trong quá trình vận chuyển!";
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (await _dvvcRepo.UpdateAsync(model))
                {
                    TempData["Success"] = "Cập nhật thành công!";
                }
                else
                {
                    TempData["Error"] = "Có lỗi xảy ra khi cập nhật database.";
                }
            }
            else
            {
                TempData["Error"] = "Dữ liệu nhập vào không hợp lệ.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            bool hasPending = await _dvvcRepo.HasPendingDeliveriesAsync(id);
            if (hasPending)
            {
                TempData["Error"] = "Không thể xóa đơn vị này do đang có đơn hàng chưa hoàn thành!";
                return Json(new { success = false }); 
            }

            var result = await _dvvcRepo.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "Đã xóa đơn vị vận chuyển thành công.";
                return Json(new { success = true });
            }

            TempData["Error"] = "Không thể xóa đơn vị này. Vui lòng thử lại sau!";
            return Json(new { success = false });
        }
    }
}