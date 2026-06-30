using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class PhieuXuatKhoRepository : IPhieuXuatKhoRepository
    {
        private readonly HacomDbContext _context;

        public PhieuXuatKhoRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PhieuXuatKho PreparePhieuXuatKho(int maDonHang, string maNhanVienKho)
        {
            var donHang = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(d => d.MaDonHang == maDonHang);

            if (donHang == null) throw new Exception("Không tìm thấy đơn hàng!");
            if (donHang.TrangThai != 1) throw new Exception("Đơn hàng phải ở trạng thái Đã Duyệt mới có thể xuất kho!");
            if (_context.PhieuXuatKhos.Any(px => px.MaDonHang == maDonHang)) throw new Exception("Đơn hàng này đã được lập phiếu xuất kho trước đó!");

            var phieuXuat = new PhieuXuatKho
            {
                MaPhieuXuat = "XK" + DateTime.Now.ToString("ddMMyy") + donHang.MaDonHang,
                NgayXuat = DateTime.Now,
                MaDonHang = donHang.MaDonHang,
                MaNhanVien = maNhanVienKho,
                HoTenNguoiNhan = donHang.TenNguoiNhan,
                SoDienThoai = donHang.SDTNhan,
                DiaChiNhan = donHang.DiaChiNhan,
                LyDoXuat = "Xuất bán hàng",
                HinhThucThanhToan = donHang.MaPhuongThuc == 1 ? "Chuyển khoản" : "Tiền mặt"
            };
            return phieuXuat;
        }

        public PhieuXuatKho LuuPhieuXuatMoi(PhieuXuatKho model)
        {
            var donHang = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(d => d.MaDonHang == model.MaDonHang);

            if (donHang == null) throw new Exception("Không tìm thấy đơn hàng gốc!");

            var danhSachMaSP = donHang.ChiTietDonHangs.Select(ct => ct.MaSanPham).ToList();

            var khoSanPhams = _context.SanPhams
                .Where(s => danhSachMaSP.Contains(s.MaSanPham))
                .ToDictionary(s => s.MaSanPham);

            var khoSerials = _context.SerialSanPhams
                .Where(s => danhSachMaSP.Contains(s.MaSanPham) && s.TrangThai == 1) 
                .OrderBy(s => s.NgayNhapKho) 
                .ToList() 
                .GroupBy(s => s.MaSanPham)
                .ToDictionary(g => g.Key, g => g.ToList());

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.PhieuXuatKhos.Add(model);

                foreach (var ct in donHang.ChiTietDonHangs)
                {
                    var danhSachSerialXuats = khoSerials.ContainsKey(ct.MaSanPham)
                        ? khoSerials[ct.MaSanPham].Take(ct.SoLuong).ToList()
                        : new List<SerialSanPham>();

                    if (danhSachSerialXuats.Count < ct.SoLuong)
                    {
                        throw new Exception($"Sản phẩm '{ct.SanPham?.TenSanPham}' không đủ Serial khả dụng (Cần: {ct.SoLuong}, Có: {danhSachSerialXuats.Count}). Vui lòng kiểm tra lại Kho!");
                    }

                    foreach (var serial in danhSachSerialXuats)
                    {
                        serial.TrangThai = 2; 
                        serial.MaPhieuXuat = model.MaPhieuXuat;
                        serial.MaDonHang = model.MaDonHang;
                        _context.SerialSanPhams.Update(serial);
                    }

                    string chuoiSerial = string.Join(", ", danhSachSerialXuats.Select(s => s.SoSerial));

                    var ctPhieuXuat = new ChiTietPhieuXuat
                    {
                        MaPhieuXuat = model.MaPhieuXuat,
                        MaSanPham = ct.MaSanPham,
                        SoLuong = ct.SoLuong,
                        ThoiGianBaoHanh = ct.SanPham != null ? ct.SanPham.ThoiGianBaoHanh + " Tháng" : "0 Tháng",
                        SoSerial = chuoiSerial
                    };
                    _context.ChiTietPhieuXuats.Add(ctPhieuXuat);

                    if (khoSanPhams.TryGetValue(ct.MaSanPham, out var sanPhamTrongKho))
                    {
                        sanPhamTrongKho.SoLuong -= ct.SoLuong;
                        _context.SanPhams.Update(sanPhamTrongKho);
                    }
                }

                _context.SaveChanges();
                transaction.Commit(); 

                return model;
            }
            catch (Exception)
            {
                transaction.Rollback(); 
                throw; 
            }
        }

        public PageResult<PhieuXuatKho> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.PhieuXuatKhos
                .Include(p => p.Kho)
                .Include(p => p.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaPhieuXuat.Contains(searchString) ||
                                         x.HoTenNguoiNhan.Contains(searchString) ||
                                         x.SoDienThoai.Contains(searchString));
            }

            query = query.OrderByDescending(x => x.NgayXuat);

            return query.ToPageResult(page, pageSize);
        }

        public PhieuXuatKho GetById(string maPhieuXuat)
        {
            return _context.PhieuXuatKhos
                .Include(p => p.ChiTietPhieuXuats)
                    .ThenInclude(ct => ct.SanPham)
                        .ThenInclude(s => s.DonViTinh)
                .Include(p => p.Kho)
                .Include(p => p.NhanVien)
                .Include(p => p.DonHang)
                .FirstOrDefault(p => p.MaPhieuXuat == maPhieuXuat);
        }
    }
}