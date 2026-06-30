using HacomShop.Web.Models;
using HacomShop.Web.Common; 

namespace HacomShop.Web.Interfaces
{
    public interface IDonHangRepository
    {
        // --- Các hàm phía Khách hàng ---
        KhuyenMai KiemTraKhuyenMai(string maKhuyenMai);
        void ChotDonHang(DonHang donHang, List<ChiTietDonHang> danhSachChiTiet);
        List<PhuongThucThanhToan> LayDanhSachPhuongThucThanhToan();

        // --- Các hàm bổ sung cho Admin ---
        PageResult<DonHang> GetPaging(string searchString, int? status, int page, int pageSize);
        DonHang GetById(int id);
        bool UpdateStatus(int maDonHang, int trangThaiMoi, string tenNhanVien);
        void UpdateStatusFast(int orderId, int status);
        Task<DonHang> GetOrderByIdAndUserId(string orderId, string userId);
        Task<int> AutoCancelExpiredOrders(int hours);
        bool KiemTraDaXuatKho(int maDonHang);
    }
}