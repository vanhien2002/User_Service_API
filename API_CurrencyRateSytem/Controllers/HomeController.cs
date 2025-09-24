using API_CurrencyRateSytem.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_CurrencyRateSytem.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class HomeController : Controller
	{
		private readonly IBankService bankService;
		public HomeController(IBankService bankService)
		{
			this.bankService = bankService;
		}
	}
}
