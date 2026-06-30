using HacomShop.Web.Data;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class DonViTinhRepository : IDonViTinhRepository
    {
        private readonly HacomDbContext _context;
        public DonViTinhRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<DonViTinh> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.DonViTinhs.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenDonViTinh.Contains(searchString));
            }
            query = query.OrderBy(x => x.MaDonViTinh); //sx tăng dần

            return query.ToPageResult(page, pageSize);
        }

        public void Add(DonViTinh donViTinh)
        {
            _context.DonViTinhs.Add(donViTinh);
            _context.SaveChanges();
        }
        public void Update(DonViTinh donViTinh)
        {
            _context.DonViTinhs.Update(donViTinh);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var item = _context.DonViTinhs.Find(id);
            if (item != null)
            {
                _context.DonViTinhs.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}
