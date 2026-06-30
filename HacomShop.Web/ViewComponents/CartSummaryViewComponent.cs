using HacomShop.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace HacomShop.Web.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Lấy chuỗi JSON từ Session giống hệt trong Controller của bạn
            var sessionGioHang = HttpContext.Session.GetString("HacomGioHang");
            int totalItems = 0;

            if (!string.IsNullOrEmpty(sessionGioHang))
            {
                var gioHang = JsonConvert.DeserializeObject<List<GioHang>>(sessionGioHang);
                totalItems = gioHang.Sum(x => x.SoLuong); // Cộng dồn tổng số lượng các món
            }

            // Truyền tổng số lượng ra View
            return View(totalItems);
        }
    }
}