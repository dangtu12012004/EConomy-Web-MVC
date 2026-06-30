using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BanHang")]
    public class PhieuGiaoHangController : Controller
    {
        private readonly IPhieuGiaoHangRepository _phieuGiaoRepo;
        private readonly IDonHangRepository _donHangRepo;
        private readonly HacomDbContext _context;
        private readonly IEmailSender _emailSender;

        public PhieuGiaoHangController(IPhieuGiaoHangRepository phieuGiaoRepo,
                                       IDonHangRepository donHangRepo,
                                       HacomDbContext context,
                                       IEmailSender emailSender)
        {
            _phieuGiaoRepo = phieuGiaoRepo;
            _donHangRepo = donHangRepo;
            _context = context;
            _emailSender = emailSender;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int orderId)
        {
            bool daXuatKho = _donHangRepo.KiemTraDaXuatKho(orderId);
            if (!daXuatKho)
            {
                TempData["ErrorMessage"] = "Truy cập trái phép: Kho chưa xuất hàng, không được phép lập Phiếu Giao Hàng!";
                return RedirectToAction("Details", "DonHang", new { id = orderId });
            }

            var model = _phieuGiaoRepo.PreparePhieuGiao(orderId);
            if (model == null) return NotFound();

            var listDVVC = await _phieuGiaoRepo.GetListDVVC();
            ViewBag.MaDVVC = new SelectList(listDVVC, "Id", "TenDonVi");

            ViewBag.DonHang = _donHangRepo.GetById(orderId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhieuGiaoHang model)
        {
            ModelState.Remove("LienHe");
            ModelState.Remove("DonHang");
            ModelState.Remove("DonViVanChuyen");

            if (ModelState.IsValid)
            {
                var result = await _phieuGiaoRepo.CreatePhieuGiao(model);

                if (result)
                {
                    try
                    {
                        var phieuGiaoInfo = await _phieuGiaoRepo.GetById(model.MaPhieuGiao);
                        var donHang = phieuGiaoInfo?.DonHang;

                        if (donHang != null && !string.IsNullOrEmpty(donHang.User.Email))
                        {
                            string subject = $"[HACOM] Thông báo vận chuyển đơn hàng #{donHang.MaDonHang}";
                            string tenDVVC = phieuGiaoInfo.DonViVanChuyen?.TenDonVi ?? "Đơn vị vận chuyển";

                            string emailBody = $@"
                        <div style='font-family:Arial; max-width:600px; margin:auto; border:1px solid #ddd; padding:20px;'>
                            <h2 style='color:#ed1c24;'>ĐƠN HÀNG CỦA BẠN ĐANG ĐƯỢC GIAO!</h2>
                            <p>Chào <b>{donHang.TenNguoiNhan}</b>,</p>
                            <p>HACOM xin thông báo đơn hàng <b>#{donHang.MaDonHang}</b> đã được đóng gói và bàn giao cho đơn vị vận chuyển.</p>
                            
                            <div style='background:#f9f9f9; padding:15px; border-radius:5px; margin:20px 0;'>
                                <p style='margin:5px 0;'><b>Đơn vị vận chuyển:</b> {tenDVVC}</p>
                                <p style='margin:5px 0;'><b>Mã vận đơn (Tracking number):</b> <span style='color:#ed1c24; font-size:18px; font-weight:bold;'>{model.MaVanDon}</span></p>
                                <p style='margin:5px 0;'><b>Ngày gửi:</b> {DateTime.Now.ToString("dd/MM/yyyy")}</p>
                            </div>

                            <p>Bạn có thể sử dụng mã vận đơn trên để tra cứu hành trình đơn hàng tại trang web của {tenDVVC}.</p>
                            <hr>
                            <p style='font-size:12px; color:#888;'>Đây là email tự động, vui lòng không phản hồi email này.</p>
                        </div>";

                            await _emailSender.SendAsync(donHang.User.Email, subject, emailBody);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    TempData["SuccessMessage"] = "Đã lập phiếu vận chuyển và gửi email thông báo cho khách hàng!";
                    return RedirectToAction("Details", "DonHang", new { area = "Admin", id = model.MaDonHang });
                }

                ModelState.AddModelError("", "Không thể lưu phiếu giao hàng. Vui lòng thử lại.");
            }

            ViewBag.MaDVVC = new SelectList(await _phieuGiaoRepo.GetListDVVC(), "Id", "TenDonVi", model.MaDVVC);
            return View(model);
        }

        public async Task<IActionResult> Details(int orderId)
        {
            var phieuGiao = await _phieuGiaoRepo.GetByOrderId(orderId);
            if (phieuGiao == null) return NotFound();

            return View(phieuGiao);
        }
    }
}