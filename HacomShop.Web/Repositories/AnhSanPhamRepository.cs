using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class AnhSanPhamRepository : IAnhSanPhamRepository
    {
        private readonly HacomDbContext _context;
        public AnhSanPhamRepository(HacomDbContext context) => _context = context;

        public IEnumerable<AnhSanPham> GetBySanPham(string maSanPham)
            => _context.AnhSanPhams.Where(x => x.MaSanPham == maSanPham).ToList();

        public void Add(AnhSanPham anh)
        {
            _context.AnhSanPhams.Add(anh);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _context.AnhSanPhams.Find(id);
            if (item != null) { _context.AnhSanPhams.Remove(item); _context.SaveChanges(); }
        }
    }
}