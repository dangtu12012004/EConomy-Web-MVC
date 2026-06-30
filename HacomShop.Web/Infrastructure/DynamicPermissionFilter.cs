//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using HacomShop.Web.Data;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Claims;

//namespace HacomShop.Web.Infrastructure
//{
//    public class DynamicPermissionFilter : IAsyncActionFilter
//    {
//        private readonly HacomDbContext _context;
//        private readonly string? _permissionCode;

//        // Constructor hỗ trợ cả Global Filter và Attribute
//        public DynamicPermissionFilter(HacomDbContext context, string? permissionCode = null)
//        {
//            _context = context;
//            _permissionCode = permissionCode;
//        }

//        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
//        {
//            // 1. Nếu là Admin tối cao thì cho qua luôn
//            //if (context.HttpContext.User.IsInRole("Admin"))
//            //{
//            //    await next();
//            //    return;
//            //}

//            // 2. Lấy mã cần kiểm tra: Ưu tiên mã từ Attribute, nếu không có thì lấy tên Controller
//            var codeToCheck = _permissionCode ?? context.RouteData.Values["controller"]?.ToString();

//            // 3. Lấy danh sách Role của người dùng đang đăng nhập
//            var userRoles = context.HttpContext.User.Claims
//                .Where(c => c.Type == ClaimTypes.Role)
//                .Select(c => c.Value).ToList();

//            // 4. Kiểm tra trong Database (Bảng PhanQuyens kết nối với QuyenHeThongs)
//            var hasPermission = await _context.PhanQuyens
//                .AnyAsync(pq => pq.Role != null && userRoles.Contains(pq.Role.Name)
//                             && pq.Quyen != null && (pq.Quyen.MaQuyen == codeToCheck || pq.Quyen.TenQuyen == codeToCheck));

//            if (hasPermission)
//            {
//                await next();
//            }
//            else
//            {
//                var referer = context.HttpContext.Request.Headers["Referer"].ToString();

//                // Sử dụng đường dẫn URL trực tiếp để tránh lỗi định tuyến Action
//                context.Result = new RedirectResult($"/Admin/Account/AccessDenied?returnUrl={Uri.EscapeDataString(referer)}");
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using HacomShop.Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HacomShop.Web.Infrastructure
{
    public class DynamicPermissionFilter : IAsyncActionFilter
    {
        private readonly HacomDbContext _context;
        private readonly string? _permissionCode;

        // Constructor hỗ trợ cả Global Filter và Attribute
        public DynamicPermissionFilter(HacomDbContext context, string? permissionCode = null)
        {
            _context = context;
            _permissionCode = permissionCode;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // =================================================================================
            // 1. ĐẶC QUYỀN TỐI CAO: Bỏ chặn hoàn toàn cho tài khoản admin_hacom
            // =================================================================================
            var currentUser = context.HttpContext.User;
            if (currentUser.Identity != null && currentUser.Identity.IsAuthenticated)
            {
                // Kiểm tra trực tiếp bằng UserName để đảm bảo độ chính xác tuyệt đối
                if (currentUser.Identity.Name == "admin_hacom")
                {
                    await next(); // Mở cửa cho qua luôn, không truy vấn DB phía dưới
                    return;
                }
            }

            // =================================================================================
            // ĐỐI VỚI CÁC TÀI KHOẢN KHÁC: TIẾP TỤC QUY TRÌNH QUÉT QUYỀN DỰ TRÊN DATABASE
            // =================================================================================

            // 2. Lấy mã cần kiểm tra: Ưu tiên mã từ Attribute, nếu không có thì lấy tên Controller
            var codeToCheck = _permissionCode ?? context.RouteData.Values["controller"]?.ToString();

            // 3. Lấy danh sách Role của người dùng đang đăng nhập
            var userRoles = currentUser.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value).ToList();

            // 4. Kiểm tra trong Database (Bảng PhanQuyens kết nối với QuyenHeThongs)
            var hasPermission = await _context.PhanQuyens
                .AnyAsync(pq => pq.Role != null && userRoles.Contains(pq.Role.Name)
                             && pq.Quyen != null && (pq.Quyen.MaQuyen == codeToCheck || pq.Quyen.TenQuyen == codeToCheck));

            if (hasPermission)
            {
                await next();
            }
            else
            {
                var referer = context.HttpContext.Request.Headers["Referer"].ToString();

                // Nếu không có link Referer (gõ URL trực tiếp) thì fallback về trang chủ Admin
                if (string.IsNullOrEmpty(referer))
                {
                    referer = "/Admin";
                }

                // Sử dụng đường dẫn URL trực tiếp để tránh lỗi định tuyến Action
                context.Result = new RedirectResult($"/Admin/Account/AccessDenied?returnUrl={Uri.EscapeDataString(referer)}");
            }
        }
    }
}