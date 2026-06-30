using HacomShop.Web.Data;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("Admin")]
    public class ChucVuController : Controller
    {
        private readonly HacomDbContext _context;

        public ChucVuController(HacomDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.ChucVus.ToListAsync();
            return View(danhSach);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChucVu model)
        {
            if (string.IsNullOrEmpty(model.TenChucVu))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập Tên chức vụ!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                int tongSoChucVu = await _context.ChucVus.CountAsync();

                string maTuDong = "CV" + (tongSoChucVu + 1);

                var newChucVu = new ChucVu
                {
                    MaChucVu = maTuDong,
                    TenChucVu = model.TenChucVu.Trim()
                };

                _context.ChucVus.Add(newChucVu);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Đã thêm thành công! Mã tự sinh là: {maTuDong}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi lưu dữ liệu: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã chức vụ cần xóa.";
                return RedirectToAction(nameof(Index));
            }

            string maChucVuClean = id.Trim();

            try
            {
                bool conNhanVienNaoDung = await _context.NhanViens.AnyAsync(nv => nv.MaChucVu == maChucVuClean);

                if (conNhanVienNaoDung)
                {
                    int soLuongNhanVien = await _context.NhanViens.CountAsync(nv => nv.MaChucVu == maChucVuClean);

                    TempData["ErrorMessage"] = $"Không thể xóa! Hiện tại đang có {soLuongNhanVien} nhân viên đang giữ chức vụ này. Vui lòng chuyển đổi chức vụ của họ trước khi xóa.";
                    return RedirectToAction(nameof(Index));
                }

                var chucVu = await _context.ChucVus.FindAsync(maChucVuClean);

                if (chucVu != null)
                {
                    if (string.Equals(chucVu.TenChucVu, "Admin", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(chucVu.TenChucVu, "Customer", StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["ErrorMessage"] = $"Không được phép xóa chức vụ hệ thống cốt lõi: [{chucVu.TenChucVu}].";
                        return RedirectToAction(nameof(Index));
                    }

                    _context.ChucVus.Remove(chucVu);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Đã xóa thành công chức vụ [{chucVu.TenChucVu}]!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Chức vụ không tồn tại hoặc đã bị xóa trước đó.";
                }
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                TempData["ErrorMessage"] = "Lỗi hệ thống không thể xóa: " + innerMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}