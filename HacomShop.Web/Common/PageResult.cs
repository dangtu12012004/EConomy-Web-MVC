using System.Collections.Generic;
namespace HacomShop.Web.Common
{
    public class PageResult<T>
    {
        public IEnumerable<T> Items { get; set; } // Danh sách dữ liệu của trang hiện tại
        public int CurrentPage { get; set; }      // Trang hiện tại
        public int TotalPages { get; set; }       // Tổng số trang
        public int PageSize { get; set; }         // Số dòng trên 1 trang
        public int TotalCount { get; set; }       // Tổng số bản ghi (tùy chọn, dùng để hiển thị "Có tổng cộng X kết quả")
    }
}
