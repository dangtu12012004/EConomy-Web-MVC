using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using HacomShop.Web.Infrastructure;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class KiemKeController : BaseAdminController
    {
        private readonly HacomDbContext _context;
        private readonly IKiemKeRepository _kiemKeRepository;

        public KiemKeController(HacomDbContext context, IKiemKeRepository kiemKeRepository)
        {
            _context = context;
            _kiemKeRepository = kiemKeRepository;
        }

        [HttpGet]
        public IActionResult Create(string maKho)
        {
            ViewBag.KhoList = new SelectList(_context.Khos.ToList(), "MaKho", "TenKho", maKho);
            ViewBag.MaKhoSelected = maKho;

            List<TonKhoHeThongViewModel> chiTietKiemKe = new List<TonKhoHeThongViewModel>();
            if (!string.IsNullOrEmpty(maKho))
            {
                chiTietKiemKe = _kiemKeRepository.LayTonKhoHeThong(maKho);
            }

            return View(chiTietKiemKe);
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 10; 

            var query = _context.PhieuKiemKes
                .Include(p => p.Kho)
                .Include(p => p.NhanVien)
                .OrderByDescending(p => p.NgayKiemKe);

            var danhSach = query.ToPageResult(page, pageSize);

            return View(danhSach);
        }
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieuKiemKe = _context.PhieuKiemKes
                .Include(p => p.Kho)
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietKiemKes)
                    .ThenInclude(ct => ct.SanPham)
                    .ThenInclude(sp => sp.DonViTinh)
                .FirstOrDefault(p => p.MaPhieuKiemKe == id);

            if (phieuKiemKe == null) return NotFound();

            return View(phieuKiemKe);
        }

        [HttpPost]
        public IActionResult SaveKiemKe(PhieuKiemKe model)
        {
            if (model.ChiTietKiemKes == null || !model.ChiTietKiemKes.Any())
            {
                TempData["ErrorMessage"] = "Không có sản phẩm nào trong kho để kiểm kê!";
                return RedirectToAction("Create", new { maKho = model.MaKho });
            }

            ModelState.Remove("Kho");
            ModelState.Remove("NhanVien");
            ModelState.Remove("MaNhanVien");
            for (int i = 0; i < model.ChiTietKiemKes.Count; i++)
            {
                ModelState.Remove($"ChiTietKiemKes[{i}].SanPham");
                ModelState.Remove($"ChiTietKiemKes[{i}].PhieuKiemKe");
                ModelState.Remove($"ChiTietKiemKes[{i}].MaPhieuKiemKe");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ: " + string.Join(" | ", errors);
                return RedirectToAction("Create", new { maKho = model.MaKho });
            }

            foreach (var item in model.ChiTietKiemKes)
            {
                if (item.SoLuongThucTe < 0)
                {
                    TempData["ErrorMessage"] = $"Lỗi bảo mật: Sản phẩm '{item.MaSanPham}' có số lượng âm. Từ chối!";
                    return RedirectToAction("Create", new { maKho = model.MaKho });
                }
            }

            try
            {
                _kiemKeRepository.LuuPhieuKiemKeNhaps(model, User.Identity.Name);

                TempData["SuccessMessage"] = "Đã lưu phiếu kiểm kê nháp thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("Create", new { maKho = model.MaKho });
            }
        }

        [HttpPost]
        public IActionResult CanBangKho(string maPhieuKiemKe)
        {
            try
            {
                _kiemKeRepository.CanBangKhoVaChotPhieu(maPhieuKiemKe);

                TempData["SuccessMessage"] = "Đã chốt phiếu, cập nhật tồn kho web và xuất hao hụt thành công!";
                return RedirectToAction("Details", new { id = maPhieuKiemKe });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Index"); 
            }
        }
        public IActionResult Print(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieuKiemKe = _context.PhieuKiemKes
                .Include(p => p.Kho)
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietKiemKes)
                    .ThenInclude(ct => ct.SanPham)
                        .ThenInclude(sp => sp.DonViTinh)
                .FirstOrDefault(p => p.MaPhieuKiemKe == id);

            if (phieuKiemKe == null) return NotFound();

            return View(phieuKiemKe);
        }
    }
}