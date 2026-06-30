using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class ThongSoKyThuatRepository : IThongSoKyThuatRepository
    {
        private readonly HacomDbContext _context;
        public ThongSoKyThuatRepository(HacomDbContext context) => _context = context;

        public IEnumerable<ThongSoKyThuat> GetBySanPham(string maSanPham)
            => _context.ThongSoKyThuats.Where(x => x.MaSanPham == maSanPham).ToList();

        public void UpdateSpecs(string maSanPham, List<ThongSoKyThuat> specs)
        {
            // Xóa toàn bộ thông số cũ của sản phẩm đó và thêm mới lại (cách làm đơn giản nhất)
            var oldSpecs = _context.ThongSoKyThuats.Where(x => x.MaSanPham == maSanPham);
            _context.ThongSoKyThuats.RemoveRange(oldSpecs);

            _context.ThongSoKyThuats.AddRange(specs);
            _context.SaveChanges();
        }

        public void Add(ThongSoKyThuat spec) { _context.ThongSoKyThuats.Add(spec); _context.SaveChanges(); }

        public void Delete(int id)
        {
            var item = _context.ThongSoKyThuats.Find(id);
            if (item != null) { _context.ThongSoKyThuats.Remove(item); _context.SaveChanges(); }
        }
    }
}