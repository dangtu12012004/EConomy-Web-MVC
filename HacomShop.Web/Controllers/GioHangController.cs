using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.VNpay;
using HacomShop.Web.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json; 
using System.Threading.Tasks;
using static HacomShop.Web.Models.Location;

namespace HacomShop.Web.Controllers
{
    public class GioHangController : Controller
    {
        private readonly ISanPhamRepository _sanPhamRepo;
        private readonly IDonHangRepository _donHangRepo;
        private readonly IGHNRepository _ghnRepo;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IVNPayRepository _vnPayRepository;
        private const string GIO_HANG_KEY = "HacomGioHang";

        public GioHangController(
            ISanPhamRepository sanPhamRepo,
            IDonHangRepository donHangRepo,
            IGHNRepository ghnRepo,
            UserManager<AppUserModel> userManager,
            IEmailSender emailSender,
            IHttpClientFactory httpClientFactory,
            IVNPayRepository vnPayRepository)
        {
            _sanPhamRepo = sanPhamRepo;
            _donHangRepo = donHangRepo;
            _ghnRepo = ghnRepo;
            _userManager = userManager;
            _emailSender = emailSender;
            _httpClientFactory = httpClientFactory;
            _vnPayRepository = vnPayRepository;
        }

        private List<GioHang> LayGioHang()
        {
            var sessionGioHang = HttpContext.Session.GetString(GIO_HANG_KEY);
            List<GioHang> gioHang = new List<GioHang>();

            if (sessionGioHang != null)
            {
                gioHang = JsonConvert.DeserializeObject<List<GioHang>>(sessionGioHang);

                foreach (var item in gioHang)
                {
                    var sp = _sanPhamRepo.GetById(item.MaSanPham);
                    if (sp != null)
                    {
                        item.Gia = sp.GiaHienTai;
                        item.TenSanPham = sp.TenSanPham;
                        item.HinhAnh = sp.DuongDanAnh;
                    }
                }

                LuuSessionGioHang(gioHang);
            }

            return gioHang;
        }

        private void LuuSessionGioHang(List<GioHang> danhSach)
        {
            HttpContext.Session.SetString(GIO_HANG_KEY, JsonConvert.SerializeObject(danhSach));
        }

        [Route("gio-hang")]
        public IActionResult Index()
        {
            return View(LayGioHang());
        }

        [HttpPost]
        public IActionResult ThemVaoGio(string id, int soluong = 1)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(p => p.MaSanPham == id);

