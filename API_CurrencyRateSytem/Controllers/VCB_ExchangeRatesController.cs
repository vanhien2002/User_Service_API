using API_CurrencyRateSytem.Common;
using API_CurrencyRateSytem.ExternalApis;
using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Services;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Diagnostics;

namespace API_CurrencyRateSytem.Controllers
{
	public class VCB_ExchangeRatesController : Controller
	{
		private readonly API_Vietcombank apiVCB;
		private readonly I_VCB_ExchangeRatesServicecs exchangeRatesServicecs;
		private readonly ILogger<VCB_ExchangeRatesController> _logger;

		public VCB_ExchangeRatesController(I_VCB_ExchangeRatesServicecs exchangeRatesServicecs, ILogger<VCB_ExchangeRatesController> logger)
		{
			apiVCB = new API_Vietcombank();
			this.exchangeRatesServicecs = exchangeRatesServicecs;
			_logger = logger;
		}

		[HttpGet]
		[Route(RouterCommon.VCB_ExchangeRates.GetAll)]
		public async Task<IActionResult> GetALl()
		{
			var result = exchangeRatesServicecs.GetAll();
			return Ok(result);
		}

		[HttpGet]
		[Route(RouterCommon.VCB_ExchangeRates.GetByDate)]
		public IActionResult GetByDate(DateTime date)
		{
			if (date == null) { return BadRequest("Date is null"); }
			List<VCB_ExchangeRate> result = exchangeRatesServicecs.GetByDate(date.Date);
			return Ok(result);
		}

		[HttpPost]
		[Route(RouterCommon.VCB_ExchangeRates.Insert_To_API_VBC)]
		public async Task<IActionResult> InsertDataToVCB(string option)
		{
			_logger.LogInformation("InsertDataToVCB started with option: {option}", option);
			Log.Information("Ứng dụng bắt đầu");
			Log.Warning("Cảnh báo: Điều gì đó không ổn nhưng không phải lỗi");
			Log.Error("Lỗi: Đây là thông báo lỗi");
			Debugger.Launch();
			if (!string.IsNullOrEmpty(option) && option.Equals("1"))
			{
				List<VCB_ExchangeRate> valueGetToVCB = await apiVCB.GetExchangeRatesAsync();
				if (valueGetToVCB == null)
				{
					return BadRequest("Get No Values");
				}
				exchangeRatesServicecs.InsertListExchangeRates(valueGetToVCB);
				return Ok("Insert Success");
			}
			else
			{
				return Content("option = 1 -> insert");
			}
		}
	}
}
