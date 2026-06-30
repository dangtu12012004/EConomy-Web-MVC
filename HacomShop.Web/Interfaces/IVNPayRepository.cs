using HacomShop.Web.Models.VNpay;

namespace HacomShop.Web.Interfaces
{
    public interface IVNPayRepository
    {
        string CreatePaymentUrl(PaymentInformation model, HttpContext context);
        PaymentResponse PaymentExecute(IQueryCollection collections);

    }
}
