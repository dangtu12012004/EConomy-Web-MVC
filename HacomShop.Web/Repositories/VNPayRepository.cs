using HacomShop.Web.Interfaces;
using HacomShop.Web.Libraries;
using HacomShop.Web.Models.VNpay;

namespace HacomShop.Web.Repositories
{
    public class VNPayRepository : IVNPayRepository
    {
        private readonly IConfiguration _configuration;

        public VNPayRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreatePaymentUrl(PaymentInformation model, HttpContext context)
        {
            var timeZoneId = _configuration["TimeZoneId"] ?? "SE Asia Standard Time";
            var timeZoneById = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var timeNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneById);

            var pay = new VNPayLibrary();
            var urlCallBack = _configuration["VNPay:PaymentBackReturnUrl"];

            // Đảm bảo lấy đúng Version từ appsettings
            pay.AddRequestData("vnp_Version", _configuration["VNPay:Version"] ?? "2.1.0");
            pay.AddRequestData("vnp_Command", "pay");
            pay.AddRequestData("vnp_TmnCode", _configuration["VNPay:TmnCode"]);

            // Số tiền nhân 100 và ép kiểu long để mất phần thập phân
            long amountVnp = (long)Math.Round(model.Amount * 100);
            pay.AddRequestData("vnp_Amount", amountVnp.ToString());

            pay.AddRequestData("vnp_CreateDate", timeNow.ToString("yyyyMMddHHmmss"));
            pay.AddRequestData("vnp_CurrCode", "VND");
            pay.AddRequestData("vnp_IpAddr", "127.0.0.1"); // Hoặc dùng pay.GetIpAddress(context)
            pay.AddRequestData("vnp_Locale", "vn");

            // Tuyệt đối không để dấu tiếng Việt ở đây để tránh lỗi Hash
            pay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang " + model.OrderId);
            pay.AddRequestData("vnp_OrderType", "other");
            pay.AddRequestData("vnp_ReturnUrl", urlCallBack);
            pay.AddRequestData("vnp_TxnRef", model.OrderId.ToString());

            // TEST: Gán cứng Key chuẩn của Sandbox trực tiếp tại đây để loại trừ lỗi file cấu hình
            string secretKeyTest = "793NOC21ANW7PWABOKVWHWMDO6GMSWAF";
            string baseUrl = _configuration["VNPay:BaseUrl"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";

            // Ghi log kiểm tra giá trị lấy từ JSON có khớp với Key trên không
            System.Diagnostics.Debug.WriteLine("=== KEY TRONG JSON: " + _configuration["VNPay:HashSecret"]);

            // Gọi hàm tạo URL với Key gán cứng
            return pay.CreateRequestUrl(baseUrl, secretKeyTest);
        }

        public PaymentResponse PaymentExecute(IQueryCollection collections)
        {
            var pay = new VNPayLibrary();
            var response = pay.GetFullResponseData(collections, _configuration["VNPay:HashSecret"]);

            return response;
        }
    }
}