using HacomShop.Web.Interfaces;
using HacomShop.Web.Models.VNpay;
using Microsoft.AspNetCore.Mvc;

namespace HacomShop.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IVNPayRepository _vnPayRepository;
        public PaymentController(IVNPayRepository vnPayRepository)
        {

            _vnPayRepository = vnPayRepository;
        }
        [HttpPost]
        public IActionResult CreatePaymentUrlVnpay(PaymentInformation model)
        {
            if (model.OrderId <= 0 || model.Amount <= 0)
            {
                return RedirectToAction("Index", "GioHang");
            }

            var url = _vnPayRepository.CreatePaymentUrl(model, HttpContext);

            return Redirect(url);
        }
    }
}
