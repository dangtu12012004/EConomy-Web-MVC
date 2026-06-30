using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class KhuyenMaiRepository : IKhuyenMaiRepository
    {
        private readonly HacomDbContext _context;

        public KhuyenMaiRepository(HacomDbContext context)
        {
            _context = context;
        }

        public IEnumerable<KhuyenMai> GetAll()
        {
            return _context.KhuyenMais.ToList();
        }

        public KhuyenMai GetById(string maKhuyenMai)
        {
            return _context.KhuyenMais
                .FirstOrDefault(s => s.MaKhuyenMai == maKhuyenMai);
        }
        public PageResult<KhuyenMai> GetPaging(string searchString, string maKhuyenMai, int page, int pageSize)
        {
            var query = _context.KhuyenMais
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenChuongTrinh.Contains(searchString) || x.MaKhuyenMai.Contains(searchString));
            }

            query = query.OrderByDescending(s => s.MaKhuyenMai);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(KhuyenMai khuyenMai)
        {
            _context.KhuyenMais.Add(khuyenMai);
            _context.SaveChanges();
        }

        public void Update(KhuyenMai khuyenMai)
        {
            _context.KhuyenMais.Update(khuyenMai);
            _context.SaveChanges();
        }

        public void Delete(string maKhuyenMai)
        {
            var khuyenMai = _context.KhuyenMais.Find(maKhuyenMai);
            if (khuyenMai != null)
            {
                _context.KhuyenMais.Remove(khuyenMai);
                _context.SaveChanges();
            }
        }
    }
}