using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class ChucVuRepository : IChucVuRepository
    {
        private readonly HacomDbContext _context;
        public ChucVuRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<ChucVu> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.ChucVus.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenChucVu.Contains(searchString));
            }
            query = query.OrderBy(x => x.MaChucVu);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(ChucVu chucVu)
        {
            _context.ChucVus.Add(chucVu);
            _context.SaveChanges();
        }
        public void Update(ChucVu chucVu)
        {
            _context.ChucVus.Update(chucVu);
            _context.SaveChanges();
        }
        public void Delete(string id)
        {
            var item = _context.ChucVus.Find(id);
            if (item != null)
            {
                _context.ChucVus.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}
