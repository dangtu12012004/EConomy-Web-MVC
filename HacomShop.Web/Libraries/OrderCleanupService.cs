using HacomShop.Web.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HacomShop.Web.Services
{
    public class OrderCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public OrderCleanupService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    // Lấy repository từ Scope vì BackgroundService là Singleton
                    var donHangRepo = scope.ServiceProvider.GetRequiredService<IDonHangRepository>();

                    try
                    {
                        // Logic: Tìm đơn hàng trạng thái 5 (Chờ thanh toán) hoặc 0 (Vừa khởi tạo) 
                        // mà thời gian tạo + 24h < hiện tại.
                        // Lưu ý: Bạn cần viết hàm AutoCancelExpiredOrders trong DonHangRepository
                        await donHangRepo.AutoCancelExpiredOrders(24);
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi nếu cần
                    }
                }

                // Chạy kiểm tra 1 tiếng 1 lần
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}