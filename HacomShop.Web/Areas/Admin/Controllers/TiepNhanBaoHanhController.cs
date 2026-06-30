using HacomShop.Web.Common;
using HacomShop.Web.Infrastructure;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("KyThuat")]
    public class TiepNhanBaoHanhController : BaseAdminController
    {
        private readonly ITiepNhanBaoHanhRepository _repository;
        private readonly IBaoHanhRepository _baoHanhRepository;

        public TiepNhanBaoHanhController(ITiepNhanBaoHanhRepository repository, IBaoHanhRepository baoHanhRepository)
        {
            _repository = repository;
            _baoHanhRepository = baoHanhRepository;
        }

        [HttpGet]
        public IActionResult Create()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string randomPart = new Random().Next(10000, 99999).ToString();
            ViewBag.MaPhieuTuDong = $"PYCXL{datePart}.{randomPart}";
            ViewBag.DanhSachSanPham = new SelectList(_repository.LayDanhSachSanPham(), "MaSanPham", "TenSanPham");

            return View();
        }

        [HttpPost]
        public IActionResult Create(PhieuTiepNhan model)
        {
            try
            {
                string currentMaNV = User.Identity?.Name;

                if (string.IsNullOrEmpty(currentMaNV))
                {
                    TempData["ErrorMessage"] = "Không thể xác định tài khoản người dùng, vui lòng đăng nhập lại!";
                    NapLaiDuLieuGiaoDien(model.MaPhieuTiepNhan);
                    return View(model);
                }

                var fieldsToIgnore = new[] { "NhanVien", "MaNhanVien", "PhieuXuatTraBaoHanh" };
                foreach (var field in fieldsToIgnore) ModelState.Remove(field);

                if (model.ChiTietTiepNhans != null)
                {
                    model.ChiTietTiepNhans = model.ChiTietTiepNhans.Where(c => !string.IsNullOrEmpty(c.Serial)).ToList();

                    for (int i = 0; i < model.ChiTietTiepNhans.Count; i++)
                    {
                        ModelState.Remove($"ChiTietTiepNhans[{i}].PhieuTiepNhan");
                        ModelState.Remove($"ChiTietTiepNhans[{i}].SanPham");
                        ModelState.Remove($"ChiTietTiepNhans[{i}].MaPhieuTiepNhan");
                    }
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    TempData["ErrorMessage"] = "Dữ liệu nhập không hợp lệ: " + string.Join(" | ", errors);
                    NapLaiDuLieuGiaoDien(model.MaPhieuTiepNhan);
                    return View(model);
                }

                model.NgayTiepNhan = DateTime.Now;
                model.TrangThai = 1; // Mới tiếp nhận
                model.MaNhanVien = currentMaNV;

                bool isSuccess = _repository.ThemPhieuTiepNhan(model);

                if (isSuccess)
                {
                    TempData["SuccessMessage"] = "Đã lập phiếu tiếp nhận thành công!";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu phiếu vào cơ sở dữ liệu!";
                    NapLaiDuLieuGiaoDien(model.MaPhieuTiepNhan);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                NapLaiDuLieuGiaoDien(model.MaPhieuTiepNhan);
                return View(model);
            }
        }

        private void NapLaiDuLieuGiaoDien(string maPhieu)
        {
            ViewBag.MaPhieuTuDong = maPhieu;
            ViewBag.DanhSachSanPham = new SelectList(_repository.LayDanhSachSanPham(), "MaSanPham", "TenSanPham");
        }

        [HttpGet]
        public IActionResult GetProductBySerial(string serial)
        {
            if (string.IsNullOrEmpty(serial)) return Json(new { success = false });

            var maSanPham = _repository.LayMaSanPhamTuSerial(serial.Trim());

            if (!string.IsNullOrEmpty(maSanPham))
            {
                return Json(new { success = true, maSanPham = maSanPham });
            }

            return Json(new { success = false, message = "Không tìm thấy mã Serial này trong hệ thống!" });
        }

        [HttpGet]
        public IActionResult TraCuuLichSuMua(string sdt)
        {
            if (string.IsNullOrEmpty(sdt)) return Json(new { success = false });

            var lichSu = _baoHanhRepository.TraCuuBaoHanh(sdt);

            if (lichSu.Any())
            {
                var data = lichSu.Select(item => new {
                    tenKhachHang = item.HoTenKhachHang,
                    soDienThoai = item.SoDienThoai,
                    diaChi = item.DiaChi,
                    maSanPham = item.MaSanPham,
                    tenSanPham = item.TenSanPham,
                    serial = item.SoSerial,
                    ngayMua = item.NgayMua.ToString("dd/MM/yyyy"),
                    ngayNhanHang = item.NgayNhanHang.HasValue ? item.NgayNhanHang.Value.ToString("dd/MM/yyyy") : "Tại quầy",
                    hanBaoHanh = item.NgayHetHan.ToString("dd/MM/yyyy"),
                    trangThaiBaoHanh = item.ConBaoHanh ? "Còn bảo hành" : "Hết hạn (Tính phí)"
                });

                return Json(new { success = true, data = data });
            }
            return Json(new { success = false, message = "Không tìm thấy lịch sử mua hàng hoặc thông tin bảo hành cho số điện thoại này!" });
        }

        [HttpGet]
        public IActionResult Index(string searchString, int? status, int? hinhThuc, int page = 1)
        {
            int pageSize = 10;
            var query = _repository.LayDanhSachPhieuTiepNhan(searchString, status, hinhThuc);
            var danhSach = query.ToPageResult(page, pageSize);

            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentHinhThuc = hinhThuc;

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieu = _repository.LayChiTietPhieu(id);
            if (phieu == null) return NotFound();

            return View(phieu);
        }

        [HttpGet]
        public IActionResult Print(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieu = _repository.LayChiTietPhieu(id);
            if (phieu == null) return NotFound();

            return View(phieu);
        }
    }
}