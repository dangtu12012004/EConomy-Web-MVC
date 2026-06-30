using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Repositories
{
    public class PhieuGiaoHangRepository : IPhieuGiaoHangRepository
    {
        private readonly HacomDbContext _context;

        public PhieuGiaoHangRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PhieuGiaoHang PreparePhieuGiao(int maDonHang)
        {
            var donHang = _context.DonHangs.Find(maDonHang);
            if (donHang == null) return null;

            // Lấy ID lớn nhất (mới nhất) từ bảng ContactSetting
            // Nếu bảng trống, mặc định trả về 1 để tránh lỗi logic
            int maxLienHeId = _context.ContactSettings
                                      .OrderByDescending(x => x.Id)
                                      .Select(x => x.Id)
                                      .FirstOrDefault();

            if (maxLienHeId == 0) maxLienHeId = 1;

            return new PhieuGiaoHang
            {
                MaPhieuGiao = "GH" + DateTime.Now.ToString("ddMMyy") + donHang.MaDonHang,
                MaDonHang = donHang.MaDonHang,
                NgayGiao = DateTime.Now,
                LienHeId = maxLienHeId // Gán ID lớn nhất ở đây
            };
        }

        public async Task<List<DonViVanChuyen>> GetListDVVC()
        {
            return await _context.DonViVanChuyens.Where(x => x.IsActive).ToListAsync();
        }

        public async Task<bool> CreatePhieuGiao(PhieuGiaoHang model)
        {
            // Sử dụng Transaction để đảm bảo nếu lưu phiếu lỗi thì không đổi trạng thái đơn hàng
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Thêm phiếu giao hàng vào bảng
                    _context.PhieuGiaoHangs.Add(model);

                    // 2. Tìm đơn hàng tương ứng và chuyển trạng thái sang 2 (Đang giao)
                    var donHang = await _context.DonHangs.FindAsync(model.MaDonHang);
                    if (donHang != null)
                    {
                        donHang.TrangThai = 2; // 2 = Đang giao
                        _context.DonHangs.Update(donHang);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync(); // Xác nhận hoàn tất cả 2 việc
                    return true;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync(); // Lỗi thì hủy bỏ toàn bộ
                    return false;
                }
            }
        }

        public async Task<PhieuGiaoHang> GetByOrderId(int orderId)
        {
            return await _context.PhieuGiaoHangs
                .Include(p => p.DonViVanChuyen)
                .Include(p => p.LienHe)
                .Include(p => p.DonHang)
                    .ThenInclude(d => d.PhuongThucThanhToan) // Nhánh 1: Lấy phương thức thanh toán
                .Include(p => p.DonHang)
                    .ThenInclude(d => d.User)               // Nhánh 2: Lấy thông tin User để có Email
                .FirstOrDefaultAsync(p => p.MaDonHang == orderId);
        }

        public async Task<PhieuGiaoHang> GetById(string id)
        {
            return await _context.PhieuGiaoHangs
                .Include(p => p.LienHe)
                .Include(p => p.DonHang)
                    .ThenInclude(d => d.User)
                .Include(p => p.DonViVanChuyen) // Nạp thông tin DVVC
                .FirstOrDefaultAsync(p => p.MaPhieuGiao == id);
        }
    }
}