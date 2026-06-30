using System;
using System.Linq;

namespace HacomShop.Web.Common
{
    public static class PaginationExtension
    {
        // Hàm này mở rộng cho IQueryable<T>, nghĩa là mọi câu lệnh truy vấn LINQ đều có thể gọi hàm này
        public static PageResult<T> ToPageResult<T>(this IQueryable<T> query, int page, int pageSize)
        {
            // 1. Đếm tổng số bản ghi
            int totalCount = query.Count();

            // 2. Tính tổng số trang
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // Nếu người dùng nhập số trang < 1 thì mặc định là trang 1
            if (page < 1) page = 1;

            // 3. Thực thi Skip và Take
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // 4. Đóng gói vào hộp PagedResult và trả về
            return new PageResult<T>
            {
                Items = items,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}