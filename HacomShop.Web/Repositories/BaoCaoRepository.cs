using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.ViewModels;

namespace HacomShop.Web.Repositories
{
    public class BaoCaoRepository : IBaoCaoRepository
    {
        private readonly HacomDbContext _context;

        public BaoCaoRepository(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<BaoCaoTongHopDTO> LayDuLieuBaoCaoAsync(DateTime ngayBatDau, DateTime ngayKetThucCuoiNgay)
        {
            var dto = new BaoCaoTongHopDTO();

            var listDonHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs).ThenInclude(c => c.SanPham)
                .Include(d => d.PhuongThucThanhToan)
                .Where(d => d.NgayTao >= ngayBatDau && d.NgayTao <= ngayKetThucCuoiNgay)
                .ToListAsync();

            // 1. THỐNG KÊ ĐƠN HÀNG
            dto.TongDon = listDonHang.Count;
            dto.DonThanhCong = listDonHang.Count(d => d.TrangThai == 3);
            dto.DonHuy = listDonHang.Count(d => d.TrangThai == 4);
            dto.DonBoom = listDonHang.Count(d => d.TrangThai == 6);
            dto.DonBoomCK = listDonHang.Count(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản");
            dto.DonBoomCod = listDonHang.Count(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc != "Chuyển khoản");

            // 2. TÀI CHÍNH CƠ BẢN
            dto.DoanhThuGoc = listDonHang.Where(d => d.TrangThai == 3 || (d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản")).Sum(d => d.ThanhTien);
            decimal phạtCod = listDonHang.Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc != "Chuyển khoản").Sum(d => d.PhiShip * 2);
            decimal phạtCk = listDonHang.Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản").Sum(d => d.PhiShip);
            dto.TongChiPhiShipBoom = phạtCod + phạtCk;
            dto.DoanhThuThuan = dto.DoanhThuGoc - dto.TongChiPhiShipBoom;

            var tatCaPhieuNhap = await _context.ChiTietPhieuNhaps.AsNoTracking().ToListAsync();
            decimal tongGiaVon = 0;
            var donHangGhiNhan = listDonHang.Where(d => d.TrangThai == 3 || (d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản"));

            foreach (var don in donHangGhiNhan)
            {
                foreach (var ctDon in don.ChiTietDonHangs)
                {
                    var phieuNhap = tatCaPhieuNhap.Where(pn => pn.MaSanPham == ctDon.MaSanPham).OrderByDescending(pn => pn.Id).FirstOrDefault();
                    tongGiaVon += ctDon.SoLuong * (phieuNhap != null ? phieuNhap.DonGia : 0);
                }
            }

            dto.TongGiaVon = tongGiaVon;
            dto.LoiNhuanThuan = dto.DoanhThuThuan - tongGiaVon;

            // 3. DOANH THU & CHI PHÍ KHÁC
            dto.TongTienNhap = await _context.PhieuNhapKhos.Where(p => p.NgayNhap >= ngayBatDau && p.NgayNhap <= ngayKetThucCuoiNgay).SumAsync(p => p.TongTien);
            dto.DoanhThuSuaChua = await _context.PhieuSuaChuaDichVus.Where(p => p.NgayLapPhieu >= ngayBatDau && p.NgayLapPhieu <= ngayKetThucCuoiNgay && (p.TrangThai == 4 || p.TrangThai == 5)).SumAsync(p => p.TongTienDuKien);
            dto.DoanhThuThanhLy = await _context.ChiTietPhieuThanhLys.Include(c => c.PhieuThanhLy).Where(c => c.PhieuThanhLy.NgayThanhLy >= ngayBatDau && c.PhieuThanhLy.NgayThanhLy <= ngayKetThucCuoiNgay).SumAsync(c => c.SoLuong * c.GiaThanhLy);

            dto.SpDaHet = await _context.SanPhams.CountAsync(s => s.SoLuong == 0);
            dto.SpSapHet = await _context.SanPhams.CountAsync(s => s.SoLuong > 0 && s.SoLuong <= 5);

            // 4. TOP SẢN PHẨM BÁN CHẠY
            dto.TopSanPham = donHangGhiNhan.SelectMany(d => d.ChiTietDonHangs).GroupBy(c => new { c.MaSanPham, c.SanPham.TenSanPham })
                .Select(g => {
                    var pn = tatCaPhieuNhap.Where(p => p.MaSanPham == g.Key.MaSanPham).OrderByDescending(p => p.Id).FirstOrDefault();
                    decimal giaVonSp = pn != null ? pn.DonGia : 0;
                    decimal tongDoanhThuSp = g.Sum(x => x.SoLuong * x.DonGia);
                    decimal tongGiaVonSp = g.Sum(x => x.SoLuong * giaVonSp);
                    return new TopSanPhamViewModel
                    {
                        MaSanPham = g.Key.MaSanPham,
                        TenSanPham = g.Key.TenSanPham,
                        SoLuongBan = g.Sum(x => x.SoLuong),
                        TongTien = tongDoanhThuSp,
                        LoiNhuanSp = tongDoanhThuSp - tongGiaVonSp
                    };
                }).OrderByDescending(o => o.SoLuongBan).Take(10).ToList();

            // 5. BIỂU ĐỒ TĂNG TRƯỞNG
            dto.BieuDoTangTruong = listDonHang.GroupBy(d => d.NgayTao.Date).Select(g => {
                var donDt = g.Where(d => d.TrangThai == 3 || (d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản"));
                decimal dtGoc = donDt.Sum(d => d.ThanhTien);
                decimal phạtC = g.Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc != "Chuyển khoản").Sum(d => d.PhiShip * 2);
                decimal phạtK = g.Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản").Sum(d => d.PhiShip);
                decimal dtThuan = dtGoc - (phạtC + phạtK);
                decimal giaVonNgay = donDt.SelectMany(d => d.ChiTietDonHangs).Sum(c => c.SoLuong * (tatCaPhieuNhap.Where(pn => pn.MaSanPham == c.MaSanPham).OrderByDescending(pn => pn.Id).FirstOrDefault()?.DonGia ?? 0));
                return new DuLieuTheoNgayViewModel { NgayRaw = g.Key, Ngay = g.Key.ToString("dd/MM"), DoanhThu = dtThuan, LoiNhuan = dtThuan - giaVonNgay };
            }).OrderBy(o => o.NgayRaw).ToList();

            // 6. THỐNG KÊ BẢO HÀNH
            dto.ThongKeBaoHanh = await _context.ChiTietTiepNhans.Include(c => c.PhieuTiepNhan).Include(c => c.SanPham)
                .Where(c => c.PhieuTiepNhan.NgayTiepNhan >= ngayBatDau && c.PhieuTiepNhan.NgayTiepNhan <= ngayKetThucCuoiNgay)
                .GroupBy(c => new { c.MaSanPham, c.SanPham.TenSanPham })
                .Select(g => new { TenSanPham = g.Key.TenSanPham, SoLuongLoi = g.Count() })
                .OrderByDescending(x => x.SoLuongLoi).Take(5).ToListAsync();

            // 7. KPI KỸ THUẬT VIÊN
            dto.KpiKyThuat = await _context.PhieuSuaChuaDichVus.Include(p => p.NhanVien)
                .Where(p => p.NgayLapPhieu >= ngayBatDau && p.NgayLapPhieu <= ngayKetThucCuoiNgay && (p.TrangThai == 4 || p.TrangThai == 5))
                .GroupBy(p => new { p.MaNhanVien, p.NhanVien.TenNhanVien })
                .Select(g => new { TenNhanVien = g.Key.TenNhanVien, SoPhieuHoanThanh = g.Count(), DoanhThuMangLai = g.Sum(x => x.TongTienDuKien) })
                .OrderByDescending(x => x.DoanhThuMangLai).Take(5).ToListAsync();

            // 8. KHÁCH HÀNG VIP
            var khachMua = listDonHang.Where(d => d.TrangThai == 3).GroupBy(d => new { d.SDTNhan, d.TenNguoiNhan })
                .Select(g => new { SDT = g.Key.SDTNhan, Ten = g.Key.TenNguoiNhan, Tien = g.Sum(x => x.ThanhTien) }).ToList();
            var khachSua = await _context.PhieuSuaChuaDichVus.Where(p => p.NgayLapPhieu >= ngayBatDau && p.NgayLapPhieu <= ngayKetThucCuoiNgay && (p.TrangThai == 4 || p.TrangThai == 5))
                .GroupBy(p => new { p.SoDienThoai, p.TenKhachHang })
                .Select(g => new { SDT = g.Key.SoDienThoai, Ten = g.Key.TenKhachHang, Tien = g.Sum(x => x.TongTienDuKien) }).ToListAsync();

            dto.TopVip = khachMua.Concat(khachSua).GroupBy(x => new { x.SDT, x.Ten })
                .Select(g => new { SoDienThoai = g.Key.SDT, TenKhachHang = g.Key.Ten, TongChiTieu = g.Sum(x => x.Tien) })
                .OrderByDescending(x => x.TongChiTieu).Take(5).ToList();

            dto.DanhSachDonBoom = listDonHang.Where(d => d.TrangThai == 6).OrderByDescending(d => d.NgayTao).ToList();
            dto.DanhSachDonHuy = listDonHang.Where(d => d.TrangThai == 4).OrderByDescending(d => d.NgayTao).ToList();

            // =========================================================================
            // TÍNH TOÁN ALL-TIME (TỪ TRƯỚC ĐẾN NAY - BỎ QUA BỘ LỌC NGÀY)
            // =========================================================================
            // 1. Tổng Thu All-time = Bán hàng + Sửa chữa + Thanh lý
            decimal doanhThuBanHangAllTime = await _context.DonHangs
                .Include(d => d.PhuongThucThanhToan)
                .Where(d => d.TrangThai == 3 || (d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản"))
                .SumAsync(d => d.ThanhTien);

            decimal doanhThuSuaChuaAllTime = await _context.PhieuSuaChuaDichVus
                .Where(p => p.TrangThai == 4 || p.TrangThai == 5)
                .SumAsync(p => p.TongTienDuKien);

            decimal doanhThuThanhLyAllTime = await _context.ChiTietPhieuThanhLys
                .SumAsync(c => c.SoLuong * c.GiaThanhLy);

            dto.TongThuAllTime = doanhThuBanHangAllTime + doanhThuSuaChuaAllTime + doanhThuThanhLyAllTime;

            // 2. Tổng Chi All-time = Nhập kho + Phạt Ship Boom
            decimal tienNhapAllTime = await _context.PhieuNhapKhos.SumAsync(p => p.TongTien);

            decimal phatCodAllTime = await _context.DonHangs
                .Include(d => d.PhuongThucThanhToan)
                .Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc != "Chuyển khoản")
                .SumAsync(d => d.PhiShip * 2);

            decimal phatCkAllTime = await _context.DonHangs
                .Include(d => d.PhuongThucThanhToan)
                .Where(d => d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản")
                .SumAsync(d => d.PhiShip);

            dto.TongChiAllTime = tienNhapAllTime + phatCodAllTime + phatCkAllTime;

            // 3. Tổng Dòng Tiền (Số Dư)
            dto.TongSoDuAllTime = dto.TongThuAllTime - dto.TongChiAllTime;
            return dto;
        }

        public async Task<byte[]> XuatExcelDoanhThuAsync(DateTime ngayBatDau, DateTime ngayKetThucCuoiNgay)
        {
            var listDonHang = await _context.DonHangs.Include(d => d.PhuongThucThanhToan)
                .Where(d => d.NgayTao >= ngayBatDau && d.NgayTao <= ngayKetThucCuoiNgay).ToListAsync();

            decimal doanhThuGoc = listDonHang.Where(d => d.TrangThai == 3 || (d.TrangThai == 6 && d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản")).Sum(d => d.ThanhTien);
            decimal chiPhiShipBoom = listDonHang.Where(d => d.TrangThai == 6).Sum(d => d.PhuongThucThanhToan.TenPhuongThuc == "Chuyển khoản" ? d.PhiShip : d.PhiShip * 2);
            decimal doanhThuThuan = doanhThuGoc - chiPhiShipBoom;
            decimal tongTienNhap = await _context.PhieuNhapKhos.Where(p => p.NgayNhap >= ngayBatDau && p.NgayNhap <= ngayKetThucCuoiNgay).SumAsync(p => p.TongTien);
            decimal doanhThuSuaChua = await _context.PhieuSuaChuaDichVus.Where(p => p.NgayLapPhieu >= ngayBatDau && p.NgayLapPhieu <= ngayKetThucCuoiNgay && (p.TrangThai == 4 || p.TrangThai == 5)).SumAsync(p => p.TongTienDuKien);
            decimal doanhThuThanhLy = await _context.ChiTietPhieuThanhLys.Include(c => c.PhieuThanhLy).Where(c => c.PhieuThanhLy.NgayThanhLy >= ngayBatDau && c.PhieuThanhLy.NgayThanhLy <= ngayKetThucCuoiNgay).SumAsync(c => c.SoLuong * c.GiaThanhLy);

            using (var workbook = new XLWorkbook())
            {
                var ws1 = workbook.Worksheets.Add("Tổng quan Tài chính");
                ws1.Cell(1, 1).Value = "Mục báo cáo"; ws1.Cell(1, 2).Value = "Số tiền (VNĐ)";
                ws1.Cell(2, 1).Value = "Tổng vốn nhập hàng:"; ws1.Cell(2, 2).Value = tongTienNhap;
                ws1.Cell(3, 1).Value = "Doanh thu bán lẻ (Thuần):"; ws1.Cell(3, 2).Value = doanhThuThuan;
                ws1.Cell(4, 1).Value = "Doanh thu sửa chữa:"; ws1.Cell(4, 2).Value = doanhThuSuaChua;
                ws1.Cell(5, 1).Value = "Doanh thu thanh lý:"; ws1.Cell(5, 2).Value = doanhThuThanhLy;
                ws1.Range("A1:B1").Style.Font.Bold = true; ws1.Range("A1:B1").Style.Fill.BackgroundColor = XLColor.LightBlue;
                ws1.Range("B2:B5").Style.NumberFormat.Format = "#,##0";
                ws1.Columns().AdjustToContents();

                var ws2 = workbook.Worksheets.Add("Chi tiết Đơn hàng");
                ws2.Cell(1, 1).Value = "Mã Đơn"; ws2.Cell(1, 2).Value = "Ngày"; ws2.Cell(1, 3).Value = "Khách Hàng"; ws2.Cell(1, 4).Value = "Thành Tiền";
                ws2.Range("A1:D1").Style.Font.Bold = true; ws2.Range("A1:D1").Style.Fill.BackgroundColor = XLColor.LightBlue;
                var donHangThanhCong = listDonHang.Where(d => d.TrangThai == 3).ToList();
                int row = 2;
                foreach (var item in donHangThanhCong)
                {
                    ws2.Cell(row, 1).Value = item.MaDonHang; ws2.Cell(row, 2).Value = item.NgayTao.ToString("dd/MM/yyyy");
                    ws2.Cell(row, 3).Value = item.TenNguoiNhan; ws2.Cell(row, 4).Value = item.ThanhTien;
                    ws2.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
                    row++;
                }
                ws2.Columns().AdjustToContents();

                var ws3 = workbook.Worksheets.Add("Chi tiết Đơn Boom");
                ws3.Cell(1, 1).Value = "Mã Đơn"; ws3.Cell(1, 2).Value = "Khách Hàng"; ws3.Cell(1, 3).Value = "Phí phạt Ship";
                ws3.Range("A1:C1").Style.Font.Bold = true; ws3.Range("A1:C1").Style.Fill.BackgroundColor = XLColor.LightBlue;
                var donBoom = listDonHang.Where(d => d.TrangThai == 6).ToList();
                row = 2;
                foreach (var item in donBoom)
                {
                    ws3.Cell(row, 1).Value = item.MaDonHang; ws3.Cell(row, 2).Value = item.TenNguoiNhan;
                    ws3.Cell(row, 3).Value = (item.PhuongThucThanhToan?.TenPhuongThuc == "Chuyển khoản") ? item.PhiShip : item.PhiShip * 2;
                    ws3.Cell(row, 3).Style.NumberFormat.Format = "#,##0";
                    row++;
                }
                ws3.Columns().AdjustToContents();

                using (var stream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}