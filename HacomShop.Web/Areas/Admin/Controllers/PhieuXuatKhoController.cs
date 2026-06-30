using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HacomShop.Web.Infrastructure;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [HasPermission("Kho")]
    public class PhieuXuatKhoController : BaseAdminController 
    {
        private readonly IPhieuXuatKhoRepository _phieuXuatKhoRepository;
        private readonly HacomDbContext _context;

        public PhieuXuatKhoController(IPhieuXuatKhoRepository phieuXuatKhoRepository, HacomDbContext context)
        {
            _phieuXuatKhoRepository = phieuXuatKhoRepository;
            _context = context;
        }

        public IActionResult Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var result = _phieuXuatKhoRepository.GetPaging(searchString, page, pageSize);

            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;

            var donHangChoXuat = _context.DonHangs
                .Where(d => d.TrangThai == 1 && !_context.PhieuXuatKhos.Any(px => px.MaDonHang == d.MaDonHang))
                .Select(d => new {
                    MaDonHang = d.MaDonHang,
                    ThongTin = "ĐH #" + d.MaDonHang + " - " + d.TenNguoiNhan
                })
                .ToList();

            ViewBag.DonHangChoXuat = new SelectList(donHangChoXuat, "MaDonHang", "ThongTin");
            return View(result.Items);
        }

        [HttpGet]
        public async Task<IActionResult> CreateFromOrder(int id)
        {
            try
            {
                string nguoiLapPhieu = CurrentMaNhanVien;

                var draftPhieuXuat = _phieuXuatKhoRepository.PreparePhieuXuatKho(id, nguoiLapPhieu);

                var currentNhanVien = await GetCurrentNhanVienAsync();
                ViewBag.TenNhanVienHienTai = currentNhanVien != null ? currentNhanVien.TenNhanVien : "Thủ kho hệ thống";

                string maKhoMacDinh = _context.Khos.FirstOrDefault()?.MaKho ?? "";
                ViewBag.KhoList = new SelectList(_context.Khos.ToList(), "MaKho", "TenKho", maKhoMacDinh);

                return View("Create", draftPhieuXuat);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhieuXuatKho model)
        {
            try
            {
                model.MaNhanVien = CurrentMaNhanVien;

                var donHangCheck = _context.DonHangs.FirstOrDefault(d => d.MaDonHang == model.MaDonHang);
                if (donHangCheck == null) throw new Exception("Lỗi nghiêm trọng: Đơn hàng không tồn tại!");
                if (donHangCheck.TrangThai != 1) throw new Exception("Từ chối thao tác: Chỉ được phép xuất kho cho đơn hàng ĐÃ DUYỆT!");
                if (_context.PhieuXuatKhos.Any(px => px.MaDonHang == model.MaDonHang)) throw new Exception("Từ chối thao tác: Đơn hàng này đã được xuất kho trước đó!");

                var phieuXuat = _phieuXuatKhoRepository.LuuPhieuXuatMoi(model);

                TempData["SuccessMessage"] = "Đã lập phiếu xuất và trừ tồn kho thành công!";
                return RedirectToAction(nameof(Details), new { id = phieuXuat.MaPhieuXuat });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                ViewBag.KhoList = new SelectList(_context.Khos.ToList(), "MaKho", "TenKho", model.MaKho);

                var currentNhanVien = await GetCurrentNhanVienAsync();
                ViewBag.TenNhanVienHienTai = currentNhanVien != null ? currentNhanVien.TenNhanVien : "Thủ kho hệ thống";

                return View(model); // Trả về view cũ để giữ nguyên form nếu có lỗi
            }
        }

        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var phieuXuat = _phieuXuatKhoRepository.GetById(id);
            if (phieuXuat == null) return NotFound();
            return View(phieuXuat);
        }
    }
}