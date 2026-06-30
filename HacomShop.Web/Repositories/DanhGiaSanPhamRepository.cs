using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class DanhGiaSanPhamRepository : IDanhGiaSanPhamRepository
    {
        private readonly HacomDbContext _context;
        public DanhGiaSanPhamRepository(HacomDbContext context) => _context = context;

        public IEnumerable<DanhGiaSanPham> GetBySanPham(string maSanPham)
            => _context.DanhGiaSanPhams.Where(x => x.MaSanPham == maSanPham).OrderByDescending(x => x.NgayDanhGia).ToList();

        public void Add(DanhGiaSanPham review) { _context.DanhGiaSanPhams.Add(review); _context.SaveChanges(); }

        public void Delete(int id)
        {
            var item = _context.DanhGiaSanPhams.Find(id);
            if (item != null) { _context.DanhGiaSanPhams.Remove(item); _context.SaveChanges(); }
        }

        public double GetAverageRating(string maSanPham)
        {
            var reviews = _context.DanhGiaSanPhams.Where(x => x.MaSanPham == maSanPham);
            if (!reviews.Any()) return 0;
            return reviews.Average(x => x.Sao);
        }
        public DanhGiaSanPham GetById(int id)
        {
            return _context.DanhGiaSanPhams.Find(id);
        }

        public void Update(DanhGiaSanPham review)
        {
            _context.DanhGiaSanPhams.Update(review);
            _context.SaveChanges();
        }
        public IEnumerable<DanhGiaSanPham> GetAllReviews()
        {
            // Dùng Include để lấy được cả tên sản phẩm
            return _context.DanhGiaSanPhams
                           .Include(x => x.SanPham)
                           .OrderByDescending(x => x.NgayDanhGia)
                           .ToList();
        }
    }
}