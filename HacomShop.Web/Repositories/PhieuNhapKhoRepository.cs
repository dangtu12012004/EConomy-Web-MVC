using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class PhieuNhapKhoRepository : IPhieuNhapKhoRepository
    {
        private readonly HacomDbContext _context;

        public PhieuNhapKhoRepository(HacomDbContext context)
        {
            _context = context;
        }
        public PageResult<PhieuNhapKho> GetPaging(string searchString, string maKho, int page, int pageSize)
        {
            var query = _context.PhieuNhapKhos
                .Include(x => x.NhaCungCap)
                .Include(x => x.Kho)
                .Include(x => x.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaPhieuNhap.Contains(searchString) ||
                                         x.NhaCungCap.TenNhaCungCap.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(maKho))
            {
                query = query.Where(x => x.MaKho == maKho);
            }

            query = query.OrderByDescending(x => x.NgayNhap);

            return query.ToPageResult(page, pageSize);
        }

        public PhieuNhapKho GetDetails(string maPhieuNhap)
        {
            return _context.PhieuNhapKhos
                .Include(x => x.NhaCungCap)
                .Include(x => x.Kho)
                .Include(x => x.NhanVien)
                .Include(x => x.ChiTietPhieuNhaps)
                    .ThenInclude(c => c.SanPham)
                        .ThenInclude(s => s.DonViTinh)
                .FirstOrDefault(x => x.MaPhieuNhap == maPhieuNhap);
        }
        public string TaoPhieuNhap(PhieuNhapViewModel model, string maNhanVien)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    decimal tongTienPhieu = model.ChiTiet.Sum(x => x.SoLuong * x.DonGia);
                    var phieuNhap = new PhieuNhapKho
                    {
                        MaPhieuNhap = model.MaPhieuNhap,
                        MaNhaCungCap = model.MaNhaCungCap,
                        MaKho = model.MaKho,
                        GhiChu = model.GhiChu,
                        TongTien = tongTienPhieu,
                        NgayNhap = DateTime.Now,
                        MaNhanVien = maNhanVien
                    };
                    _context.PhieuNhapKhos.Add(phieuNhap);

                    foreach (var item in model.ChiTiet)
                    {
                        var chiTiet = new ChiTietPhieuNhap
                        {
                            MaPhieuNhap = phieuNhap.MaPhieuNhap,
                            MaSanPham = item.MaSanPham,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia,
                            ThanhTien = item.SoLuong * item.DonGia
                        };
                        _context.ChiTietPhieuNhaps.Add(chiTiet);

                        if (item.SerialNumbers == null || !item.SerialNumbers.Any(s => !string.IsNullOrWhiteSpace(s)))
                        {
                            throw new Exception($"Lỗi thiếu Serial: Sản phẩm '{item.MaSanPham}' bắt buộc phải được quét mã Serial!");
                        }

                        var danhSachSerialDocNhat = item.SerialNumbers
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Select(s => s.Trim())
                                .Distinct()
                                .ToList();

                        if (danhSachSerialDocNhat.Count != item.SoLuong)
                        {
                            throw new Exception($"Lỗi lệch số lượng: Sản phẩm '{item.MaSanPham}' nhập {item.SoLuong} cái, nhưng hệ thống ghi nhận {danhSachSerialDocNhat.Count} mã Serial hợp lệ (Vui lòng kiểm tra xem có quét thiếu hoặc quét trùng mã nào không)!");
                        }

                        foreach (var maSerialQuet in danhSachSerialDocNhat)
                        {
                            var serialNghiVan = _context.SerialSanPhams.FirstOrDefault(s => s.SoSerial == maSerialQuet);

                            if (serialNghiVan != null)
                            {
                                if (serialNghiVan.TrangThai == 2)
                                {
                                    serialNghiVan.TrangThai = 1;
                                    serialNghiVan.MaPhieuXuat = null;
                                    serialNghiVan.MaDonHang = null;
                                    serialNghiVan.MaPhieuNhap = phieuNhap.MaPhieuNhap;

                                    _context.SerialSanPhams.Update(serialNghiVan);
                                }

                            }
                            else
                            {
                                var serialMoi = new SerialSanPham
                                {
                                    SoSerial = maSerialQuet,
                                    MaSanPham = item.MaSanPham,
                                    MaPhieuNhap = phieuNhap.MaPhieuNhap,
                                    TrangThai = 1
                                };
                                _context.SerialSanPhams.Add(serialMoi);
                            }
                        }
                        var sanPhamGoc = _context.SanPhams.Find(item.MaSanPham);
                        if (sanPhamGoc != null)
                        {
                            sanPhamGoc.SoLuong += item.SoLuong;
                            _context.SanPhams.Update(sanPhamGoc);
                        }
                    }

                    _context.SaveChanges();
                    transaction.Commit();

                    return string.Empty;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return ex.Message;
                }
            }
        }

        public List<NhaCungCap> LayDanhSachNhaCungCap()
        {
            return _context.NhaCungCaps.ToList();
        }

        public List<Kho> LayDanhSachKho()
        {
            return _context.Khos.ToList();
        }

        public object LayDanhSachSanPhamRanhGioi()
        {
            return _context.SanPhams.Select(s => new { s.MaSanPham, s.TenSanPham }).ToList();
        }

    }
}