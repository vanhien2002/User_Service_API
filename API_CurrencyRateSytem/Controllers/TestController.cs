using API_CurrencyRateSytem.ExternalApis;
using API_CurrencyRateSytem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace API_CurrencyRateSytem.Controllers
{
	public class TestController : Controller
	{
		public TestController()
		{

		}
		[HttpGet]
		[Route("/api/test")]
		public async Task<IActionResult> Index()
		{
			API_Vietcombank apiVCB = new API_Vietcombank();
			DateTime date = DateTime.Parse("11/05/2025");
			Debugger.Launch();
			List<VCB_ExchangeRate> result = await apiVCB.GetExchangeRatesAsync(date);
			return Ok(result);
		}
	}
}
