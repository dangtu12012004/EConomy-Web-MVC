using DocumentFormat.OpenXml.Bibliography;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Data
{
    public class HacomDbContext : IdentityDbContext<AppUserModel>
    {
        public HacomDbContext(DbContextOptions<HacomDbContext> options) : base(options)
        {
        }

        public DbSet<DonViTinh> DonViTinhs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<Kho> Khos { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<HangSanXuat> HangSanXuats { get; set; }
        public DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<SerialSanPham> SerialSanPhams { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<PhuongThucThanhToan> PhuongThucThanhToans { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<PhieuXuatKho> PhieuXuatKhos { get; set; }
        public DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }
        public DbSet<PhieuKiemKe> PhieuKiemKes { get; set; }
        public DbSet<ChiTietKiemKe> ChiTietKiemKes { get; set; }
        public DbSet<PhieuThanhLy> PhieuThanhLys { get; set; }
        public DbSet<ChiTietPhieuThanhLy> ChiTietPhieuThanhLys { get; set; }
        public DbSet<PhieuTiepNhan> PhieuTiepNhans { get; set; }
        public DbSet<ChiTietTiepNhan> ChiTietTiepNhans { get; set; }
        public DbSet<PhieuXuatTraBaoHanh> PhieuXuatTraBaoHanhs { get; set; }
        public DbSet<ChiTietPhieuXuatTra> ChiTietPhieuXuatTras { get; set; }
        public DbSet<PhieuSuaChuaDichVu> PhieuSuaChuaDichVus { get; set; }
        public DbSet<ChiTietSuaChuaDichVu> ChiTietSuaChuaDichVus { get; set; }
        public DbSet<HoaDonSuaChua> HoaDonSuaChuas { get; set; }
        public DbSet<ChiTietHoaDonSuaChua> ChiTietHoaDonSuaChuas { get; set; }
        public DbSet<AnhSanPham> AnhSanPhams { get; set; }
        public DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; }
        public DbSet<ThongSoKyThuat> ThongSoKyThuats { get; set; }
        public DbSet<PhiVanChuyen> PhiVanChuyens { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactSetting> ContactSettings { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<PhieuNhapLai> PhieuNhapLais { get; set; }
        public DbSet<ChiTietNhapLai> ChiTietNhapLais { get; set; }
        public DbSet<PhieuGiaoHang> PhieuGiaoHangs { get; set; }
        public DbSet<DonViVanChuyen> DonViVanChuyens { get; set; }
        public DbSet<LichSuGiaSanPham> LichSuGiaSanPhams { get; set; }
        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public DbSet<QuyenHeThong> QuyenHeThongs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PhanQuyen>()
                .HasKey(pq => new { pq.RoleId, pq.QuyenId });

            modelBuilder.Entity<HoaDon>()
                .HasOne(h => h.DonHang)
                .WithMany()
                .HasForeignKey(h => h.MaDonHang)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(c => c.SanPham)
                .WithMany()
                .HasForeignKey(c => c.MaSanPham)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuXuatKho>()
                .HasOne(p => p.DonHang)
                .WithMany()
                .HasForeignKey(p => p.MaDonHang)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuXuatKho>()
                .HasOne(p => p.Kho)
                .WithMany()
                .HasForeignKey(p => p.MaKho)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietPhieuXuat>()
                .HasOne(c => c.SanPham)
                .WithMany()
                .HasForeignKey(c => c.MaSanPham)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuXuatTraBaoHanh>()
                .HasOne(p => p.PhieuTiepNhan)
                .WithMany() 
                .HasForeignKey(p => p.MaPhieuTiepNhan)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuXuatTraBaoHanh>()
                .HasOne(p => p.NhanVien)
                .WithMany()
                .HasForeignKey(p => p.MaNhanVien)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChiTietPhieuXuatTra>()
                .HasOne(c => c.SanPhamCu)
                .WithMany()
                .HasForeignKey(c => c.MaSanPhamCu)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChiTietPhieuXuatTra>()
                .HasOne(c => c.SanPhamMoi)
                .WithMany()
                .HasForeignKey(c => c.MaSanPhamMoi)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuSuaChuaDichVu>()
                .HasOne(p => p.NhanVien)
                .WithMany()
                .HasForeignKey(p => p.MaNhanVien)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HoaDonSuaChua>()
                .HasOne(h => h.NhanVien)
                .WithMany()
                .HasForeignKey(h => h.MaNhanVien)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HoaDonSuaChua>()
                .HasOne(h => h.PhieuSuaChua)
                .WithMany()
                .HasForeignKey(h => h.MaPhieuSuaChua)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(p => p.NhaCungCap)
                .WithMany()
                .HasForeignKey(p => p.MaNhaCungCap)
                .OnDelete(DeleteBehavior.Restrict); // Restrict = Cấm xóa nếu có dữ liệu con
            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(p => p.Kho)
                .WithMany()
                .HasForeignKey(p => p.MaKho)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuKiemKe>()
               .HasOne(p => p.Kho)
               .WithMany()
               .HasForeignKey(p => p.MaKho)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}