using HacomShop.Web.Models;

namespace HacomShop.Web.Interfaces
{
    public interface ISliderRepository
    {
        // Phía người dùng: Lấy danh sách banner đang được bật để hiển thị lên trang chủ
        Task<IEnumerable<Slider>> GetActiveSlidersAsync();

        // Phía Admin: Quản lý đầy đủ
        Task<IEnumerable<Slider>> GetAllSlidersAsync();
        Task<Slider> GetByIdAsync(int id);
        Task AddAsync(Slider slider);
        Task UpdateAsync(Slider slider);
        Task DeleteAsync(int id);

        // Cập nhật nhanh trạng thái ẩn/hiện hoặc thứ tự
        Task UpdateStatusAsync(int id, bool status);
    }
}