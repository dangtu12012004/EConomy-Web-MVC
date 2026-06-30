using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using HacomShop.Web.Infrastructure;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Kho")]
    public class PhieuNhapLaiController : Controller
    {
        private readonly IPhieuNhapLaiRepository _repo;
        private readonly IDonHangRepository _donHangRepo;
        private readonly HacomDbContext _context;

        public PhieuNhapLaiController(IPhieuNhapLaiRepository repo, IDonHangRepository donHangRepo, HacomDbContext context)
        {
            _repo = repo;
            _donHangRepo = donHangRepo;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _repo.GetPaging(searchString, page, pageSize);
            ViewBag.CurrentSearchString = searchString;
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            string datePart = DateTime.Now.ToString("ddMMyy");
            string randomPart = new Random().Next(100, 999).ToString();
            ViewBag.MaPhieuTuDong = $"PNL{datePart}.{randomPart}";

            string currentUsername = User.Identity?.Name ?? "";
            var nhanVienDangNhap = _context.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == currentUsername);
            ViewBag.TenNhanVien = nhanVienDangNhap != null ? nhanVienDangNhap.TenNhanVien : "Quản trị viên";

            return View();
        }

        [HttpPost]
        public IActionResult Create(PhieuNhapLai model)
        {
            try
            {
                string currentUsername = User.Identity?.Name ?? "";
                var nhanVienDangNhap = _context.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == currentUsername);
                model.MaNhanVien = nhanVienDangNhap != null ? nhanVienDangNhap.MaNhanVien : "NV001";

                ModelState.Remove("MaNhanVien");
                ModelState.Remove("NhanVien");
                ModelState.Remove("DonHang");
                ModelState.Remove("ChiTietNhapLais");

                model.NgayLapPhieu = DateTime.Now;
                model.TrangThai = 1; // 1: Đã hoàn tất nhập lại

                if (string.IsNullOrEmpty(model.GhiChu))
                {
                    model.GhiChu = "Nhập lại hàng từ khách hàng";
                }

                if (model.ChiTietNhapLais != null)
                {
                    model.ChiTietNhapLais = model.ChiTietNhapLais.Where(c => !string.IsNullOrEmpty(c.MaSanPham)).ToList();
                }

                if (model.ChiTietNhapLais == null || !model.ChiTietNhapLais.Any())
                {
                    TempData["ErrorMessage"] = "Vui lòng chọn ít nhất 1 sản phẩm để nhập lại!";
                    return RedirectToAction("Create");
                }

                model.TongTienHoanTra = model.ChiTietNhapLais.Sum(x => x.SoTienHoanTra);

                bool isSuccess = _repo.Create(model);

                if (isSuccess)
                {
                    TempData["SuccessMessage"] = "Đã lưu phiếu nhập lại thành công! Kho hàng đã được cập nhật.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi lưu vào CSDL.";
                    return RedirectToAction("Create");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("Create");
            }
        }

        [HttpGet]
        public IActionResult TraCuuHangTra(string loaiTraCuu, string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
                return Json(new { success = false, message = "Vui lòng nhập từ khóa tra cứu!" });

            var resultData = _repo.TraCuuThongTinHoanTra(loaiTraCuu, tuKhoa);

            return Json(resultData);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var phieu = _repo.GetById(id);
            if (phieu == null) return NotFound();
            return View(phieu);
        }
    }
}