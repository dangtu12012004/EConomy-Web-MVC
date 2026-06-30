using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    // Tạo một Class phụ để gom toàn bộ dữ liệu trả về 1 cục cho gọn
    public class BaoCaoTongHopDTO
    {
        public int TongDon { get; set; }
        public int DonThanhCong { get; set; }
        public int DonHuy { get; set; }
        public int DonBoom { get; set; }
        public int DonBoomCK { get; set; }
        public int DonBoomCod { get; set; }
        public decimal DoanhThuGoc { get; set; }
        public decimal TongChiPhiShipBoom { get; set; }
        public decimal DoanhThuThuan { get; set; }
        public decimal TongGiaVon { get; set; }
        public decimal LoiNhuanThuan { get; set; }
        public decimal TongTienNhap { get; set; }
        public decimal DoanhThuSuaChua { get; set; }
        public decimal DoanhThuThanhLy { get; set; }
        public int SpDaHet { get; set; }
        public int SpSapHet { get; set; }

        public dynamic TopSanPham { get; set; }
        public dynamic BieuDoTangTruong { get; set; }
        public dynamic ThongKeBaoHanh { get; set; }
        public dynamic KpiKyThuat { get; set; }
        public dynamic TopVip { get; set; }

        public List<DonHang> DanhSachDonBoom { get; set; }
        public List<DonHang> DanhSachDonHuy { get; set; }
        // 3 biến tính tổng All-Time
        public decimal TongThuAllTime { get; set; }
        public decimal TongChiAllTime { get; set; }
        public decimal TongSoDuAllTime { get; set; }
    }

    public interface IBaoCaoRepository
    {
        // Hàm lấy dữ liệu cho màn hình Dashboard
        Task<BaoCaoTongHopDTO> LayDuLieuBaoCaoAsync(DateTime ngayBatDau, DateTime ngayKetThucCuoiNgay);

        // Hàm xuất Excel trả về file byte[]
        Task<byte[]> XuatExcelDoanhThuAsync(DateTime ngayBatDau, DateTime ngayKetThucCuoiNgay);
    }
}