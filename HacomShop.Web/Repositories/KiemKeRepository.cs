using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class KiemKeRepository : IKiemKeRepository
    {
        private readonly HacomDbContext _context;

        public KiemKeRepository(HacomDbContext context)
        {
            _context = context;
        }

        public List<TonKhoHeThongViewModel> LayTonKhoHeThong(string maKho)
        {
            var tonKho = _context.SerialSanPhams
                .Include(s => s.PhieuNhapKho)
                .Include(s => s.SanPham)
                    .ThenInclude(sp => sp.DonViTinh) 
                .Where(s => s.PhieuNhapKho.MaKho == maKho && s.TrangThai == 1)
                .GroupBy(s => new {
                    s.MaSanPham,
                    s.SanPham.TenSanPham,
                    TenDonVi = s.SanPham.DonViTinh != null ? s.SanPham.DonViTinh.TenDonViTinh : "Cái"
                })
                .Select(g => new TonKhoHeThongViewModel
                {
                    MaSanPham = g.Key.MaSanPham,
                    TenSanPham = g.Key.TenSanPham,
                    TenDonViTinhGoc = g.Key.TenDonVi,
                    SoLuongHeThong = g.Count()
                })
                .ToList();

            return tonKho;
        }
        public void LuuPhieuKiemKeNhaps(PhieuKiemKe model, string nguoiLapPhieu)
        {
            var phieuKiemKeMoi = new PhieuKiemKe
            {
                MaPhieuKiemKe = model.MaPhieuKiemKe,
                NgayKiemKe = DateTime.Now,
                MaKho = model.MaKho,
                MaNhanVien = nguoiLapPhieu,
                TrangThai = 1 //Bản nháp
            };

            _context.PhieuKiemKes.Add(phieuKiemKeMoi);

            var tonKhoChuan = LayTonKhoHeThong(model.MaKho)
                                  .ToDictionary(x => x.MaSanPham, x => x.SoLuongHeThong);

            foreach (var item in model.ChiTietKiemKes)
            {
                int soLuongHeThongChuan = tonKhoChuan.ContainsKey(item.MaSanPham)
                                             ? tonKhoChuan[item.MaSanPham]
                                             : 0;

                var chiTiet = new ChiTietKiemKe
                {
                    MaPhieuKiemKe = model.MaPhieuKiemKe,
                    MaSanPham = item.MaSanPham,
                    SoLuongHeThong = soLuongHeThongChuan,
                    SoLuongThucTe = item.SoLuongThucTe,
                    LyDoLech = item.LyDoLech,
                    DanhSachSerialLoi = item.DanhSachSerialLoi
                };

                _context.ChiTietKiemKes.Add(chiTiet);
            }

            _context.SaveChanges();
        }

        public void CanBangKhoVaChotPhieu(string maPhieuKiemKe)
        {
            var phieuKiemKe = _context.PhieuKiemKes
                .Include(p => p.ChiTietKiemKes)
                .FirstOrDefault(p => p.MaPhieuKiemKe == maPhieuKiemKe);

            if (phieuKiemKe == null) throw new Exception("Không tìm thấy phiếu kiểm kê này!");
            if (phieuKiemKe.TrangThai != 1) throw new Exception("Phiếu này đã được chốt từ trước, không thể chốt lại!");

            PhieuNhapKho phieuNhapBu = null;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                foreach (var item in phieuKiemKe.ChiTietKiemKes)
                {
                    if (item.DoLech < 0)
                    {
                        int soLuongThieu = Math.Abs(item.DoLech);

                        if (string.IsNullOrWhiteSpace(item.DanhSachSerialLoi))
                            throw new Exception($"Sản phẩm '{item.MaSanPham}' thiếu {soLuongThieu} cái. Vui lòng quét mã Serial bị thiếu!");

                        var mangSerialThieu = item.DanhSachSerialLoi.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();

                        if (mangSerialThieu.Count != soLuongThieu)
                            throw new Exception($"Sản phẩm '{item.MaSanPham}' thiếu {soLuongThieu} cái, nhưng quét {mangSerialThieu.Count} mã. Không khớp!");

                        var serialsToUpdate = _context.SerialSanPhams.Where(s => s.MaSanPham == item.MaSanPham && mangSerialThieu.Contains(s.SoSerial)).ToList();
                        if (serialsToUpdate.Count < soLuongThieu)
                            throw new Exception($"Mã Serial của sản phẩm '{item.MaSanPham}' không tồn tại. Kiểm tra lại!");

                        foreach (var serial in serialsToUpdate)
                        {
                            serial.TrangThai = 5;
                        }

                        var sanPhamToUpdate = _context.SanPhams.FirstOrDefault(sp => sp.MaSanPham == item.MaSanPham);
                        if (sanPhamToUpdate != null)
                        {
                            sanPhamToUpdate.SoLuong -= soLuongThieu;
                            if (sanPhamToUpdate.SoLuong < 0) sanPhamToUpdate.SoLuong = 0;
                            _context.SanPhams.Update(sanPhamToUpdate);
                        }
                    }

                    else if (item.DoLech > 0)
                    {
                        int soLuongThua = item.DoLech;

                        if (string.IsNullOrWhiteSpace(item.DanhSachSerialLoi))
                            throw new Exception($"Sản phẩm '{item.MaSanPham}' dư {soLuongThua} cái. Vui lòng quét mã Serial thật!");

                        var mangSerialThua = item.DanhSachSerialLoi.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();

                        if (mangSerialThua.Count != soLuongThua)
                            throw new Exception($"Sản phẩm '{item.MaSanPham}' dư {soLuongThua} cái, nhưng quét {mangSerialThua.Count} mã!");

                        var existingSerials = _context.SerialSanPhams.Where(s => mangSerialThua.Contains(s.SoSerial)).Select(s => s.SoSerial).ToList();
                        if (existingSerials.Any())
                            throw new Exception($"Mã Serial đã tồn tại trong kho: {string.Join(", ", existingSerials)}. Không thể nhập thêm!");

                        if (phieuNhapBu == null)
                        {
                            var nccMacDinh = _context.NhaCungCaps.FirstOrDefault();
                            if (nccMacDinh == null)
                                throw new Exception("Lỗi: Cần ít nhất 1 Nhà cung cấp để hệ thống mượn tên lập Phiếu nhập bù!");

                            phieuNhapBu = new PhieuNhapKho
                            {
                                MaPhieuNhap = "PNB" + DateTime.Now.ToString("ddMMyyHHmmss"),
                                NgayNhap = DateTime.Now,
                                TongTien = 0,
                                GhiChu = "Tự động sinh ra để điều chỉnh hàng thừa từ phiếu kiểm kê: " + phieuKiemKe.MaPhieuKiemKe,
                                MaKho = phieuKiemKe.MaKho,
                                MaNhanVien = phieuKiemKe.MaNhanVien,
                                MaNhaCungCap = nccMacDinh.MaNhaCungCap
                            };
                            _context.PhieuNhapKhos.Add(phieuNhapBu);
                        }

                        var chiTietNhap = new ChiTietPhieuNhap
                        {
                            MaPhieuNhap = phieuNhapBu.MaPhieuNhap,
                            MaSanPham = item.MaSanPham,
                            SoLuong = soLuongThua,
                            DonGia = 0,
                            ThanhTien = 0
                        };
                        _context.ChiTietPhieuNhaps.Add(chiTietNhap);

                        foreach (var maSerial in mangSerialThua)
                        {
                            var temBuKho = new SerialSanPham
                            {
                                MaSanPham = item.MaSanPham,
                                SoSerial = maSerial,
                                TrangThai = 1,
                                MaPhieuNhap = phieuNhapBu.MaPhieuNhap 
                            };
                            _context.SerialSanPhams.Add(temBuKho);
                        }

                        // Cộng trực tiếp số lượng tồn kho hiển thị
                        var sanPhamToUpdate = _context.SanPhams.FirstOrDefault(sp => sp.MaSanPham == item.MaSanPham);
                        if (sanPhamToUpdate != null)
                        {
                            sanPhamToUpdate.SoLuong += soLuongThua;
                            _context.SanPhams.Update(sanPhamToUpdate);
                        }
                    }
                }

                phieuKiemKe.TrangThai = 2; 
                _context.SaveChanges();
                transaction.Commit(); 
            }
            catch (Exception)
            {
                transaction.Rollback(); 
                throw;
            }
        }
    }
}