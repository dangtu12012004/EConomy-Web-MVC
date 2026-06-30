using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class LoaiSanPhamRepository : ILoaiSanPhamRepository
    {
        private readonly HacomDbContext _context;

        public LoaiSanPhamRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<LoaiSanPham> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.LoaiSanPhams.Include(l => l.DanhMuc).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenLoaiSanPham.Contains(searchString));
            }

            // Sắp xếp theo ID giảm dần (mới nhất lên đầu)
            query = query.OrderBy(x => x.MaLoaiSanPham);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(LoaiSanPham loaiSanPham)
        {
            _context.LoaiSanPhams.Add(loaiSanPham);
            _context.SaveChanges();
        }

        public void Update(LoaiSanPham loaiSanPham)
        {
            _context.LoaiSanPhams.Update(loaiSanPham);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _context.LoaiSanPhams.Find(id);
            if (item != null)
            {
                _context.LoaiSanPhams.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}