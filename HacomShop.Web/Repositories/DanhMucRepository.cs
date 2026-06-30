using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class DanhMucRepository : IDanhMucRepository
    {
        private readonly HacomDbContext _context;
        public DanhMucRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<DanhMuc> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.DanhMucs.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.TenDanhMuc.Contains(searchString));
            }
            query = query.OrderBy(x => x.MaDanhMuc);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(DanhMuc danhMuc)
        {
            _context.DanhMucs.Add(danhMuc);
            _context.SaveChanges();
        }
        public void Update(DanhMuc danhMuc)
        {
            _context.DanhMucs.Update(danhMuc);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var item = _context.DanhMucs.Find(id);
            if(item!= null)
            {
                _context.DanhMucs.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}
