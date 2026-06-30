using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HacomShop.Web.Infrastructure;
using System;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("KyThuat")]
    public class PhieuXuatTraBaoHanhController : BaseAdminController
    {
        private readonly IPhieuXuatTraBaoHanhRepository _repository;
        private readonly HacomDbContext _context;

        public PhieuXuatTraBaoHanhController(IPhieuXuatTraBaoHanhRepository repository, HacomDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet]
        public IActionResult Create(string maPhieuTiepNhan)
        {
            if (string.IsNullOrEmpty(maPhieuTiepNhan)) return NotFound();

            try
            {
                string currentMaNV = User.Identity?.Name;

                if (string.IsNullOrEmpty(currentMaNV))
                {
                    TempData["ErrorMessage"] = "Không thể xác định tài khoản người dùng, vui lòng đăng nhập lại!";
                    return RedirectToAction("Index", "TiepNhanBaoHanh");
                }

                var model = _repository.PreparePhieuXuatTra(maPhieuTiepNhan, currentMaNV);

                var phieuCu = _context.PhieuTiepNhans.FirstOrDefault(p => p.MaPhieuTiepNhan == maPhieuTiepNhan);
                if (phieuCu != null)
                {
                    model.DienGiai = phieuCu.GhiChu;
                }

                ViewBag.SanPhamList = new SelectList(_context.SanPhams.ToList(), "MaSanPham", "TenSanPham");

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khởi tạo phiếu: " + ex.Message;
                return RedirectToAction("Index", "TiepNhanBaoHanh");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PhieuXuatTraBaoHanh model)
        {
            try
            {
                model.MaNhanVien = User.Identity?.Name ?? model.MaNhanVien;
                model.NgayXuatTra = DateTime.Now;
                ModelState.Remove("NhanVien");
                ModelState.Remove("PhieuTiepNhan");

                if (model.ChiTietPhieuXuatTras != null)
                {
                    for (int i = 0; i < model.ChiTietPhieuXuatTras.Count; i++)
                    {
                        ModelState.Remove($"ChiTietPhieuXuatTras[{i}].PhieuXuatTraBaoHanh");
                        ModelState.Remove($"ChiTietPhieuXuatTras[{i}].SanPhamCu");
                        ModelState.Remove($"ChiTietPhieuXuatTras[{i}].SanPhamMoi");
                        ModelState.Remove($"ChiTietPhieuXuatTras[{i}].MaPhieuXuatTra");
                    }
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    TempData["ErrorMessage"] = "Dữ liệu nhập không hợp lệ: " + string.Join(" | ", errors);
                    ViewBag.SanPhamList = new SelectList(_context.SanPhams.ToList(), "MaSanPham", "TenSanPham");
                    return View(model);
                }

                if (_repository.TaoPhieuXuatTra(model))
                {
                    TempData["SuccessMessage"] = "Đã lập Phiếu Xuất Trả và hoàn thành quy trình bảo hành!";
                    return RedirectToAction(nameof(Details), new { id = model.MaPhieuXuatTra });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi lưu phiếu: " + (ex.InnerException?.Message ?? ex.Message);
            }

            ViewBag.SanPhamList = new SelectList(_context.SanPhams.ToList(), "MaSanPham", "TenSanPham");
            return View(model);
        }

        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var model = _repository.LayChiTietPhieu(id);
            if (model == null) return NotFound();
            return View(model);
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _repository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;

            return View(result.Items);
        }
    }
}