using HacomShop.Web.Common;
using HacomShop.Web.Models;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface ISanPhamRepository
    {
        IEnumerable<SanPham> GetAll();
        SanPham GetById(string maSanPham);
        void Add(SanPham sanPham);
        void Update(SanPham sanPham, string usernameThucHien);
        void Delete(string maSanPham);
        PageResult<SanPham> GetPaging(string searchString, string maHang, int? maLoaiSanPham, int page, int pageSize);
        IEnumerable<SanPham> GetPromotionProducts(int take);
        // 2. Thêm đánh giá/bình luận mới cho sản phẩm
        void AddReview(DanhGiaSanPham review);

        // 3. Lấy danh sách đánh giá của một sản phẩm (Sắp xếp mới nhất lên đầu)
        IEnumerable<DanhGiaSanPham> GetReviews(string maSanPham);

        // 4. Lấy danh sách thông số kỹ thuật (Spec) của sản phẩm
        IEnumerable<ThongSoKyThuat> GetTechnicalSpecs(string maSanPham);

        // 5. Lấy album ảnh phụ (Gallery) của sản phẩm
        IEnumerable<AnhSanPham> GetProductImages(string maSanPham);
    }
}