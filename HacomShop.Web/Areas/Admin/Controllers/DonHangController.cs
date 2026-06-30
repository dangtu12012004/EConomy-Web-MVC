using DocumentFormat.OpenXml.Office2010.Excel;
using HacomShop.Web.Infrastructure;
using HacomShop.Web.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BanHang")]
    public class DonHangController : Controller
    {
        private readonly IDonHangRepository _donHangRepository;

        public DonHangController(IDonHangRepository donHangRepository)
        {
            _donHangRepository = donHangRepository;
        }

        public IActionResult Index(string searchString, int? status, int page = 1)
        {
            int pageSize = 10;
            var result = _donHangRepository.GetPaging(searchString, status, page, pageSize);

            ViewBag.CurrentSearchString = searchString;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;

            return View(result.Items);
        }

        public IActionResult Details(int id)
        {
            var donHang = _donHangRepository.GetById(id);
            if (donHang == null)
            {
                return NotFound();
            }
            ViewBag.DaXuatKho = _donHangRepository.KiemTraDaXuatKho(id);
            return View(donHang);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int maDonHang, int trangThaiMoi)
        {
            try
            {
                if (trangThaiMoi == 3 || trangThaiMoi == 6)
                {
                    bool daXuatKho = _donHangRepository.KiemTraDaXuatKho(maDonHang);

                    if (!daXuatKho)
                    {
                        TempData["ErrorMessage"] = "Không thể thực hiện! Nhân viên kho chưa lập Phiếu Xuất Kho cho đơn hàng này, vui lòng yêu cầu xuất kho trước.";
                        return RedirectToAction(nameof(Details), new { id = maDonHang });
                    }
                }

                string currentUser = User.Identity?.Name ?? "Hệ thống";

                bool result = _donHangRepository.UpdateStatus(maDonHang, trangThaiMoi, currentUser);

                if (result)
                    TempData["SuccessMessage"] = "Cập nhật trạng thái đơn hàng thành công!";
                else
                    TempData["ErrorMessage"] = "Không tìm thấy mã đơn hàng này!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = maDonHang });
        }
    }
}