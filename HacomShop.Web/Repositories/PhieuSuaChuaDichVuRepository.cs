using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace HacomShop.Web.Repositories
{
    public class PhieuSuaChuaDichVuRepository : IPhieuSuaChuaDichVuRepository
    {
        private readonly HacomDbContext _context;

        public PhieuSuaChuaDichVuRepository(HacomDbContext context)
        {
            _context = context;
        }

        public bool TaoPhieu(PhieuSuaChuaDichVu model)
        {
            try
            {
                _context.PhieuSuaChuaDichVus.Add(model);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                throw;
            }
        }

        public PageResult<PhieuSuaChuaDichVu> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.PhieuSuaChuaDichVus
                .Include(p => p.NhanVien) 
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaPhieuSuaChua.Contains(searchString) ||
                                         x.TenKhachHang.Contains(searchString) ||
                                         x.SoDienThoai.Contains(searchString));
            }

            //int totalRow = query.Count();
            //var data = query.OrderByDescending(x => x.NgayLapPhieu)
            //                .Skip((page - 1) * pageSize)
            //                .Take(pageSize)
            //                .ToList();

            //return new PageResult<PhieuSuaChuaDichVu>
            //{
            //    Items = data,
            //    CurrentPage = page,
            //    TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            //};
            query = query.OrderByDescending(x => x.NgayLapPhieu);
            return query.ToPageResult(page, pageSize);
        }

        public PhieuSuaChuaDichVu GetById(string id)
        {
            return _context.PhieuSuaChuaDichVus
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietSuaChuas) 
                .FirstOrDefault(p => p.MaPhieuSuaChua == id);
        }

        public bool ThemChiTietBaoGia(ChiTietSuaChuaDichVu chiTiet)
        {
            chiTiet.ThanhTien = chiTiet.SoLuong * chiTiet.DonGia;
            _context.ChiTietSuaChuaDichVus.Add(chiTiet);

            var phieu = _context.PhieuSuaChuaDichVus.Find(chiTiet.MaPhieuSuaChua);
            if(phieu == null || (phieu.TrangThai != 1 && phieu.TrangThai != 2))
            {
                throw new Exception("Chỉ được thêm hạng mục khi chờ báo giá hoặc đang sửa chữa");
            }
            if (phieu != null)
            {
                phieu.TongTienDuKien += chiTiet.ThanhTien;
            }

            _context.SaveChanges();
            return true;
        }

        public bool XoaChiTietBaoGia(int idChiTiet)
        {
            var chiTiet = _context.ChiTietSuaChuaDichVus.Find(idChiTiet);
            if (chiTiet != null)
            {
                var phieu = _context.PhieuSuaChuaDichVus.Find(chiTiet.MaPhieuSuaChua);
                if(phieu != null && phieu.TrangThai != 1 && phieu.TrangThai != 2)
                {
                    throw new Exception("Không thể xóa khi xuất hóa đơn hoặc đã hoàn thành");
                }
                if (phieu != null) phieu.TongTienDuKien -= chiTiet.ThanhTien;

                _context.ChiTietSuaChuaDichVus.Remove(chiTiet);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public bool CapNhatTrangThai(string idPhieu, int trangThaiMoi)
        {
            var phieu = _context.PhieuSuaChuaDichVus.Find(idPhieu);
            if (phieu != null)
            {
                phieu.TrangThai = trangThaiMoi;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}