using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class HangSanXuatRepository : IHangSanXuatRepository
    {
        private readonly HacomDbContext _context;

        public HangSanXuatRepository(HacomDbContext context)
        {
            _context = context;
        }

        // 👉 Triển khai hàm kiểm tra trùng lặp
        public bool CheckExists(string maHang)
        {
            // Trả về true nếu trong CSDL đã có mã này
            return _context.HangSanXuats.Any(x => x.MaHang == maHang.Trim());
        }

        public PageResult<HangSanXuat> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.HangSanXuats.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaHang.Contains(searchString) ||
                                         x.TenHang.Contains(searchString));
            }

            query = query.OrderBy(x => x.MaHang);

            return query.ToPageResult(page, pageSize);
        }

        public void Add(HangSanXuat hangSanXuat)
        {
            _context.HangSanXuats.Add(hangSanXuat);
            _context.SaveChanges();
        }

        public void Update(HangSanXuat hangSanXuat)
        {
            _context.HangSanXuats.Update(hangSanXuat);
            _context.SaveChanges();
        }

        public void Delete(string id)
        {
            var item = _context.HangSanXuats.Find(id);
            if (item != null)
            {
                _context.HangSanXuats.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}