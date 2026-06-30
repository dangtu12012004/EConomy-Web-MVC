using HacomShop.Web.Data;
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
    [HasPermission("KyThuat")]
    public class PhieuSuaChuaDichVuController : Controller
    {
        private readonly IPhieuSuaChuaDichVuRepository _repository;
        private readonly HacomDbContext _context;

        public PhieuSuaChuaDichVuController(IPhieuSuaChuaDichVuRepository repository, HacomDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new PhieuSuaChuaDichVu
            {
                MaPhieuSuaChua = "PSC" + DateTime.Now.ToString("yyMMdd.HHmmss"),
                NgayLapPhieu = DateTime.Now,
                TrangThai = 1, // 1: Chờ kiểm tra/báo giá
                TongTienDuKien = 0
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PhieuSuaChuaDichVu model)
        {
            try
            {
                string currentUsername = User.Identity?.Name ?? "";
                var nhanVienDangNhap = _context.NhanViens
                    .FirstOrDefault(nv => nv.MaNhanVien == currentUsername);
 
                model.MaNhanVien = nhanVienDangNhap != null ? nhanVienDangNhap.MaNhanVien : "NV001";
                model.NgayLapPhieu = DateTime.Now;
                model.TrangThai = 1; // 1: Chờ kiểm tra/báo giá

                ModelState.Remove("MaNhanVien");
                ModelState.Remove("NhanVien");
                ModelState.Remove("ChiTietSuaChuas");

                if (ModelState.IsValid)
                {
                    if (_repository.TaoPhieu(model))
                    {
                        TempData["SuccessMessage"] = "Tiếp nhận thiết bị dịch vụ thành công! Vui lòng chuyển máy cho kỹ thuật kiểm tra.";
                        return RedirectToAction("Index"); 
                    }
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    TempData["ErrorMessage"] = "Lỗi xác thực dữ liệu: " + string.Join("; ", errors);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi lưu Database: " + (ex.InnerException?.Message ?? ex.Message);
            }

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

        public IActionResult BaoGia(string id)
        {
            var model = _repository.GetById(id);
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        public IActionResult ThemChiTiet(ChiTietSuaChuaDichVu model)
        {
            try
            {
                _repository.ThemChiTietBaoGia(model);
                TempData["SuccessMessage"] = "Đã thêm hạng mục vào báo giá!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm: " + ex.Message;
            }
            return RedirectToAction(nameof(BaoGia), new { id = model.MaPhieuSuaChua });
        }

        [HttpPost]
        public IActionResult XoaChiTiet(int idChiTiet, string idPhieu)
        {
            _repository.XoaChiTietBaoGia(idChiTiet);
            TempData["SuccessMessage"] = "Đã xóa hạng mục!";
            return RedirectToAction(nameof(BaoGia), new { id = idPhieu });
        }

        [HttpPost]
        public IActionResult ChuyenTrangThai(string idPhieu, int trangThai)
        {
            _repository.CapNhatTrangThai(idPhieu, trangThai);
            string tb = trangThai == 2 ? "Khách đã đồng ý sửa. Bắt đầu tiến hành!" :
                        trangThai == 3 ? "Khách từ chối sửa. Đã đóng phiếu!" : "Đã hoàn thành sửa chữa!";
            TempData["SuccessMessage"] = tb;
            return RedirectToAction(nameof(BaoGia), new { id = idPhieu });
        }

        [HttpGet]
        public IActionResult XemHoaDon(string id) //mã phiếu sửa
        {
            var hoadon = _context.HoaDonSuaChuas.FirstOrDefault(h => h.MaPhieuSuaChua == id);

            if (hoadon != null)
            {
                return RedirectToAction("Details", "HoaDonSuaChua", new { area = "Admin", id = hoadon.MaHoaDon });
            }

            TempData["ErrorMessage"] = "Không tìm thấy hóa đơn của phiếu này (Có thể chưa thanh toán)!";
            return RedirectToAction("Index");
        }

        //in phiếu sửa chữa, báo giá
        [HttpGet]
        public IActionResult Print(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieu = _repository.GetById(id);

            if (phieu == null) return NotFound();

            return View(phieu);
        }
    }
}