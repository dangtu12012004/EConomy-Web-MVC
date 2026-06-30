using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HacomShop.Web.Infrastructure;
using System;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BanHang")] 
    public class DanhGiaSanPhamController : Controller
    {
        private readonly IDanhGiaSanPhamRepository _reviewRepo;

        public DanhGiaSanPhamController(IDanhGiaSanPhamRepository reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public IActionResult Index()
        {
            var reviews = _reviewRepo.GetAllReviews();
            return View(reviews);
        }

        [HttpPost]
        public IActionResult DeleteReview(int id)
        {
            _reviewRepo.Delete(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult ReplyReview(int id, string phanHoi)
        {
            try
            {
                var review = _reviewRepo.GetById(id);
                if (review != null)
                {
                    review.PhanHoiCuaShop = phanHoi?.Trim();
                    review.NgayPhanHoi = DateTime.Now;

                    _reviewRepo.Update(review);
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy đánh giá này." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}