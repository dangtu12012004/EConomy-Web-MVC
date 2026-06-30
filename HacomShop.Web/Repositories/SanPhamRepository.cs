using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class SanPhamRepository : ISanPhamRepository
    {
        private readonly HacomDbContext _context;

        public SanPhamRepository(HacomDbContext context)
        {
            _context = context;
        }

        public IEnumerable<SanPham> GetAll()
        {
            return _context.SanPhams
                .Include(s => s.HangSanXuat)
                .Include(s => s.DonViTinh)
                .Include(s => s.LoaiSanPham)
                .ToList();
        }

        public SanPham GetById(string maSanPham)
        {
            return _context.SanPhams
                .Include(s => s.HangSanXuat)
                .Include(s => s.LoaiSanPham)
                    .ThenInclude(l => l.DanhMuc)
                .Include(s => s.DonViTinh)
                // QUAN TRỌNG: Phải có 3 dòng này để nạp dữ liệu từ bảng phụ
                .Include(s => s.AnhSanPhams)
                .Include(s => s.ThongSoKyThuats)
                .Include(s => s.DanhGias)
                .FirstOrDefault(s => s.MaSanPham == maSanPham);
        }
        public PageResult<SanPham> GetPaging(string searchString, string maHang, int? maLoaiSanPham, int page, int pageSize)
        {
            var query = _context.SanPhams
                .Include(s => s.HangSanXuat)
                .Include(s => s.DonViTinh)
                .Include(s => s.LoaiSanPham)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenSanPham.Contains(searchString) || x.MaSanPham.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(maHang))
            {
                query = query.Where(x => x.MaHang == maHang);
            }

            if (maLoaiSanPham.HasValue)
            {
                query = query.Where(s => s.MaLoaiSanPham == maLoaiSanPham.Value);
            }

            query = query.OrderByDescending(s => s.MaSanPham);

            return query.ToPageResult(page, pageSize);
        }

        public IEnumerable<SanPham> GetPromotionProducts(int take)
        {
            var now = DateTime.Now;
            return _context.SanPhams
                .Where(s => s.GiaSauGiam.HasValue && s.NgayBatDauKM <= now && s.NgayKetThucKM >= now)
                .OrderByDescending(s => s.NgayBatDauKM)
                .Take(take)
                .ToList();
        }

        public void AddReview(DanhGiaSanPham review)
        {
            _context.DanhGiaSanPhams.Add(review);
            _context.SaveChanges();
        }

        public IEnumerable<DanhGiaSanPham> GetReviews(string maSanPham)
        {
            return _context.DanhGiaSanPhams
                .Where(r => r.MaSanPham == maSanPham)
                .OrderByDescending(r => r.NgayDanhGia)
                .ToList();
        }

        public IEnumerable<ThongSoKyThuat> GetTechnicalSpecs(string maSanPham)
        {
            return _context.ThongSoKyThuats
                .Where(t => t.MaSanPham == maSanPham)
                .ToList();
        }

        public IEnumerable<AnhSanPham> GetProductImages(string maSanPham)
        {
            return _context.AnhSanPhams
                .Where(a => a.MaSanPham == maSanPham)
                .ToList();
        }

        public void Add(SanPham sanPham)
        {
            _context.SanPhams.Add(sanPham);
            _context.SaveChanges();
        }

        public void Update(SanPham sanPham, string usernameThucHien)
        {
            var existingInDb = _context.SanPhams.AsNoTracking().FirstOrDefault(p => p.MaSanPham == sanPham.MaSanPham);
            var existing = _context.SanPhams.Find(sanPham.MaSanPham);

            if (existing != null)
            {
                if (existingInDb != null && existingInDb.GiaNiemYet != sanPham.GiaNiemYet)
                {
                    var lichSuGia = new LichSuGiaSanPham
                    {
                        MaSanPham = sanPham.MaSanPham,
                        GiaCu = existingInDb.GiaNiemYet,
                        GiaMoi = sanPham.GiaNiemYet,
                        NgayThayDoi = DateTime.Now,
                        NguoiThayDoi = usernameThucHien // Lưu tên đích danh người sửa
                    };
                    _context.LichSuGiaSanPhams.Add(lichSuGia);
                }
                // Cập nhật thông tin cơ bản
                existing.TenSanPham = sanPham.TenSanPham;
                existing.MaHang = sanPham.MaHang;
                existing.GiaNiemYet = sanPham.GiaNiemYet;
                existing.ThoiGianBaoHanh = sanPham.ThoiGianBaoHanh;
                existing.MaDonViTinh = sanPham.MaDonViTinh;
                existing.MaLoaiSanPham = sanPham.MaLoaiSanPham;

                // Cập nhật thông tin ảnh nếu có thay đổi
                if (!string.IsNullOrEmpty(sanPham.DuongDanAnh))
                {
                    existing.DuongDanAnh = sanPham.DuongDanAnh;
                }

                // CẬP NHẬT CÁC TRƯỜNG KHUYẾN MÃI MỚI
                existing.GiaSauGiam = sanPham.GiaSauGiam;
                existing.NgayBatDauKM = sanPham.NgayBatDauKM;
                existing.NgayKetThucKM = sanPham.NgayKetThucKM;

                _context.SaveChanges();
            }
        }

        public void Delete(string maSanPham)
        {
            var sanPham = _context.SanPhams.Find(maSanPham);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
                _context.SaveChanges();
            }
        }
    }
}