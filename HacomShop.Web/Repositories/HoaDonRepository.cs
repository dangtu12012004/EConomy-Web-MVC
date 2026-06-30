using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class HoaDonRepository : IHoaDonRepository
    {
        private readonly HacomDbContext _context;

        public HoaDonRepository(HacomDbContext context)
        {
            _context = context;
        }

        public HoaDon TaoHoaDonTuDonHang(int maDonHang, string maNhanVienLap)
        {
            // 1. Lấy thông tin Đơn hàng và Chi tiết đơn hàng
            var donHang = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == maDonHang);

            if (donHang == null || donHang.TrangThai != 1)
            {
                // Chỉ lập hóa đơn cho đơn đã duyệt (Trạng thái = 1)
                throw new Exception("Đơn hàng không tồn tại hoặc chưa được duyệt!");
            }

            // Kiểm tra xem đơn này đã có hóa đơn chưa để tránh tạo đúp
            var checkHoaDon = _context.HoaDons.Any(h => h.MaDonHang == maDonHang);
            if (checkHoaDon)
            {
                throw new Exception("Đơn hàng này đã được xuất hóa đơn trước đó!");
            }

            // 2. Khởi tạo Hóa Đơn mới
            var hoaDon = new HoaDon
            {
                // Tạo mã HD tự động: HD + [Ngày tháng năm] + [Mã Đơn] (VD: HD270420261)
                MaHoaDon = "HD" + DateTime.Now.ToString("ddMMyyyy") + donHang.MaDonHang,
                MaDonHang = donHang.MaDonHang,
                MaNhanVien = maNhanVienLap,
                NgayLap = DateTime.Now,
                TongTienHang = donHang.TongTienHang,
                PhiVanChuyen = 0, // Bạn có thể tùy biến thêm phí vận chuyển ở Đơn hàng nếu cần
                TongGiamTru = donHang.SoTienGiam,
                ThanhTien = donHang.ThanhTien,
                TrangThaiThanhToan = 1 // Mặc định là đã thanh toán
            };

            _context.HoaDons.Add(hoaDon);

            // 3. Copy dữ liệu Chi tiết đơn hàng sang Chi tiết hóa đơn
            foreach (var ct in donHang.ChiTietDonHangs)
            {
                var ctHoaDon = new ChiTietHoaDon
                {
                    MaHoaDon = hoaDon.MaHoaDon,
                    MaSanPham = ct.MaSanPham,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.DonGia * ct.SoLuong
                };
                _context.ChiTietHoaDons.Add(ctHoaDon);
            }

            // 4. Lưu vào CSDL
            _context.SaveChanges();

            return hoaDon;
        }
        public HoaDon GetById(string maHoaDon)
        {
            return _context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(c => c.SanPham)
                .Include(h => h.DonHang)
                .Include(h => h.NhanVien)
                .FirstOrDefault(h => h.MaHoaDon == maHoaDon);
        }

        public PageResult<HoaDon> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.HoaDons
                .Include(h => h.NhanVien)
                .Include(h => h.DonHang)
                .AsQueryable();

            // Tìm kiếm theo Mã Hóa Đơn, Mã Đơn Hàng hoặc Tên Khách Hàng
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaHoaDon.Contains(searchString) ||
                                         x.DonHang.TenNguoiNhan.Contains(searchString) ||
                                         x.MaDonHang.ToString() == searchString);
            }

            int totalRow = query.Count();

            // Sắp xếp Hóa đơn mới nhất lên đầu và phân trang
            var data = query.OrderByDescending(x => x.NgayLap)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            return new PageResult<HoaDon>
            {
                Items = data,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
        }
    }
}