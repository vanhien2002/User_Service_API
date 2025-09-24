using Microsoft.AspNetCore.Mvc;

namespace API_CurrencyRateSytem.Controllers
{
	public class MB_ExchangeRatesController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