            var sp = _sanPhamRepo.GetById(id);
            if (sp == null) return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            if (item == null)
            {
                if (soluong > sp.SoLuong)
                {
                    return Json(new { success = false, message = $"Chỉ còn {sp.SoLuong} sản phẩm trong kho!" });
                }

                gioHang.Add(new GioHang
                {
                    MaSanPham = id,
                    TenSanPham = sp.TenSanPham,
                    Gia = sp.GiaHienTai,
                    SoLuong = soluong,
                    HinhAnh = sp.DuongDanAnh
                });
            }
            else
            {
                int checkQty = item.SoLuong + soluong;

                if (checkQty > sp.SoLuong)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Bạn đã có {item.SoLuong} sản phẩm trong giỏ. Kho chỉ còn {sp.SoLuong} sản phẩm!"
                    });
                }
                item.SoLuong = checkQty;
            }

            LuuSessionGioHang(gioHang);
            return Json(new { success = true, totalItems = gioHang.Sum(x => x.SoLuong) });
        }

        public IActionResult XoaKhoiGio(string id)
        {
            var gioHang = LayGioHang();
            gioHang.RemoveAll(p => p.MaSanPham == id);
            LuuSessionGioHang(gioHang);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult TangSL(string id)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(p => p.MaSanPham == id);

            if (item != null)
            {
                var sp = _sanPhamRepo.GetById(id);

                if (item.SoLuong < sp.SoLuong) 
                {
                    item.SoLuong++;
                    LuuSessionGioHang(gioHang);
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Số lượng đạt giới hạn tồn kho!" });
                }
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public IActionResult GiamSL(string id)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(p => p.MaSanPham == id);
            if (item != null)
            {
                if (item.SoLuong > 1) item.SoLuong--;
                else gioHang.Remove(item);
            }

            if (gioHang.Count == 0) HttpContext.Session.Remove(GIO_HANG_KEY);
            else LuuSessionGioHang(gioHang);

            return Json(new { success = true });
        }

        public IActionResult Clear()
        {
            HttpContext.Session.Remove(GIO_HANG_KEY);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> ThanhToan()
        {
            var gioHang = LayGioHang();
            if (gioHang.Count == 0) return RedirectToAction("Index");

            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { returnUrl = "/GioHang/ThanhToan" });

            var user = await _userManager.GetUserAsync(User);
            var donHang = new DonHang
            {
                TenNguoiNhan = user.FullName ?? "",
                SDTNhan = user.PhoneNumber ?? "",
                DiaChiChiTiet = user.Address ?? "",
                ProvinceID = user.ProvinceID ?? 0, 
                DistrictID = user.DistrictID ?? 0  
            };

            ViewBag.PhuongThucThanhToan = _donHangRepo.LayDanhSachPhuongThucThanhToan();
            ViewBag.GioHang = gioHang;

            return View(donHang);
        }

        [HttpPost]
        public IActionResult KiemTraMaKhuyenMai(string maKM)
        {
            var km = _donHangRepo.KiemTraKhuyenMai(maKM);
            if (km != null)
            {
                return Json(new { success = true, soTienGiam = km.SoTienGiam, message = "Áp dụng mã thành công!" });
            }
            return Json(new { success = false, soTienGiam = 0, message = "Mã không hợp lệ hoặc đã hết hạn!" });
        }

        [HttpGet]
        public IActionResult PaymentCallbackVnpay()
        {
            var response = _vnPayRepository.PaymentExecute(Request.Query);
            var prevUrl = HttpContext.Session.GetString("Vnpay_Return_Url");
            HttpContext.Session.Remove("Vnpay_Return_Url");

            if (int.TryParse(response.OrderId, out int maDonHang))
            {
                if (response.Success && response.VnPayResponseCode == "00")
                {
                    //Chuyển trạng thái sang 1 (Đã thanh toán)
                    _donHangRepo.UpdateStatus(maDonHang, 1, "Hệ thống VNPay");
                    HttpContext.Session.Remove(GIO_HANG_KEY);
                    return RedirectToAction("ThanhCong", new { id = maDonHang });
                }
                else
                {
                    //Chuyển trạng thái sang 5 (Chờ thanh toán)
                    _donHangRepo.UpdateStatus(maDonHang, 5, "Hệ thống VNPay");
                    HttpContext.Session.Remove(GIO_HANG_KEY);
                    TempData["Error"] = "Thanh toán không thành công hoặc bạn đã hủy giao dịch. Đơn hàng của bạn đã được lưu ở trạng thái 'Chờ thanh toán'.";
                    if (!string.IsNullOrEmpty(prevUrl))
                    {
                        return Redirect(prevUrl);
                    }

                    return RedirectToAction("HistoryOrder", "Account");
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ThanhToan(DonHang model)
        {
            var gioHang = LayGioHang();
            if (gioHang.Count == 0) return RedirectToAction("Index");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            ModelState.Remove("User");
            ModelState.Remove("PhuongThucThanhToan");
            ModelState.Remove("ChiTietDonHangs");
            ModelState.Remove("UserId");
            ModelState.Remove("KhuyenMai");

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();
                string tenTinh = "Chưa rõ";
                string tenQuan = "Chưa rõ";

                if (model.ProvinceID > 0)
                {
                    var pRes = await client.GetAsync($"https://provinces.open-api.vn/api/v2/p/{model.ProvinceID}");
                    if (pRes.IsSuccessStatusCode)
                    {
                        var pData = await pRes.Content.ReadFromJsonAsync<Province>();
                        tenTinh = pData?.name ?? tenTinh;
                    }
                }

                if (model.DistrictID > 0)
                {
                    var dRes = await client.GetAsync($"https://provinces.open-api.vn/api/v2/w/{model.DistrictID}");
                    if (dRes.IsSuccessStatusCode)
                    {
                        var dData = await dRes.Content.ReadFromJsonAsync<District>();
                        tenQuan = dData?.name ?? tenQuan;
                    }
                }

                model.DiaChiNhan = $"{model.DiaChiChiTiet}, {tenQuan}, {tenTinh}";

                decimal soTienGiam = 0;

                if (!string.IsNullOrEmpty(model.MaKhuyenMai))
                {
                    var km = _donHangRepo.KiemTraKhuyenMai(model.MaKhuyenMai);
                    if (km != null) soTienGiam = km.SoTienGiam;
                }

                model.UserId = user.Id;
                model.NgayTao = DateTime.Now;
                model.TrangThai = 0; // Chờ xử lý
                model.SoTienGiam = soTienGiam;

                var danhSachChiTiet = gioHang.Select(item => {
                    var spReal = _sanPhamRepo.GetById(item.MaSanPham);
                    return new ChiTietDonHang
                    {
                        MaSanPham = item.MaSanPham,
                        SoLuong = item.SoLuong,
                        DonGia = spReal?.GiaHienTai ?? item.Gia 
                    };
                }).ToList();
                model.TongTienHang = danhSachChiTiet.Sum(x => x.DonGia * x.SoLuong);
                decimal tienGiam = Math.Max(0, model.TongTienHang - model.SoTienGiam);
                model.ThanhTien = tienGiam + model.PhiShip;
                if (ModelState.IsValid)
                {
                    _donHangRepo.ChotDonHang(model, danhSachChiTiet);

                    if (model.MaPhuongThuc == 1) 
                    {
                        var paymentInfo = new PaymentInformation
                        {
                            OrderId = model.MaDonHang, 
                            Amount = (double)model.ThanhTien,
                            Name = model.TenNguoiNhan,
                            OrderDescription = "Thanh toan don hang " + model.MaDonHang,
                            OrderType = "other"
                        };

                        string url = _vnPayRepository.CreatePaymentUrl(paymentInfo, HttpContext);

                        if (string.IsNullOrEmpty(url))
                        {
                            _donHangRepo.UpdateStatus(model.MaDonHang, -1, "Hệ thống"); // -1: Lỗi thanh toán
                            TempData["Error"] = "Không thể tạo liên kết thanh toán VNPay. Vui lòng thử lại.";
                            return View(model);
                        }
                        return Redirect(url);
                    }

                    return RedirectToAction("ThanhCong", new { id = model.MaDonHang });
                }


                string emailContent = GetOrderEmailTemplate(model, gioHang);
                await _emailSender.SendAsync(user.Email!, "Hacom Shop - Đơn hàng #" + model.MaDonHang, emailContent);


                HttpContext.Session.Remove(GIO_HANG_KEY);
                return RedirectToAction("ThanhCong", new { id = model.MaDonHang });
            }

            ViewBag.PhuongThucThanhToan = _donHangRepo.LayDanhSachPhuongThucThanhToan();
            ViewBag.GioHang = gioHang;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> RePaymentVnpay(int orderId)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var user = await _userManager.GetUserAsync(User);

            var donHang = await _donHangRepo.GetOrderByIdAndUserId(orderId.ToString(), user.Id);

            if (donHang == null || (donHang.TrangThai != 5 && donHang.TrangThai != 0))
            {
                TempData["Error"] = "Đơn hàng không hợp lệ hoặc đã được thanh toán trước đó.";
                return RedirectToAction("HistoryOrder", "Account");
            }

            var returnUrl = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(returnUrl))
            {
                HttpContext.Session.SetString("Vnpay_Return_Url", returnUrl);
            }

            var paymentInfo = new PaymentInformation
            {
                OrderId = donHang.MaDonHang,
                Amount = (double)donHang.ThanhTien,
                Name = donHang.TenNguoiNhan,
                OrderDescription = "Thanh toan lai don hang " + donHang.MaDonHang,
                OrderType = "other"
            };

            string url = _vnPayRepository.CreatePaymentUrl(paymentInfo, HttpContext);

            if (string.IsNullOrEmpty(url))
            {
                TempData["Error"] = "Không thể kết nối với cổng thanh toán VNPay.";
                return RedirectToAction("HistoryOrder", "Account");
            }

            return Redirect(url);
        }

        private string GetOrderEmailTemplate(DonHang model, List<GioHang> gioHang)
        {
            string productRows = string.Join("", gioHang.Select(item => $@"
                <tr>
                    <td style='padding:10px; border:1px solid #ddd;'>{item.TenSanPham}</td>
                    <td style='padding:10px; border:1px solid #ddd; text-align:center;'>{item.SoLuong}</td>
                    <td style='padding:10px; border:1px solid #ddd; text-align:right;'>{item.Gia.ToString("N0")}đ</td>
                </tr>"));

            return $@"
                <div style='font-family:Arial; max-width:600px; margin:auto; border:1px solid #ddd; border-radius:10px; overflow:hidden;'>
                    <div style='background:#ed1c24; color:white; padding:20px; text-align:center;'>
                        <h2 style='margin:0;'>HACOM SHOP - XÁC NHẬN ĐƠN HÀNG</h2>
                    </div>
                    <div style='padding:20px;'>
                        <p>Chào <b>{model.TenNguoiNhan}</b>,</p>
                        <p>Đơn hàng <b>#{model.MaDonHang}</b> đã được đặt thành công.</p>
                        <table style='width:100%; border-collapse:collapse;'>
                            <thead>
                                <tr style='background:#f2f2f2;'>
                                    <th style='padding:10px; border:1px solid #ddd; text-align:left;'>Sản phẩm</th>
                                    <th style='padding:10px; border:1px solid #ddd;'>SL</th>
                                    <th style='padding:10px; border:1px solid #ddd; text-align:right;'>Giá</th>
                                </tr>
                            </thead>
                            <tbody>{productRows}</tbody>
                        </table>
                        <div style='text-align:right; margin-top:20px; font-size:18px;'>
                            <p>Tiền hàng: <b>{model.TongTienHang.ToString("N0")}đ</b></p>
                            <p>Phí ship: <b>{model.PhiShip.ToString("N0")}đ</b></p>
                            <p>Giảm giá: <b style='color:green;'>-{model.SoTienGiam.ToString("N0")}đ</b></p>
                            <p style='color:#ed1c24;'>Thành tiền: <b>{model.ThanhTien.ToString("N0")} VNĐ</b></p>
                        </div>
                        <hr>
                        <p><b>Địa chỉ:</b> {model.DiaChiNhan}</p>
                    </div>
                </div>";
        }

        public IActionResult ThanhCong(int id)
        {
            ViewBag.MaDonHang = id;
            return View();
        }
    }
}