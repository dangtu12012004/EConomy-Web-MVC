using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class DonHangRepository : IDonHangRepository
    {
        private readonly HacomDbContext _context;
        private void HoanLaiLuotDungKhuyenMai(DonHang donHang)
        {
            if (!string.IsNullOrEmpty(donHang.MaKhuyenMai))
            {
                var km = _context.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == donHang.MaKhuyenMai);
                if (km != null && km.SoLuongDaDung > 0)
                {
                    km.SoLuongDaDung--;
                }
            }
        }
        public bool KiemTraDaXuatKho(int maDonHang)
        {
            // Kiểm tra xem đã có phiếu xuất kho nào gắn với mã đơn hàng này chưa
            return _context.PhieuXuatKhos.Any(px => px.MaDonHang == maDonHang);
        }

        public DonHangRepository(HacomDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // PHẦN 1: CÁC HÀM DÀNH CHO KHÁCH HÀNG (GIỮ NGUYÊN CỦA BẠN)
        // =========================================================
        public KhuyenMai KiemTraKhuyenMai(string maKhuyenMai)
        {
            // Trả về mã KM nếu nó tồn tại, được kích hoạt, còn hạn và còn lượt dùng
            return _context.KhuyenMais.FirstOrDefault(x =>
                x.MaKhuyenMai == maKhuyenMai &&
                x.KichHoat &&
                x.NgayKetThuc >= DateTime.Now &&
                x.SoLuongDaDung < x.SoLuongGioiHan);
        }

        public void ChotDonHang(DonHang donHang, List<ChiTietDonHang> danhSachChiTiet)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // 1. Lưu đơn hàng chính
                    _context.DonHangs.Add(donHang);
                    _context.SaveChanges();

                    // 2. Lưu chi tiết đơn hàng
                    foreach (var item in danhSachChiTiet)
                    {
                        item.MaDonHang = donHang.MaDonHang;
                        _context.ChiTietDonHangs.Add(item);
                    }

                    // 3. Cập nhật lượt dùng khuyến mãi
                    if (!string.IsNullOrEmpty(donHang.MaKhuyenMai))
                    {
                        var km = _context.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == donHang.MaKhuyenMai);
                        if (km != null) km.SoLuongDaDung++;
                    }

                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<PhuongThucThanhToan> LayDanhSachPhuongThucThanhToan()
        {
            // Lấy các phương thức đang được kích hoạt (TrangThai = true)
            return _context.PhuongThucThanhToans.Where(p => p.TrangThai).ToList();
        }

        // =========================================================
        // PHẦN 2: CÁC HÀM BỔ SUNG CHO KHU VỰC ADMIN
        // =========================================================
        public PageResult<DonHang> GetPaging(string searchString, int? status, int page, int pageSize)
        {
            var query = _context.DonHangs.AsQueryable();

            // Lọc theo từ khóa (Mã đơn, Tên người nhận, Số điện thoại)
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaDonHang.ToString() == searchString ||
                                         x.TenNguoiNhan.Contains(searchString) ||
                                         x.SDTNhan.Contains(searchString));
            }

            // Lọc theo trạng thái
            if (status.HasValue)
            {
                query = query.Where(x => x.TrangThai == status.Value);
            }

            int totalRow = query.Count();

            // Phân trang và sắp xếp đơn mới nhất lên đầu
            var data = query.OrderByDescending(x => x.NgayTao)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            return new PageResult<DonHang>
            {
                Items = data,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
        }

        public DonHang GetById(int id)
        {
            // Include thêm các bảng liên quan để hiển thị chi tiết (Sản phẩm, Khuyến mãi, PTTT)
            return _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .Include(d => d.PhuongThucThanhToan)
                .Include(d => d.KhuyenMai)
                .FirstOrDefault(d => d.MaDonHang == id);
        }

        public bool UpdateStatus(int maDonHang, int trangThaiMoi, string tenNhanVien)
        {
            var donHang = _context.DonHangs.Find(maDonHang);
            if (donHang == null) return false;

            // Nếu đơn hàng đang từ trạng thái bình thường chuyển sang ĐÃ HỦY (4)
            if (trangThaiMoi == 4 && donHang.TrangThai != 4)
            {
                // Hoàn lại 1 lượt dùng cho mã Khuyến mãi
                HoanLaiLuotDungKhuyenMai(donHang);
            }

            if (trangThaiMoi == 3 && !donHang.NgayHoanThanh.HasValue)
            {
                donHang.NgayHoanThanh = DateTime.Now; // Chốt thời gian giao xong
            }
            else if (trangThaiMoi == 4 || trangThaiMoi == 6)
            {
                donHang.NgayHoanThanh = null;
            }

            // MỚI: Lưu thông tin nhân viên thao tác và thời gian thao tác
            donHang.TrangThai = trangThaiMoi;
            donHang.NhanVienXuLy = tenNhanVien;
            donHang.NgayXuLy = DateTime.Now;

            _context.SaveChanges();
            return true;
        }

        public async Task<DonHang> GetOrderByIdAndUserId(string orderId, string userId)
        {
            return await _context.DonHangs
                .Include(o => o.ChiTietDonHangs) // Nếu muốn xem cả danh sách món đồ
                .FirstOrDefaultAsync(o => o.MaDonHang.ToString() == orderId && o.UserId == userId);
        }

        public void UpdateStatusFast(int orderId, int status)
        {
            var donHang = _context.DonHangs.Find(orderId);

            if (donHang != null)
            {
                // Xử lý hoàn lượt dùng Khuyến mãi nếu hủy đơn (4)
                if (status == 4 && donHang.TrangThai != 4)
                {
                    HoanLaiLuotDungKhuyenMai(donHang);
                }

                // Chốt thời gian giao hàng thành công
                if (status == 3 && !donHang.NgayHoanThanh.HasValue)
                {
                    donHang.NgayHoanThanh = DateTime.Now; // Chốt thời gian giao xong
                }
                else if (status == 4 || status == 6)
                {
                    donHang.NgayHoanThanh = null; // Hủy hoặc Boom thì xóa ngày giao
                }

                donHang.TrangThai = status;
                _context.SaveChanges();
            }
        }
        public async Task<int> AutoCancelExpiredOrders(int hours)
        {
            DateTime expireTime = DateTime.Now.AddHours(-hours);

            // Tìm đơn hàng: Trạng thái 5 (Chờ thanh toán) đã quá hạn
            var expiredOrders = await _context.DonHangs
                .Where(x => (x.TrangThai == 5) && x.NgayTao <= expireTime)
                .ToListAsync();

            if (expiredOrders.Any())
            {
                foreach (var order in expiredOrders)
                {
                    order.TrangThai = 4; // Cập nhật thành Đã hủy
                    HoanLaiLuotDungKhuyenMai(order);
                }
                return await _context.SaveChangesAsync();
            }
            return 0;
        }
    }
}