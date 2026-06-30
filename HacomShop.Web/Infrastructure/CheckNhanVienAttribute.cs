//using HacomShop.Web.Data;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using HacomShop.Web.Data;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Linq;

//namespace HacomShop.Web.Infrastructure 
//{
//    public class CheckNhanVienAttribute : ActionFilterAttribute
//    {
//        public override void OnActionExecuting(ActionExecutingContext context)
//        {
//            var dbContext = (HacomDbContext)context.HttpContext.RequestServices.GetService(typeof(HacomDbContext));
//            var username = context.HttpContext.User.Identity?.Name ?? "";

//            bool isEmployee = dbContext.NhanViens.Any(nv => nv.MaNhanVien == username);

//            if (!isEmployee)
//            {
//                var controller = context.Controller as Controller;
//                if (controller != null)
//                {
//                    context.Result = new RedirectToActionResult("Index", "Home", new { area = "Admin" });
//                }

//                context.Result = new RedirectToActionResult("Index", "Home", new { area = "Admin" });
//            }
//            else
//            {
//                base.OnActionExecuting(context);
//            }
//        }
//    }
//}