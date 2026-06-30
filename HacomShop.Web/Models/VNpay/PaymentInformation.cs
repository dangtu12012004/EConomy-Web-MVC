namespace HacomShop.Web.Models.VNpay
{
    public class PaymentInformation
    {
        public int OrderId { get; set; }
        public string OrderType { get; set; } = "other";
        public double Amount { get; set; }
        public string OrderDescription { get; set; }
        public string Name { get; set; }
    }
}
