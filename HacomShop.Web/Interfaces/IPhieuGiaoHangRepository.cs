using HacomShop.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HacomShop.Web.Interfaces
{
    public interface IPhieuGiaoHangRepository
    {
        // Chuẩn bị dữ liệu trước khi lưu
        PhieuGiaoHang PreparePhieuGiao(int maDonHang);

        // Lưu phiếu và cập nhật trạng thái đơn hàng
        Task<bool> CreatePhieuGiao(PhieuGiaoHang model);

        // Lấy theo mã phiếu giao (Ví dụ: GH22052401)
        Task<PhieuGiaoHang> GetById(string id);

        // MỚI: Lấy theo mã đơn hàng (Ví dụ: 1025) để phục vụ trang Details
        Task<PhieuGiaoHang> GetByOrderId(int orderId);

        // Lấy danh sách các đơn vị vận chuyển cho Dropdown
        Task<List<DonViVanChuyen>> GetListDVVC();
    }
}