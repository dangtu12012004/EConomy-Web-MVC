using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace HacomShop.Web.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly HacomDbContext _context;
        private readonly ISanPhamRepository _sanPhamRepository;

        public SanPhamController(HacomDbContext context, ISanPhamRepository sanPhamRepository)
        {
            _context = context;
            _sanPhamRepository = sanPhamRepository;
        }

        public IActionResult TatCa(int page = 1)
        {
            int pageSize = 12;

            ViewBag.DanhMucs = _context.DanhMucs
                .Include(x => x.LoaiSanPhams)
                .OrderBy(x => x.TenDanhMuc)
                .ToList();

            var products = _context.SanPhams
                .Include(x => x.HangSanXuat)
                .Include(x => x.DanhGias)
                .OrderByDescending(x => x.SoLuong);

            int totalItems = products.Count();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var result = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return View(result);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index", "Home");
            var sanPham = await _context.SanPhams
                .Include(s => s.HangSanXuat)
                .Include(s => s.LoaiSanPham)
                    .ThenInclude(l => l.DanhMuc)  
                .Include(s => s.AnhSanPhams)    
                .Include(s => s.ThongSoKyThuats) 
                .Include(s => s.DanhGias)    
                .FirstOrDefaultAsync(s => s.MaSanPham == id);

            if (sanPham == null) return NotFound("Không tìm thấy sản phẩm này!");

            // KIỂM TRA ĐIỀU KIỆN ĐÁNH GIÁ
            bool hasPurchased = false;
            if (User.Identity.IsAuthenticated)
            {
                // Lấy UserId của người đang đăng nhập
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // Truy vấn bảng ChiTietDonHang + DonHang
                hasPurchased = _context.ChiTietDonHangs
                    .Any(ct => ct.MaSanPham == id &&
                               ct.DonHang.UserId == userId &&
                               ct.DonHang.TrangThai == 3);
            }

            ViewBag.HasPurchased = hasPurchased;

            ViewBag.SimilarProducts = await _context.SanPhams
                                    .Where(s => s.MaLoaiSanPham == sanPham.MaLoaiSanPham && s.MaSanPham != id)
                                    .OrderByDescending(s => s.MaSanPham)
                                    .Take(5)
                                    .ToListAsync();

            return View(sanPham);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult SendReview(string maSp, int sao, string noiDung)
        {
            // 1. Lấy ID người dùng đang đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Lấy tên hiển thị
            var fullName = User.Identity.Name;

            // 2. KIỂM TRA ĐIỀU KIỆN MUA HÀNG
            // Tìm trong bảng ChiTietDonHang có MaSanPham này 
            // thuộc về DonHang của UserId này và đã Giao hàng thành công
            bool hasPurchased = _context.ChiTietDonHangs
                .Any(ct => ct.MaSanPham == maSp &&
                           ct.DonHang.UserId == userId &&
                           ct.DonHang.TrangThai == 3); // Hoặc trạng thái tương đương của bạn

            if (!hasPurchased)
            {
                // Nếu chưa mua, gửi thông báo lỗi về trang Details
                TempData["Error"] = "Bạn chỉ có thể đánh giá sau khi đã mua và nhận hàng thành công sản phẩm này.";
                return RedirectToAction("Details", new { id = maSp });
            }

            // 3. KIỂM TRA TRÙNG LẶP (Tùy chọn: Mỗi người chỉ được đánh giá 1 lần)
            bool alreadyReviewed = _context.DanhGiaSanPhams
                .Any(r => r.MaSanPham == maSp && r.HoTen == fullName); // Hoặc check theo UserId nếu bảng có cột đó

            if (alreadyReviewed)
            {
                TempData["Error"] = "Bạn đã đánh giá sản phẩm này trước đó rồi.";
                return RedirectToAction("Details", new { id = maSp });
            }

            // 4. LƯU ĐÁNH GIÁ
            try
            {
                var review = new DanhGiaSanPham
                {
                    MaSanPham = maSp,
                    HoTen = fullName,
                    Sao = sao,
                    NoiDung = noiDung,
                    NgayDanhGia = DateTime.Now
                };

                _sanPhamRepository.AddReview(review);

                TempData["Success"] = "Cảm ơn bạn đã để lại đánh giá thực tế!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            }

            return RedirectToAction("Details", new { id = maSp });
        }
        // 1. KHI KHÁCH BẤM VÀO LOẠI SẢN PHẨM (Mục con)
        public IActionResult TheoLoai(int id) // Thay int thành string nếu Mã của bạn là string
        {
            // THÊM .Include() để lấy thông tin Danh mục cha
            var loaiSp = _context.LoaiSanPhams
                                 .Include(l => l.DanhMuc)
                                 .FirstOrDefault(l => l.MaLoaiSanPham == id);

            if (loaiSp == null) return NotFound("Không tìm thấy loại sản phẩm này!");

            ViewBag.TenLoai = loaiSp.TenLoaiSanPham;
            ViewBag.MaLoai = loaiSp.MaLoaiSanPham;

            // Lấy thêm Tên và Mã của Danh mục to truyền ra View
            ViewBag.TenDanhMuc = loaiSp.DanhMuc?.TenDanhMuc;
            ViewBag.MaDanhMuc = loaiSp.MaDanhMuc;

            var sanPhams = _context.SanPhams
                                   .Include(x => x.HangSanXuat)
                                   .Include(s => s.DanhGias)
                                   .Where(x => x.MaLoaiSanPham == id)
                                   .ToList();

            return View(sanPhams);
        }

        // 2. KHI KHÁCH BẤM VÀO DANH MỤC (Mục to)
        public IActionResult TheoDanhMuc(int id) // Thay 'int' bằng 'string' nếu MaDanhMuc của bạn là string
        {
            var danhMuc = _context.DanhMucs.Find(id);
            if (danhMuc == null) return NotFound("Không tìm thấy danh mục này!");

            ViewBag.TenDanhMuc = danhMuc.TenDanhMuc;

            // Lấy danh sách các Loại Sản Phẩm thuộc Danh Mục này,
            // ĐỒNG THỜI kéo theo tất cả Sản phẩm nằm bên trong từng Loại đó
            var loaiSanPhams = _context.LoaiSanPhams
                                       .Include(x => x.SanPhams)
                                            .ThenInclude(sp => sp.HangSanXuat) // Kéo thêm Hãng để hiển thị tên
                                        .Include(x => x.SanPhams)
                                            .ThenInclude(sp => sp.DanhGias)
                                       .Where(x => x.MaDanhMuc == id && x.SanPhams.Any()) // Chỉ lấy loại nào CÓ sản phẩm
                                       .ToList();

            // Truyền sang View một List<LoaiSanPham> thay vì List<SanPham>
            return View(loaiSanPhams);
        }
        // 3. KHI KHÁCH HÀNG TÌM KIẾM SẢN PHẨM
        public IActionResult Search(string keyword)
        {
            // Nếu khách bấm tìm mà không gõ gì -> Đẩy về trang chủ
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction("Index", "Home");
            }

            // Lưu lại từ khóa để truyền ra View hiển thị
            ViewBag.Keyword = keyword;

            // Truy vấn Database: Tìm sản phẩm có Tên hoặc Mã chứa từ khóa (Không phân biệt hoa thường)
            var results = _context.SanPhams
                                  .Include(x => x.HangSanXuat)
                                  .Include(sp => sp.DanhGias)
                                  .Where(x => x.TenSanPham.Contains(keyword) || x.MaSanPham.Contains(keyword))
                                  .OrderByDescending(x => x.MaSanPham) // Sắp xếp mới nhất lên đầu
                                  .ToList();

            return View(results);
        }
        // 4. API DÀNH CHO LIVE SEARCH (GÕ TỚI ĐÂU TÌM TỚI ĐÓ)
        [HttpGet]
        public IActionResult SearchAjax(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Json(new List<object>()); // Trả về mảng rỗng nếu không có từ khóa
            }

            // Tìm kiếm và lấy ra đúng những thông tin cần thiết cho khung nhỏ
            var results = _context.SanPhams
                                  .Where(x => x.TenSanPham.Contains(keyword) || x.MaSanPham.Contains(keyword))
                                  .OrderByDescending(x => x.MaSanPham)
                                  .Take(5) // Gợi ý tối đa 5 sản phẩm cho nhẹ trang
                                  .Select(x => new
                                  {
                                      maSanPham = x.MaSanPham,
                                      tenSanPham = x.TenSanPham,
                                      giaNiemYet = x.GiaNiemYet,
                                      duongDanAnh = x.DuongDanAnh
                                  })
                                  .ToList();

            // Trả dữ liệu về dạng JSON
            return Json(results);
        }
    }
}