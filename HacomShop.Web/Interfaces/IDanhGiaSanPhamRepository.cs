using HacomShop.Web.Models;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IDanhGiaSanPhamRepository
    {
        IEnumerable<DanhGiaSanPham> GetBySanPham(string maSanPham);
        void Add(DanhGiaSanPham review);
        void Delete(int id);
        double GetAverageRating(string maSanPham); // Tính điểm sao trung bình
        DanhGiaSanPham GetById(int id);
        void Update(DanhGiaSanPham review);
        IEnumerable<DanhGiaSanPham> GetAllReviews();
    }
}