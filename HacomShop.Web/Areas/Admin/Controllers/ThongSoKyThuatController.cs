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
    public class ThongSoKyThuatController : Controller
    {
        private readonly IThongSoKyThuatRepository _specRepo;

        public ThongSoKyThuatController(IThongSoKyThuatRepository specRepo)
        {
            _specRepo = specRepo;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSpec(string maSp, string ten, string giaTri)
        {
            try
            {
                if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(giaTri))
                    return Json(new { success = false, message = "Tên và Giá trị không được để trống!" });

                var spec = new ThongSoKyThuat
                {
                    MaSanPham = maSp,
                    TenThongSo = ten,
                    GiaTri = giaTri
                };

                _specRepo.Add(spec);

                return Json(new { success = true, id = spec.Id });
            }
            catch (Exception ex)
            {
                string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Lỗi Database: " + realError });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSpec(int id)
        {
            try
            {
                _specRepo.Delete(id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}