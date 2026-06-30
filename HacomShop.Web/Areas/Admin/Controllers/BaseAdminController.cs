using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HacomShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize] 
    public class BaseAdminController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                bool hasAnyRole = User.Claims.Any(c => c.Type == ClaimTypes.Role);
                bool isCustomer = User.IsInRole("customer") || User.IsInRole("Customer");

                if (!hasAnyRole || isCustomer)
                {
                    context.Result = new RedirectResult("/");
                    return;
                }
            }

            base.OnActionExecuting(context);
        }

        protected string CurrentMaNhanVien => User.Identity?.Name ?? string.Empty;

        protected async Task<AppUserModel?> GetCurrentAccountAsync()
        {
            if (string.IsNullOrEmpty(CurrentMaNhanVien)) return null;

            var userManager = HttpContext.RequestServices.GetRequiredService<UserManager<AppUserModel>>();
            return await userManager.FindByNameAsync(CurrentMaNhanVien);
        }

        protected async Task<NhanVien?> GetCurrentNhanVienAsync()
        {
            if (string.IsNullOrEmpty(CurrentMaNhanVien)) return null;

            var nhanVienRepo = HttpContext.RequestServices.GetRequiredService<INhanVienRepository>();
            return await nhanVienRepo.GetByMaNhanVienAsync(CurrentMaNhanVien);
        }
    }
}