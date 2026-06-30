using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class ThanhLyRepository : IThanhLyRepository
    {
        private readonly HacomDbContext _context;

        public ThanhLyRepository(HacomDbContext context)
        {
            _context = context;
        }

        public List<SanPhamThanhLyViewModel> LayDanhSachHangLoiHong()
        {
            var danhSachLoi = _context.SerialSanPhams
                .Include(s => s.SanPham)
                .Where(s => s.TrangThai == 5)
                .ToList();

            return danhSachLoi
                .GroupBy(s => new { s.MaSanPham, s.SanPham.TenSanPham })
                .Select(g => new SanPhamThanhLyViewModel
                {
                    MaSanPham = g.Key.MaSanPham,
                    TenSanPham = g.Key.TenSanPham,
                    SoLuongLoiHong = g.Count(),

                    DanhSachSerialGoiY = string.Join(", ", g.Select(x => x.SoSerial))
                })
                .ToList();
        }

        public void TaoPhieuThanhLy(PhieuThanhLy model, string currentUsername)
        {
            var chiTietHopLe = model.ChiTietPhieuThanhLys.Where(x => x.SoLuong > 0).ToList();
            if (!chiTietHopLe.Any())
            {
                throw new Exception("Bạn chưa nhập số lượng thanh lý cho bất kỳ sản phẩm nào!");
            }
            var kiemTraTrungLap = chiTietHopLe.GroupBy(x => x.MaSanPham).Any(g => g.Count() > 1);
            if (kiemTraTrungLap)
            {
                throw new Exception("Lỗi bảo mật: Phát hiện gói dữ liệu gửi trùng lặp cùng một mã sản phẩm nhiều lần. Giao dịch bị từ chối!");
            }

            var nhanVien = _context.NhanViens.FirstOrDefault(nv => nv.MaNhanVien == currentUsername);
            if (nhanVien == null)
            {
                throw new Exception("Tài khoản của bạn không tồn tại trong danh sách Nhân Viên, không thể lập phiếu!");
            }
            var danhSachMaSP = chiTietHopLe.Select(x => x.MaSanPham).ToList();

            var khoSerialLoiHong = _context.SerialSanPhams
                .Where(s => danhSachMaSP.Contains(s.MaSanPham) && s.TrangThai == 5)
                .ToList()
                .GroupBy(s => s.MaSanPham)
                .ToDictionary(g => g.Key, g => g.ToList());

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var phieuMoi = new PhieuThanhLy
                {
                    MaPhieuThanhLy = model.MaPhieuThanhLy,
                    NgayThanhLy = DateTime.Now,
                    MaNhanVien = nhanVien.MaNhanVien,
                    NguoiMua = model.NguoiMua,
                    SoDienThoai = model.SoDienThoai,
                    DiaChi = model.DiaChi,
                    LyDoThanhLy = model.LyDoThanhLy
                };
                _context.PhieuThanhLys.Add(phieuMoi);

                foreach (var item in chiTietHopLe)
                {
                    if (string.IsNullOrWhiteSpace(item.DanhSachSerialThanhLy))
                    {
                        throw new Exception($"Sản phẩm '{item.MaSanPham}' chưa nhập/quét danh sách mã Serial!");
                    }

                    var mangSerial = item.DanhSachSerialThanhLy
                                         .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                         .Select(s => s.Trim())
                                         .ToList();

                    var cacMaBiTrung = mangSerial.GroupBy(x => x)
                                                 .Where(g => g.Count() > 1)
                                                 .Select(g => g.Key)
                                                 .ToList();
                    if (cacMaBiTrung.Any())
                    {
                        throw new Exception($"Lỗi: Bạn đã quét trùng lặp mã Serial [{string.Join(", ", cacMaBiTrung)}] cho sản phẩm '{item.MaSanPham}'. Vui lòng xóa mã trùng và thử lại!");
                    }

                    if (mangSerial.Count != item.SoLuong)
                    {
                        throw new Exception($"Sản phẩm '{item.MaSanPham}' ghi thanh lý {item.SoLuong} cái, nhưng quét {mangSerial.Count} mã. Số lượng không khớp!");
                    }

                    var chiTiet = new ChiTietPhieuThanhLy
                    {
                        MaPhieuThanhLy = phieuMoi.MaPhieuThanhLy,
                        MaSanPham = item.MaSanPham,
                        SoLuong = item.SoLuong,
                        GiaThanhLy = item.GiaThanhLy,
                        DanhSachSerialThanhLy = item.DanhSachSerialThanhLy
                    };
                    _context.ChiTietPhieuThanhLys.Add(chiTiet);

                    if (!khoSerialLoiHong.ContainsKey(item.MaSanPham))
                    {
                        throw new Exception($"Sản phẩm '{item.MaSanPham}' hiện không có mã Serial nào ở trạng thái Lỗi/Hỏng trong kho!");
                    }

                    var danhSachSerialCuaSanPham = khoSerialLoiHong[item.MaSanPham];
                    var serialsCanThanhLy = danhSachSerialCuaSanPham.Where(s => mangSerial.Contains(s.SoSerial)).ToList();

                    if (serialsCanThanhLy.Count < item.SoLuong)
                    {
                        var cacMaHopLe = serialsCanThanhLy.Select(s => s.SoSerial).ToList();
                        var cacMaKhongHopLe = mangSerial.Except(cacMaHopLe).ToList();

                        throw new Exception($"Các mã Serial sau không hợp lệ hoặc không nằm trong kho Lỗi/Hỏng: [{string.Join(", ", cacMaKhongHopLe)}]");
                    }

                    foreach (var serial in serialsCanThanhLy)
                    {
                        serial.TrangThai = 6; // 6: Đã thanh lý
                        _context.SerialSanPhams.Update(serial); 
                    }
                }

                _context.SaveChanges();
                transaction.Commit(); 
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw; 
            }
        }

        public PageResult<PhieuThanhLy> GetPaging(int page, int pageSize)
        {
            var query = _context.PhieuThanhLys
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietPhieuThanhLys)
                .OrderByDescending(p => p.NgayThanhLy);

            return query.ToPageResult(page, pageSize);
        }

        public PhieuThanhLy GetById(string id)
        {
            return _context.PhieuThanhLys
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietPhieuThanhLys)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(p => p.MaPhieuThanhLy == id);
        }
    }
}