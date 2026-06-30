using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class HoaDonSuaChuaRepository : IHoaDonSuaChuaRepository
    {
        private readonly HacomDbContext _context;

        public HoaDonSuaChuaRepository(HacomDbContext context)
        {
            _context = context;
        }

        public HoaDonSuaChua TaoHoaDonTuPhieuSua(string maPhieu, string maNhanVien)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var phieu = _context.PhieuSuaChuaDichVus
                    .Include(p => p.ChiTietSuaChuas)
                    .FirstOrDefault(p => p.MaPhieuSuaChua == maPhieu);

                if (phieu == null || phieu.TrangThai != 4)
                    throw new Exception("Phiếu không hợp lệ hoặc chưa hoàn thành!");

                if (_context.HoaDonSuaChuas.Any(h => h.MaPhieuSuaChua == maPhieu))
                    throw new Exception("Hóa đơn cho phiếu này đã được lập!");

                var hoaDon = new HoaDonSuaChua
                {
                    MaHoaDon = "HDS" + DateTime.Now.ToString("ddMMyyHHmmss"),
                    MaPhieuSuaChua = phieu.MaPhieuSuaChua,
                    MaNhanVien = maNhanVien,
                    NgayLap = DateTime.Now,
                    TongTien = phieu.TongTienDuKien,
                    TrangThaiThanhToan = 1 
                };

                _context.HoaDonSuaChuas.Add(hoaDon);

                foreach (var ct in phieu.ChiTietSuaChuas)
                {
                    var ctHoaDon = new ChiTietHoaDonSuaChua
                    {
                        MaHoaDon = hoaDon.MaHoaDon,
                        TenHangMuc = ct.TenHangMuc,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia,
                        ThanhTien = ct.ThanhTien
                    };
                    _context.ChiTietHoaDonSuaChuas.Add(ctHoaDon);
                }
                phieu.TrangThai = 5; 
                _context.PhieuSuaChuaDichVus.Update(phieu);

                _context.SaveChanges();
                transaction.Commit(); 
                return hoaDon;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw;
            }
        }

        public HoaDonSuaChua GetById(string maHoaDon)
        {
            return _context.HoaDonSuaChuas
                .Include(h => h.ChiTietHoaDons)
                .Include(h => h.PhieuSuaChua)
                .Include(h => h.NhanVien)
                .FirstOrDefault(h => h.MaHoaDon == maHoaDon);
        }
    }
}