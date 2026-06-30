using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HacomShop.Web.Controllers
{
    public class ChatbotController : Controller
    {
        private readonly IConfiguration _configuration;

        public ChatbotController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return Json(new { success = false, reply = "Vui lòng nhập tin nhắn." });
            }

            string apiKey = _configuration["GeminiAI:ApiKey"];
            string apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash:generateContent?key={apiKey}";
            string systemPrompt = "Bạn là trợ lý ảo của chuỗi cửa hàng IT HACOM. Nhiệm vụ của bạn là tư vấn nhiệt tình, ngắn gọn về máy tính, chính sách bảo hành, sửa chữa. Tuyệt đối không trả lời các chủ đề ngoài lề. Xưng 'em' và gọi khách là 'Quý khách'.";

            var requestBody = new
            {
                system_instruction = new { parts = new { text = systemPrompt } },
                contents = new[]
                {
                    new { parts = new[] { new { text = message } } }
                }
            };

            // 5. Mở kết nối và gửi hàng
            using var client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(apiUrl, content);

            // 6. Nhận kết quả và bóc tách
            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                using var jsonDocument = JsonDocument.Parse(responseString);

                var replyText = jsonDocument.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString();

                return Json(new { success = true, reply = replyText });
            }
            else
            {
                if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    return Json(new { success = false, reply = "Dạ, hiện tại hệ thống AI đang có quá nhiều người truy cập nên hơi quá tải một chút. Quý khách vui lòng gửi lại tin nhắn sau vài giây nhé ạ!" });
                }

                // CÁC LỖI KHÁC
                var errorString = await response.Content.ReadAsStringAsync();
                return Json(new { success = false, reply = "Hệ thống gặp sự cố kết nối (" + response.StatusCode + ")." });
            }

            return Json(new { success = false, reply = "Xin lỗi, hệ thống AI đang bận. Quý khách vui lòng thử lại sau!" });
        }
    }
}