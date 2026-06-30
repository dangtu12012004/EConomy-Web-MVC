using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class TiepNhanBaoHanhRepository : ITiepNhanBaoHanhRepository
    {
        private readonly HacomDbContext _context;

        public TiepNhanBaoHanhRepository(HacomDbContext context)
        {
            _context = context;
        }

        public List<SanPham> LayDanhSachSanPham()
        {
            return _context.SanPhams.ToList();
        }

        public IQueryable<PhieuTiepNhan> LayDanhSachPhieuTiepNhan(string searchString, int? status, int? hinhThuc)
        {
            var query = _context.PhieuTiepNhans
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietTiepNhans)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.MaPhieuTiepNhan.Contains(searchString) ||
                                         p.TenKhachHang.Contains(searchString) ||
                                         p.SoDienThoai.Contains(searchString));
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.TrangThai == status.Value);
            }

            if (hinhThuc.HasValue)
            {
                query = query.Where(p => p.HinhThucXuLy == hinhThuc.Value);
            }

            return query.OrderByDescending(p => p.NgayTiepNhan);
        }

        public bool ThemPhieuTiepNhan(PhieuTiepNhan phieu)
        {
            try
            {
                var danhSachSerialMangDen = phieu.ChiTietTiepNhans
                    .Where(c => !string.IsNullOrEmpty(c.Serial))
                    .Select(c => c.Serial.Trim())
                    .ToList();

                var serialDangXuLy = _context.ChiTietTiepNhans
                    .Include(c => c.PhieuTiepNhan)
                    .Where(c => danhSachSerialMangDen.Contains(c.Serial)
                             && (c.PhieuTiepNhan.TrangThai == 1 || c.PhieuTiepNhan.TrangThai == 2))
                    .Select(c => c.Serial)
                    .ToList();

                if (serialDangXuLy.Any())
                {
                    throw new Exception($"Các mã Serial sau đang được xử lý trong một phiếu tiếp nhận khác: [{string.Join(", ", serialDangXuLy)}]. Không thể tiếp nhận trùng lặp!");
                }

                _context.PhieuTiepNhans.Add(phieu);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }
        }

        public string LayMaSanPhamTuSerial(string serial)
        {
            var serialObj = _context.SerialSanPhams.FirstOrDefault(x => x.SoSerial == serial);
            return serialObj?.MaSanPham;
        }

        public PhieuTiepNhan LayChiTietPhieu(string maPhieu)
        {
            return _context.PhieuTiepNhans
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietTiepNhans)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefault(p => p.MaPhieuTiepNhan == maPhieu);
        }
    }
}