using HacomShop.Web.Common;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HacomShop.Web.Repositories
{
    public class PhieuXuatTraBaoHanhRepository : IPhieuXuatTraBaoHanhRepository
    {
        private readonly HacomDbContext _context;

        public PhieuXuatTraBaoHanhRepository(HacomDbContext context)
        {
            _context = context;
        }

        public PhieuXuatTraBaoHanh PreparePhieuXuatTra(string maPhieuTiepNhan, string maNhanVien)
        {
            var phieuTiepNhan = _context.PhieuTiepNhans
                .Include(p => p.ChiTietTiepNhans)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(p => p.MaPhieuTiepNhan == maPhieuTiepNhan);

            if (phieuTiepNhan == null) throw new Exception("Không tìm thấy Phiếu tiếp nhận!");

            var phieuXuatTra = new PhieuXuatTraBaoHanh
            {
                MaPhieuXuatTra = "PXT" + DateTime.Now.ToString("yyMMdd.HHmmss"),
                MaPhieuTiepNhan = phieuTiepNhan.MaPhieuTiepNhan,
                MaNhanVien = maNhanVien,
                NguoiNhan = phieuTiepNhan.TenKhachHang,
                SoDienThoaiNhan = phieuTiepNhan.SoDienThoai,
                NgayXuatTra = DateTime.Now
            };

            foreach (var ct in phieuTiepNhan.ChiTietTiepNhans)
            {
                phieuXuatTra.ChiTietPhieuXuatTras.Add(new ChiTietPhieuXuatTra
                {
                    MaSanPhamCu = ct.MaSanPham,
                    SerialCu = ct.Serial,
                    MaSanPhamMoi = ct.MaSanPham
                });
            }

            return phieuXuatTra;
        }

        public bool TaoPhieuXuatTra(PhieuXuatTraBaoHanh model)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.PhieuXuatTraBaoHanhs.Add(model);

                var phieuTiepNhan = _context.PhieuTiepNhans.Find(model.MaPhieuTiepNhan);
                if (phieuTiepNhan != null)
                {
                    phieuTiepNhan.TrangThai = 4; // 4: Đã hoàn thành 
                    _context.PhieuTiepNhans.Update(phieuTiepNhan);
                }

                foreach (var ct in model.ChiTietPhieuXuatTras)
                {
                    var serialCuDb = _context.SerialSanPhams.FirstOrDefault(s => s.SoSerial == ct.SerialCu);

                    if (serialCuDb != null)
                    {
                        // TRƯỜNG HỢP 1: Hãng sửa trên thiết bị cũ và gửi trả lại đúng mã đó
                        if (ct.SerialCu == ct.SerialMoi)
                        {
                            serialCuDb.TrangThai = 2; // Đổi về trạng thái 2 (Khách tiếp tục cầm máy sử dụng)
                            _context.SerialSanPhams.Update(serialCuDb);
                        }
                        // TRƯỜNG HỢP 2: Hãng đổi một con máy khác hoặc main khác có mã Serial mới tinh
                        else
                        {
                            // trạng thái = 5 để lưu vết lỗi/hỏng
                            serialCuDb.TrangThai = 5;
                            _context.SerialSanPhams.Update(serialCuDb);

                            bool daTonTaiMaMoi = _context.SerialSanPhams.Any(s => s.SoSerial == ct.SerialMoi);
                            if (daTonTaiMaMoi)
                            {
                                throw new Exception($"Mã Serial mới từ hãng '{ct.SerialMoi}' đã tồn tại trên hệ thống dữ liệu!");
                            }

                            var serialMoiTuHang = new SerialSanPham
                            {
                                SoSerial = ct.SerialMoi,      
                                MaSanPham = ct.MaSanPhamMoi,
                                TrangThai = 2,                
                                MaDonHang = serialCuDb.MaDonHang,   
                                MaPhieuNhap = serialCuDb.MaPhieuNhap 
                            };
                            _context.SerialSanPhams.Add(serialMoiTuHang);
                        }
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception(ex.Message);
            }
        }

        public PhieuXuatTraBaoHanh LayChiTietPhieu(string maPhieuXuatTra)
        {
            return _context.PhieuXuatTraBaoHanhs
                .Include(p => p.NhanVien)
                .Include(p => p.PhieuTiepNhan)
                .Include(p => p.ChiTietPhieuXuatTras)
                    .ThenInclude(ct => ct.SanPhamCu)
                .Include(p => p.ChiTietPhieuXuatTras)
                    .ThenInclude(ct => ct.SanPhamMoi)
                .FirstOrDefault(p => p.MaPhieuXuatTra == maPhieuXuatTra);
        }

        public PageResult<PhieuXuatTraBaoHanh> GetPaging(string searchString, int page, int pageSize)
        {
            var query = _context.PhieuXuatTraBaoHanhs
                .Include(p => p.NhanVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.MaPhieuXuatTra.Contains(searchString) ||
                                         x.NguoiNhan.Contains(searchString) ||
                                         x.SoDienThoaiNhan.Contains(searchString));
            }

            query = query.OrderByDescending(x => x.NgayXuatTra);
            return query.ToPageResult(page, pageSize);
        }
    }
}