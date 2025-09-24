using API_CurrencyRateSytem.Common;
using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_CurrencyRateSytem.Controllers
{
	public class BankController : Controller
	{
		private readonly IBankService bankService;
		public BankController(IBankService bankService)
		{
			this.bankService = bankService;
		}
		[HttpGet]
		[Route(RouterCommon.Bank.GetAll)]
		public IActionResult Index()
		{
			var result = bankService.getAll();
			if (result.Count > 0)
			{
				return Ok(result);
			}
			else
			{
				return BadRequest("No Data");
			}
		}
		[HttpPost]
		[Route(RouterCommon.Bank.Insert)]
		public async Task<IActionResult> Insert(Bank bank)
		{
			var result = await bankService.InsertBankAsync(bank.BANK_CODE, bank.BANK_NAME);
			if (result == 1) return Ok("Insert thành công");
			return BadRequest("Trùng Bank");
		}
	}
}
