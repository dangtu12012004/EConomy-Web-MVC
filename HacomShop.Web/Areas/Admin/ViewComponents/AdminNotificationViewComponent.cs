using HacomShop.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using HacomShop.Web.Common;
using System.Collections.Generic;
using HacomShop.Web.Models;

namespace HacomShop.Web.ViewComponents
{
    public class AdminNotificationViewComponent : ViewComponent
    {
        private readonly HacomDbContext _context;

        public AdminNotificationViewComponent(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Kiểm tra quyền
            bool quyenAdmin = Authorizer.HasPermission(_context, userId, "Admin");
            bool quyenBanHang = Authorizer.HasPermission(_context, userId, "BanHang");
            bool quyenKho = Authorizer.HasPermission(_context, userId, "Kho");
            bool quyenKyThuat = Authorizer.HasPermission(_context, userId, "KyThuat");

            // Khởi tạo các biến đếm
            int tongDonHangCho = 0, tongSpSapHet = 0, tongBaoHanhCho = 0, tongDanhGiaCho = 0;

            var donHangCho = new List<DonHang>();
            var spSapHet = new List<SanPham>();
            var baoHanhCho = new List<PhieuSuaChuaDichVu>();
            var danhGiaCho = new List<DanhGiaSanPham>(); // Bổ sung list đánh giá

            // 2. Quyền Bán Hàng -> Xem Đơn hàng VÀ Đánh giá chưa trả lời
            if (quyenAdmin || quyenBanHang)
            {
                donHangCho = await _context.DonHangs.Where(d => d.TrangThai == 0).OrderByDescending(d => d.NgayTao).Take(5).ToListAsync();
                tongDonHangCho = await _context.DonHangs.CountAsync(d => d.TrangThai == 0);

                // 👉 TÌM ĐÁNH GIÁ CHƯA CÓ PHẢN HỒI (NULL HOẶC RỖNG)
                danhGiaCho = await _context.DanhGiaSanPhams
                    .Where(d => string.IsNullOrEmpty(d.PhanHoiCuaShop))
                    .OrderByDescending(d => d.NgayDanhGia)
                    .Take(5)
                    .ToListAsync();
                tongDanhGiaCho = await _context.DanhGiaSanPhams.CountAsync(d => string.IsNullOrEmpty(d.PhanHoiCuaShop));
            }

            // 3. Quyền Kho -> Xem Cảnh báo tồn
            if (quyenAdmin || quyenKho)
            {
                spSapHet = await _context.SanPhams.Where(s => s.SoLuong <= 5).Take(5).ToListAsync();
                tongSpSapHet = await _context.SanPhams.CountAsync(s => s.SoLuong <= 5);
            }

            // 4. Quyền Kỹ Thuật -> Xem Bảo hành/Sửa chữa chờ xử lý
            if (quyenAdmin || quyenKyThuat)
            {
                baoHanhCho = await _context.PhieuSuaChuaDichVus.Where(p => p.TrangThai == 0).OrderByDescending(p => p.NgayLapPhieu).Take(5).ToListAsync();
                tongBaoHanhCho = await _context.PhieuSuaChuaDichVus.CountAsync(p => p.TrangThai == 0);
            }

            // Truyền dữ liệu ra ViewBag
            ViewBag.DonHangCho = donHangCho;
            ViewBag.TongDonHangCho = tongDonHangCho;

            ViewBag.DanhGiaCho = danhGiaCho;
            ViewBag.TongDanhGiaCho = tongDanhGiaCho;

            ViewBag.SpSapHet = spSapHet;
            ViewBag.TongSpSapHet = tongSpSapHet;

            ViewBag.BaoHanhCho = baoHanhCho;
            ViewBag.TongBaoHanhCho = tongBaoHanhCho;

            // Tổng số đếm chuông (Cộng dồn tất cả)
            ViewBag.TotalNotifications = tongDonHangCho + tongSpSapHet + tongBaoHanhCho + tongDanhGiaCho;

            return View();
        }
    }
}