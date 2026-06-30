using DocumentFormat.OpenXml.Office.CustomUI;
using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class PhieuNhapLaiRepository : IPhieuNhapLaiRepository
    {
        private readonly HacomDbContext _context;
        public PhieuNhapLaiRepository(HacomDbContext context) { _context = context; }

        public bool Create(PhieuNhapLai model)
        {
            var danhSachMaSP = model.ChiTietNhapLais.Select(c => c.MaSanPham).Distinct().ToList();
            var danhSachSerial = model.ChiTietNhapLais.Select(c => c.SoSerial).Distinct().ToList();

            var khoSanPham = _context.SanPhams
                .Where(s => danhSachMaSP.Contains(s.MaSanPham))
                .ToDictionary(s => s.MaSanPham);

            var khoSerialTrenRam = _context.SerialSanPhams
                .Where(s => danhSachSerial.Contains(s.SoSerial))
                .ToDictionary(s => s.SoSerial);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                foreach (var ct in model.ChiTietNhapLais)
                {
                    decimal tienKhauHao = ct.DonGiaTrenHoaDon * (decimal)(ct.PhanTramKhauHao/100);
                    decimal tienHoanThucTe = ct.DonGiaTrenHoaDon - tienKhauHao;
                    if(ct.SoTienHoanTra != tienHoanThucTe)
                    {
                        throw new Exception($"Lỗi bảo mật: Số tiền hoàn trả của '{ct.MaSanPham}' đã bị can thiệp. Giao dịch bị hủy!");
                    }
                }
                _context.PhieuNhapLais.Add(model);

                foreach (var ct in model.ChiTietNhapLais)
                {
                    if (khoSanPham.TryGetValue(ct.MaSanPham, out var sp))
                    {
                        sp.SoLuong += 1;
                        _context.SanPhams.Update(sp);
                    }

                    if (khoSerialTrenRam.TryGetValue(ct.SoSerial, out var serial))
                    {
                        serial.TrangThai = 1; // Đưa về lại kho
                        serial.MaPhieuXuat = null; // Tẩy lịch sử phiếu xuất
                        serial.MaDonHang = null; // Tẩy lịch sử đơn hàng
                        _context.SerialSanPhams.Update(serial);
                    }
                }
                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }
        }


        public PageResult<PhieuNhapLai> GetPaging(string search, int page, int size)
        {
            var query = _context.PhieuNhapLais
                .Include(p => p.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.MaPhieuNhapLai.Contains(search) ||
                                         p.TenKhachHang.Contains(search) ||
                                         p.SoDienThoai.Contains(search) ||
                                         p.MaDonHang.ToString() == search);
            }

            //int totalRow = query.Count();
            //var data = query.OrderByDescending(p => p.NgayLapPhieu)
            //                .Skip((page - 1) * size)
            //                .Take(size).ToList();

            //return new PageResult<PhieuNhapLai>
            //{
            //    Items = data,
            //    CurrentPage = page,
            //    TotalPages = (int)Math.Ceiling((double)totalRow / size)
            //};

            query = query.OrderByDescending(p => p.NgayLapPhieu);
            return query.ToPageResult(page, size);
        }

        public PhieuNhapLai GetById(string id)
        {
            return _context.PhieuNhapLais
                .Include(p => p.NhanVien)
                .Include(p => p.DonHang)
                .Include(p => p.ChiTietNhapLais)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(p => p.MaPhieuNhapLai == id);
        }
        public object TraCuuThongTinHoanTra(string loaiTraCuu, string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();
            var validStatuses = new[] { 1, 3, 4, 6 };
            var query = _context.DonHangs.Where(d => validStatuses.Contains(d.TrangThai));

            if (loaiTraCuu == "SDT")
            {
                query = query.Where(d => d.SDTNhan == tuKhoa).OrderByDescending(d => d.NgayTao);
            }
            else if (loaiTraCuu == "SERIAL")
            {
                var maDonHang = _context.SerialSanPhams
                    .Where(s => s.SoSerial == tuKhoa)
                    .Select(s => s.MaDonHang)
                    .FirstOrDefault();

                if (maDonHang == null)
                    return new { success = false, message = "Không tìm thấy Số Serial này trong lịch sử xuất kho!" };

                query = query.Where(d => d.MaDonHang == maDonHang);
            }
            else // Tra theo MADON
            {
                if (!int.TryParse(tuKhoa, out int maDH))
                    return new { success = false, message = "Mã đơn hàng phải là số!" };

                query = query.Where(d => d.MaDonHang == maDH);
            }

            var danhSachDonHang = query.Select(d => new
            {
                d.MaDonHang,
                d.TenNguoiNhan,
                d.SDTNhan,
                d.NgayTao,
                NgayTinhKhauHao = d.NgayHoanThanh ?? d.NgayTao,
                d.TongTienHang,
                d.SoTienGiam,
                ChiTiet = d.ChiTietDonHangs.Select(ct => new { ct.MaSanPham, ct.SanPham.TenSanPham, ct.DonGia, ct.SoLuong }).ToList()
            }).ToList();

            if (!danhSachDonHang.Any())
                return new { success = false, message = "Không tìm thấy đơn hàng nào khớp với thông tin!" };

            var danhSachMaDH = danhSachDonHang.Select(d => d.MaDonHang).ToList();

            var khoSerialDaXuat = _context.SerialSanPhams
                .Where(s => s.MaDonHang != null && danhSachMaDH.Contains(s.MaDonHang.Value))
                .ToList() 
                .GroupBy(s => $"{s.MaDonHang}_{s.MaSanPham}") 
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.SoSerial).FirstOrDefault() ?? "" 
                );

            var danhSachSanPhamHopLe = new List<object>();
            string tenKhachHang = danhSachDonHang.First().TenNguoiNhan;
            string soDienThoai = danhSachDonHang.First().SDTNhan;

            foreach (var dh in danhSachDonHang)
            {
                int soNgaySuDung = (DateTime.Now.Date - dh.NgayTinhKhauHao.Date).Days;
                if (soNgaySuDung > 15) continue; // Bỏ qua quá hạn

                double phanTramKhauHao = soNgaySuDung <= 5 ? 10 : (soNgaySuDung <= 10 ? 15 : 20);

                foreach (var ct in dh.ChiTiet)
                {
                        decimal tyTrong = dh.TongTienHang > 0 ? (ct.DonGia * ct.SoLuong) / dh.TongTienHang : 0;
                        decimal tienGiamMonNay = dh.SoTienGiam * tyTrong;
                        decimal giaThucMua1SP = ct.DonGia - (tienGiamMonNay / ct.SoLuong);

                    string keyTraCuu = $"{dh.MaDonHang}_{ct.MaSanPham}";
                    khoSerialDaXuat.TryGetValue(keyTraCuu, out string serialDaXuat);

                    if (string.IsNullOrEmpty(serialDaXuat))
                        continue;

                    if (loaiTraCuu == "SERIAL" && serialDaXuat.ToUpper() != tuKhoa.ToUpper()) continue;

                    if (giaThucMua1SP > 1000000) // Chỉ tính SP > 1 triệu
                    {
                        danhSachSanPhamHopLe.Add(new
                        {
                            MaDonHang = dh.MaDonHang,
                            MaSanPham = ct.MaSanPham,
                            TenSanPham = ct.TenSanPham,
                            DonGiaTrenHoaDon = giaThucMua1SP,
                            NgayMua = dh.NgayTinhKhauHao.ToString("yyyy-MM-dd"),
                            NgayMuaHienThi = dh.NgayTinhKhauHao.ToString("dd/MM/yyyy HH:mm"),
                            SoNgaySuDung = soNgaySuDung,
                            PhanTramKhauHao = phanTramKhauHao,
                            SoTienHoanTra = giaThucMua1SP * (decimal)(1 - phanTramKhauHao / 100),
                            SoSerial = serialDaXuat
                        });
                    }
                }
            }

            if (!danhSachSanPhamHopLe.Any())
                return new { success = false, message = "Các đơn hàng tìm thấy đều đã quá hạn, dưới 1 triệu, hoặc ĐÃ ĐƯỢC TRẢ LẠI trước đó!" };

            return new { success = true, tenKhachHang = tenKhachHang, soDienThoai = soDienThoai, danhSachSanPham = danhSachSanPhamHopLe };
        }
    }
}