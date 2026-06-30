using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using HacomShop.Web.Infrastructure;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class ThanhLyController : BaseAdminController
    {
        private readonly IThanhLyRepository _thanhLyRepository;

        public ThanhLyController(IThanhLyRepository thanhLyRepository)
        {
            _thanhLyRepository = thanhLyRepository;
        }

        [HttpGet]
         
        public IActionResult Create()
        {
            var danhSachHangLoi = _thanhLyRepository.LayDanhSachHangLoiHong();
            ViewBag.MaPhieuTuDong = "TL" + DateTime.Now.ToString("ddMMyyHHmm");
            return View(danhSachHangLoi);
        }

        [HttpPost]
        public IActionResult SaveThanhLy(PhieuThanhLy model)
        {
            try
            {
                ModelState.Remove("NhanVien");
                ModelState.Remove("MaNhanVien"); 
                if (model.ChiTietPhieuThanhLys != null)
                {
                    for (int i = 0; i < model.ChiTietPhieuThanhLys.Count; i++)
                    {
                        ModelState.Remove($"ChiTietPhieuThanhLys[{i}].PhieuThanhLy");
                        ModelState.Remove($"ChiTietPhieuThanhLys[{i}].SanPham");
                        ModelState.Remove($"ChiTietPhieuThanhLys[{i}].MaPhieuThanhLy");
                    }
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    TempData["ErrorMessage"] = "Dữ liệu không hợp lệ: " + string.Join(" | ", errors);
                    return RedirectToAction("Create");
                }

                string currentUsername = User.Identity?.Name ?? "";

                _thanhLyRepository.TaoPhieuThanhLy(model, currentUsername);

                TempData["SuccessMessage"] = "Đã xuất thanh lý thành công! Các sản phẩm đã được xóa khỏi danh sách tồn kho lỗi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Create");
            }
        }
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var danhSach = _thanhLyRepository.GetPaging(page, pageSize);
            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            var phieu = _thanhLyRepository.GetById(id);
            if (phieu == null) return NotFound();
            return View(phieu);
        }

        public IActionResult Print(string id)
        {
            var phieu = _thanhLyRepository.GetById(id);
            if (phieu == null) return NotFound();
            return View(phieu);
        }
    }
}