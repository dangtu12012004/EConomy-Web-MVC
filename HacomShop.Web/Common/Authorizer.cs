//using HacomShop.Web.Data;

//namespace HacomShop.Web.Common
//{
//    public static class Authorizer
//    {
//        public static bool HasPermission(HacomDbContext db, string userId, string maQuyen)
//        {
//            // 1. Lấy RoleId của User từ bảng AspNetUserRoles
//            var roleIds = db.UserRoles.Where(ur => ur.UserId == userId).Select(ur => ur.RoleId).ToList();

//            // 2. Check xem các Role này có quyền maQuyen trong bảng PhanQuyen không
//            return db.PhanQuyens.Any(pq => roleIds.Contains(pq.RoleId) && pq.Quyen.MaQuyen == maQuyen);
//        }
//    }
//}

using HacomShop.Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HacomShop.Web.Common
{
    public static class Authorizer
    {
        public static bool HasPermission(HacomDbContext db, string userId, string maQuyen)
        {
            // ---------------------------------------------------------------------------------
            // BƯỚC KHÓA BẢO MẬT: ĐẶC QUYỀN TỐI CAO CHO ADMIN_HACOM
            // ---------------------------------------------------------------------------------
            // Tìm thông tin User đang kiểm tra trong DB
            var user = db.Users.FirstOrDefault(u => u.Id == userId);

            // Nếu là tài khoản 'admin_hacom', auto trả về true (Bỏ qua mọi vòng kiểm tra phân quyền)
            if (user != null && user.UserName == "admin_hacom")
            {
                return true;
            }

            // ---------------------------------------------------------------------------------
            // ĐỐI VỚI CÁC TÀI KHOẢN KHÁC: TIẾP TỤC KIỂM TRA THEO BẢNG PHÂN QUYỀN VẬT LÝ
            // ---------------------------------------------------------------------------------
            // 1. Lấy tất cả RoleId của User từ bảng liên kết AspNetUserRoles
            var roleIds = db.UserRoles
                            .Where(ur => ur.UserId == userId)
                            .Select(ur => ur.RoleId)
                            .ToList();

            if (!roleIds.Any())
            {
                return false; // Nếu tài khoản thường không có Role nào thì chặn luôn
            }

            // 2. Kiểm tra xem các Role của User này có sở hữu mã quyền (maQuyen) trong bảng PhanQuyen không
            return db.PhanQuyens.Any(pq => roleIds.Contains(pq.RoleId) &&
                                           pq.Quyen != null &&
                                           pq.Quyen.MaQuyen == maQuyen);
        }
    }
}