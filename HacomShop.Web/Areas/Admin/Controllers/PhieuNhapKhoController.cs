using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;
using HacomShop.Web.Infrastructure;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [HasPermission("Kho")]
    public class PhieuNhapKhoController : BaseAdminController
    {
        private readonly IPhieuNhapKhoRepository _phieuNhapKhoRepository;
        private readonly HacomDbContext _context;

        public PhieuNhapKhoController(IPhieuNhapKhoRepository phieuNhapKhoRepository, HacomDbContext context)
        {
            _phieuNhapKhoRepository = phieuNhapKhoRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, string maKho, int page = 1)
        {
            int pageSize = 10;
            var result = _phieuNhapKhoRepository.GetPaging(searchString, maKho, page, pageSize);

            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.CurrentSearchString = searchString;
            
            ViewBag.CurrentMaKho = maKho;
            ViewBag.KhoList = new SelectList(_phieuNhapKhoRepository.LayDanhSachKho(), "MaKho", "TenKho", maKho);

            return View(result);
        }

        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var phieu = _phieuNhapKhoRepository.GetDetails(id);
            if (phieu == null) return NotFound();

            return View(phieu);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.NhaCungCapList = new SelectList(_phieuNhapKhoRepository.LayDanhSachNhaCungCap(), "MaNhaCungCap", "TenNhaCungCap");
            ViewBag.KhoList = new SelectList(_phieuNhapKhoRepository.LayDanhSachKho(), "MaKho", "TenKho");
            ViewBag.SanPhamList = _phieuNhapKhoRepository.LayDanhSachSanPhamRanhGioi();

            var currentNhanVien = await GetCurrentNhanVienAsync();
            ViewBag.TenNhanVienHienTai = currentNhanVien != null ? currentNhanVien.TenNhanVien : "Thủ kho hệ thống";
            ViewBag.MaNhanVienHienTai = CurrentMaNhanVien;

            ViewBag.MaPhieuTuDong = "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PhieuNhapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng kiểm tra lại các thông tin bắt buộc!";
                NapLaiDuLieuGiaoDien(model);
                return View(model);
            }

            if (model.ChiTiet == null || !model.ChiTiet.Any())
            {
                TempData["ErrorMessage"] = "Phiếu nhập phải có ít nhất 1 sản phẩm!";
                NapLaiDuLieuGiaoDien(model);
                return View(model);
            }

            foreach (var item in model.ChiTiet)
            {
                int soLuongThucTe = item.SerialNumbers?.Count(s => !string.IsNullOrWhiteSpace(s)) ?? 0;
                if(soLuongThucTe > 0 && soLuongThucTe != item.SoLuong)
                {
                    TempData["ErrorMessage"] = $"Lỗi: Sản phẩm '{item.MaSanPham}' đang bị lệch với số lượng serial, vui lòng thử lại.";
                    NapLaiDuLieuGiaoDien(model);
                    return View(model);
                }
                if (item.SoLuong <= 0 || item.DonGia < 0)
                {
                    TempData["ErrorMessage"] = $"Lỗi: Sản phẩm '{item.MaSanPham}' sai số lượng hoặc đơn giá!";
                    NapLaiDuLieuGiaoDien(model);
                    return View(model);
                }
            }

            string nguoiLapPhieu = CurrentMaNhanVien;
            string errorResult = _phieuNhapKhoRepository.TaoPhieuNhap(model, nguoiLapPhieu);

            if (string.IsNullOrEmpty(errorResult))
            {
                TempData["SuccessMessage"] = "Nhập kho thành công Phiếu: " + model.MaPhieuNhap;
                return RedirectToAction(nameof(Details), new { id = model.MaPhieuNhap });
            }
            else
            {
                TempData["ErrorMessage"] = "Lỗi nghiêm khi nhập kho: " + errorResult;
                NapLaiDuLieuGiaoDien(model);
                return View(model);
            }
        }

        private void NapLaiDuLieuGiaoDien(PhieuNhapViewModel model)
        {
            ViewBag.NhaCungCapList = new SelectList(_phieuNhapKhoRepository.LayDanhSachNhaCungCap(), "MaNhaCungCap", "TenNhaCungCap");
            ViewBag.KhoList = new SelectList(_phieuNhapKhoRepository.LayDanhSachKho(), "MaKho", "TenKho");
            ViewBag.SanPhamList = _phieuNhapKhoRepository.LayDanhSachSanPhamRanhGioi();

            ViewBag.MaNhanVienHienTai = CurrentMaNhanVien;
            var currentNhanVien = _context.NhanViens.Find(CurrentMaNhanVien);
            ViewBag.TenNhanVienHienTai = currentNhanVien != null ? currentNhanVien.TenNhanVien : "Thủ kho hệ thống";

            ViewBag.MaPhieuTuDong = model.MaPhieuNhap; 
        }
    }
}