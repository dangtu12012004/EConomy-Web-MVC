using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HacomShop.Web.Interfaces; 

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [HasPermission("BaoCao")]
    public class BaoCaoController : Controller
    {
        private readonly IBaoCaoRepository _repository; 

        public BaoCaoController(IBaoCaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
        {
            var ngayBatDau = tuNgay ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var ngayKetThuc = denNgay ?? DateTime.Now;
            var ngayKetThucCuoiNgay = ngayKetThuc.Date.AddDays(1).AddTicks(-1);

            var dto = await _repository.LayDuLieuBaoCaoAsync(ngayBatDau, ngayKetThucCuoiNgay);

            ViewBag.TuNgay = ngayBatDau.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = ngayKetThuc.ToString("yyyy-MM-dd");

            ViewBag.TongDon = dto.TongDon;
            ViewBag.DonThanhCong = dto.DonThanhCong;
            ViewBag.DonHuy = dto.DonHuy;
            ViewBag.DonBoom = dto.DonBoom;
            ViewBag.DonBoomCK = dto.DonBoomCK;
            ViewBag.DonBoomCod = dto.DonBoomCod;

            ViewBag.DoanhThuGoc = dto.DoanhThuGoc;
            ViewBag.TongChiPhiShipBoom = dto.TongChiPhiShipBoom;
            ViewBag.DoanhThuThuan = dto.DoanhThuThuan;
            ViewBag.TongGiaVon = dto.TongGiaVon;
            ViewBag.LoiNhuanThuan = dto.LoiNhuanThuan;

            ViewBag.TongTienNhap = dto.TongTienNhap;
            ViewBag.DoanhThuSuaChua = dto.DoanhThuSuaChua;
            ViewBag.DoanhThuThanhLy = dto.DoanhThuThanhLy;
            ViewBag.SpDaHet = dto.SpDaHet;
            ViewBag.SpSapHet = dto.SpSapHet;

            ViewBag.TopSanPham = dto.TopSanPham;
            ViewBag.BieuDoTangTruong = dto.BieuDoTangTruong;
            ViewBag.ThongKeBaoHanh = dto.ThongKeBaoHanh;
            ViewBag.KpiKyThuat = dto.KpiKyThuat;
            ViewBag.TopVip = dto.TopVip;
            ViewBag.DanhSachDonHuy = dto.DanhSachDonHuy;

            ViewBag.TongThuAllTime = dto.TongThuAllTime;
            ViewBag.TongChiAllTime = dto.TongChiAllTime;
            ViewBag.TongSoDuAllTime = dto.TongSoDuAllTime;

            return View(dto.DanhSachDonBoom);
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcel(DateTime? tuNgay, DateTime? denNgay)
        {
            var ngayBatDau = tuNgay ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var ngayKetThuc = denNgay ?? DateTime.Now;
            var ngayKetThucCuoiNgay = ngayKetThuc.Date.AddDays(1).AddTicks(-1);

            // GỌI REPOSITORY LẤY FILE EXCEL
            var fileContent = await _repository.XuatExcelDoanhThuAsync(ngayBatDau, ngayKetThucCuoiNgay);

            string fileName = $"BaoCaoDoanhThu_{ngayBatDau:ddMMyy}_{ngayKetThuc:ddMMyy}.xlsx";
            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}