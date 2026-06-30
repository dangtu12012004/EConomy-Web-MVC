using HacomShop.Web.Interfaces;
using System.Net.Mail;

namespace HacomShop.Web.Repositories
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendAsync(string to, string subject, string body)
        {
            var setting = _configuration.GetSection("EmailSettings");

            var smtpServer = setting["SmtpServer"];
            var port = int.Parse(setting["SmtpPort"] ?? "587");
            var username = setting["Username"];
            var password = setting["Password"];

            using (var client = new SmtpClient(smtpServer, port))
            {
                client.UseDefaultCredentials = false; // Phải đặt false trước
                client.Credentials = new System.Net.NetworkCredential(username, password);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                var message = new MailMessage
                {
                    // Sửa SenderEmail và SenderName
                    From = new MailAddress(setting["SenderEmail"]!, setting["SenderName"]!),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                message.To.Add(to);

                //await client.SendMailAsync(message);
                try
                {
                    await client.SendMailAsync(message);
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi ra Console để bạn dễ debug khi đang chạy Visual Studio
                    Console.WriteLine("LỖI GỬI MAIL: " + ex.Message);
                    throw; // Quăng lỗi để Controller biết mà xử lý
                }
            }
        }
    }
}
