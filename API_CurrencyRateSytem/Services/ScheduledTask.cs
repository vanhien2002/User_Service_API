using API_CurrencyRateSytem.ExternalApis;

namespace API_CurrencyRateSytem.Services
{
	public class ScheduledTask : BackgroundService
	{
		private readonly ILogger<ScheduledTask> _logger;
		private readonly IServiceProvider _services;
		public ScheduledTask(IServiceProvider services, ILogger<ScheduledTask> logger)
		{
			_services = services;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				TimeZoneInfo vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
				DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnTimeZone);

				// Tính thời điểm chạy tiếp theo vào lúc 8 giờ sáng
				var eightAM = now.Date.AddHours(8);
				DateTime nextRun;

				if (now < eightAM)
					nextRun = eightAM; // Nếu hiện tại trước 8 giờ sáng, chạy vào sáng nay
				else
					nextRun = eightAM.AddDays(1); // Nếu đã qua 8 giờ sáng, chạy vào 8 giờ sáng ngày hôm sau

				var delay = nextRun - now;
				_logger.LogInformation("Chờ đến lần chạy tiếp theo lúc: {nextRun}", nextRun);

				// Chờ đến giờ định trước
				await Task.Delay(delay, stoppingToken);

				// Sau khi delay xong (đúng giờ rồi) mới bắt đầu chạy task
				try
				{
					using (var scope = _services.CreateScope())
					{
						var exchangeService = scope.ServiceProvider.GetRequiredService<I_VCB_ExchangeRatesServicecs>();
						_logger.LogInformation("Đã insert dữ liệu Vietcombank vào lúc: {nextRun}", nextRun);
						API_Vietcombank api_vcb = new API_Vietcombank();
						var result = await api_vcb.GetExchangeRatesAsync();
						exchangeService.InsertListExchangeRates(result);
					}

					_logger.LogInformation("VCB_ExchangeRate task đã chạy lúc (giờ VN): {time}", now);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Lỗi khi chạy task lên lịch");
				}
			}
		}
	}
}
