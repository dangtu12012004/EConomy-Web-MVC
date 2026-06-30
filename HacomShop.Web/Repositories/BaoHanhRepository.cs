using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class BaoHanhRepository : IBaoHanhRepository
    {
        private readonly HacomDbContext _context;

        public BaoHanhRepository(HacomDbContext context)
        {
            _context = context;
        }

        public List<TraCuuBaoHanhViewModel> TraCuuBaoHanh(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<TraCuuBaoHanhViewModel>();
            }

            keyword = keyword.Trim().ToLower();

            var query = (from s in _context.SerialSanPhams
                         join d in _context.DonHangs on s.MaDonHang equals d.MaDonHang
                         join sp in _context.SanPhams on s.MaSanPham equals sp.MaSanPham

                         where s.SoSerial.ToLower().Contains(keyword) ||
                               d.SDTNhan.ToLower().Contains(keyword)

                         select new TraCuuBaoHanhViewModel
                         {
                             MaSanPham = sp.MaSanPham,
                             TenSanPham = sp.TenSanPham,
                             SoSerial = s.SoSerial,

                             NgayMua = d.NgayTao,
                             NgayNhanHang = d.NgayHoanThanh,

                             SoThangBaoHanh = sp.ThoiGianBaoHanh,

                             MaPhieuXuat = d.MaDonHang.ToString(),
                             HoTenKhachHang = d.TenNguoiNhan,
                             SoDienThoai = d.SDTNhan,
                             DiaChi = d.DiaChiNhan
                         }).ToList();

            return query;
        }
    }
}