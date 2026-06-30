using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class NhaCungCapRepository : INhaCungCapRepository
    {
        private readonly HacomDbContext _context;
        public NhaCungCapRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PageResult<NhaCungCap> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.NhaCungCaps.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaNhaCungCap.Contains(searchString) ||
                                         x.TenNhaCungCap.Contains(searchString) ||
                                         x.SoDienThoai.Contains(searchString));
            }

            query = query.OrderBy(x => x.MaNhaCungCap);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(NhaCungCap nhaCungCap)
        {
            _context.NhaCungCaps.Add(nhaCungCap);
            _context.SaveChanges();
        }

        public void Update(NhaCungCap nhaCungCap)
        {
            _context.NhaCungCaps.Update(nhaCungCap);
            _context.SaveChanges();
        }

        public void Delete(string id)
        {

            var item = _context.NhaCungCaps.Find(id);
            if (item != null)
            {
                _context.NhaCungCaps.Remove(item);
                _context.SaveChanges();
            }
            else
            {
                throw new Exception("Không tìm thấy dữ liệu NCC");
            }
        }
        public bool CheckExists(string maNhaCungCap)
        {
            return _context.NhaCungCaps.Any(x => x.MaNhaCungCap == maNhaCungCap);
        }
    }
}