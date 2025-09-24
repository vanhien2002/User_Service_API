using API_CurrencyRateSytem.Common;
using API_CurrencyRateSytem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace API_CurrencyRateSytem.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class HealthController : Controller
	{
		private readonly IConfiguration _configuration;
		private readonly IHealthService healthService;

		public HealthController(IConfiguration configuration, IHealthService healthService)
		{
			_configuration = configuration;
			this.healthService = healthService;
		}

		[HttpGet]
		public async Task<IActionResult> Get()
		{
			var (data, statusCode) = await healthService.CheckAPICompany();

			if (statusCode == 500)
			{
				return StatusCode(500, data); // Trả về 500 cùng với nội dung lỗi
			}
			return Ok(); // Trả về 200 với dữ liệu
		}
		[HttpGet]
		[Route(RouterCommon.Health.GetTime_VN)]
		public IActionResult GetTime()
		{
			Debugger.Launch();
			TimeZoneInfo vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
			DateTime now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnTimeZone);
			return Content(now.ToString());
		}
	}
}
