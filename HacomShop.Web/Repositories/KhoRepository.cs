using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class KhoRepository : IKhoRepository
    {
        private readonly HacomDbContext _context;

        public KhoRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<Kho> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.Khos.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaKho.Contains(searchString) ||
                                         x.TenKho.Contains(searchString));
            }

            query = query.OrderBy(x => x.MaKho);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(Kho kho)
        {
            _context.Khos.Add(kho);
            _context.SaveChanges();
        }

        public void Update(Kho kho)
        {
            _context.Khos.Update(kho);
            _context.SaveChanges();
        }

        public void Delete(string id)
        {
            var item = _context.Khos.Find(id);
            if (item != null)
            {
                _context.Khos.Remove(item);
                _context.SaveChanges();
            }
        }

        public bool CheckExists(string maKho)
        {
            return _context.Khos.Any(k => k.MaKho == maKho);
        }
    }
}